using BLL.Common;
using BLL.Models.Actions;
using BLL.Models.ViewModels;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>
/// Cast and roles: which actor plays whom in which movie. A role is identified by its movie and actor.
/// Every endpoint requires the Admin role.
/// </summary>
[Route("api/movie-actors")]
[Authorize(Roles = AppRoles.Admin)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class MovieActorsController(IMovieActorService movieActorService) : ApiControllerBase
{
    /// <summary>Lists all roles.</summary>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">All roles.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MovieActorViewModel>>> GetAll(CancellationToken cancellationToken) =>
        await movieActorService.GetAllAsync(cancellationToken);

    /// <summary>Returns one role.</summary>
    /// <param name="movieId">The movie's ID.</param>
    /// <param name="actorId">The actor's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">The role.</response>
    /// <response code="404">The actor has no role in this movie.</response>
    [HttpGet("{movieId:guid}/{actorId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieActorViewModel>> GetById(Guid movieId, Guid actorId, CancellationToken cancellationToken)
    {
        var role = await movieActorService.GetAsync(movieId, actorId, cancellationToken);
        return role is null ? NotFound() : role;
    }

    /// <summary>Adds a role: casts an actor in a movie.</summary>
    /// <param name="input">The movie, the actor and the role's details.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="201">The role was added; the body is the new role and <c>Location</c> points to it.</response>
    /// <response code="400">The input is invalid, the movie or actor doesn't exist, or the actor already has a role in this movie.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieActorViewModel>> Create(MovieActorCreateModel input, CancellationToken cancellationToken)
    {
        var result = await movieActorService.CreateAsync(input, cancellationToken);
        if (!result.Succeeded)
        {
            return ServiceError(result.Status, result.Error);
        }

        var movieId = input.MovieId!.Value;
        var actorId = input.ActorId!.Value;
        var role = await movieActorService.GetAsync(movieId, actorId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { movieId, actorId }, role);
    }

    /// <summary>Updates a role's character name, lead flag and billing order.</summary>
    /// <remarks>
    /// A role's movie and actor can't be changed: <c>movieId</c> and <c>actorId</c> in the body must match the URL.
    /// To move a role, delete it and add a new one.
    /// </remarks>
    /// <param name="movieId">The movie's ID.</param>
    /// <param name="actorId">The actor's ID.</param>
    /// <param name="input">The role's new details.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The role was updated.</response>
    /// <response code="400">The input is invalid or its movie and actor differ from the URL.</response>
    /// <response code="404">The actor has no role in this movie.</response>
    [HttpPut("{movieId:guid}/{actorId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(Guid movieId, Guid actorId, MovieActorUpdateModel input, CancellationToken cancellationToken)
    {
        if (input.MovieId != movieId || input.ActorId != actorId)
        {
            return Problem(
                detail: "A role's movie and actor can't be changed. Send the movieId and actorId from the URL.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return NoContentOrError(await movieActorService.UpdateAsync(input, cancellationToken));
    }

    /// <summary>Deletes a role. The movie and the actor themselves are kept.</summary>
    /// <param name="movieId">The movie's ID.</param>
    /// <param name="actorId">The actor's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The role was deleted.</response>
    /// <response code="404">The actor has no role in this movie.</response>
    [HttpDelete("{movieId:guid}/{actorId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(Guid movieId, Guid actorId, CancellationToken cancellationToken) =>
        NoContentOrError(await movieActorService.DeleteAsync(movieId, actorId, cancellationToken));
}
