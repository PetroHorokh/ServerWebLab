using System.Security.Claims;
using BLL.Common;
using BLL.Models.Actions;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

/// <summary>
/// Registration and cookie sign-in. A successful register or login sets the authentication cookie,
/// so later requests from the same browser (including Swagger UI) are made as that user.
/// </summary>
[Route("api/account")]
public class AccountController(IAccountService accountService) : ApiControllerBase
{
    /// <summary>Registers a new member account and signs it in.</summary>
    /// <remarks>The new account gets the Member role. The date of birth is optional and must be between 1900 and today.</remarks>
    /// <param name="model">The new account's profile, email and password.</param>
    /// <response code="204">The account was created and the authentication cookie was set.</response>
    /// <response code="400">The input is invalid or the email is already taken.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Register(RegisterModel model)
    {
        var result = await accountService.RegisterAsync(model);
        return result.Succeeded
            ? NoContent()
            : Problem(detail: string.Join(" ", result.Errors), statusCode: StatusCodes.Status400BadRequest);
    }

    /// <summary>Signs in with email and password.</summary>
    /// <remarks>
    /// After 5 failed attempts the account is locked for 5 minutes. With <c>rememberMe</c> the cookie
    /// survives closing the browser.
    /// </remarks>
    /// <param name="model">The credentials.</param>
    /// <response code="204">Signed in; the authentication cookie was set.</response>
    /// <response code="400">The input is invalid.</response>
    /// <response code="401">Wrong email or password, too many failed attempts, or the account is locked by an administrator.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Login(LoginModel model)
    {
        var result = await accountService.LoginAsync(model);
        if (result.Succeeded)
        {
            return NoContent();
        }

        return Problem(
            detail: result.IsLockedOut ? "Too many failed attempts. Try again in a few minutes." : result.Errors[0],
            statusCode: StatusCodes.Status401Unauthorized);
    }

    /// <summary>Signs out and removes the authentication cookie.</summary>
    /// <response code="204">Signed out.</response>
    /// <response code="401">Nobody is signed in.</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Logout()
    {
        await accountService.LogoutAsync();
        return NoContent();
    }

    /// <summary>Returns the signed-in user.</summary>
    /// <response code="200">The signed-in user's ID, email, display name and roles.</response>
    /// <response code="401">Nobody is signed in.</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me() => new CurrentUserResponse
    {
        Id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        Email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty,
        DisplayName = User.FindFirstValue(AppClaimTypes.DisplayName) ?? string.Empty,
        Roles = User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList(),
    };
}
