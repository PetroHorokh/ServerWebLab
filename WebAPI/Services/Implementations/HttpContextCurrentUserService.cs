using System.Security.Claims;
using BLL.Services.Interfaces;
using WebAPI.Hubs;

namespace WebAPI.Services.Implementations;

/// <summary>Reads the current user from the hub caller during SignalR calls and from the HTTP request otherwise.</summary>
public sealed class HttpContextCurrentUserService(IHttpContextAccessor httpContextAccessor, HubCallerUser hubCallerUser) : ICurrentUserService
{
    private ClaimsPrincipal? Principal => hubCallerUser.Principal ?? httpContextAccessor.HttpContext?.User;

    /// <inheritdoc />
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    /// <inheritdoc />
    public Guid UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new InvalidOperationException("There is no signed-in user.");
        }
    }

    /// <inheritdoc />
    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;
}
