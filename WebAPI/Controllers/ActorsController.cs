using BLL.Common;
using BLL.Models.Actions;
using BLL.Models.ViewModels;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>Actors and the movies they play in. Every endpoint requires the Admin role.</summary>
[Route("api/actors")]
[Authorize(Roles = AppRoles.Admin)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class ActorsController(IActorService actorService) : ApiControllerBase
{
    /// <summary>Lists all actors with the movies they play in.</summary>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">All actors.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActorViewModel>>> GetAll(CancellationToken cancellationToken) =>
        await actorService.GetAllAsync(cancellationToken);

    /// <summary>Lists every actor's ID and name, for pickers such as a movie's cast.</summary>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">The ID and name of every actor.</response>
    [HttpGet("summaries")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActorSummaryViewModel>>> GetSummaries(CancellationToken cancellationToken) =>
        await actorService.GetSummariesAsync(cancellationToken);

    /// <summary>Returns one actor with the movies they play in.</summary>
    /// <param name="id">The actor's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">The actor.</response>
    /// <response code="404">No actor has this ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActorViewModel>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var actor = await actorService.GetByIdAsync(id, cancellationToken);
        return actor is null ? NotFound() : actor;
    }

    /// <summary>Adds an actor.</summary>
    /// <remarks><c>movieIds</c> adds a role without character details in each listed movie.</remarks>
    /// <param name="input">The actor's details and the IDs of their movies.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="201">The actor was added; the body is the new actor and <c>Location</c> points to it.</response>
    /// <response code="400">The input is invalid or one of the movies doesn't exist.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ActorViewModel>> Create(ActorCreateModel input, CancellationToken cancellationToken)
    {
        var result = await actorService.CreateAsync(input, cancellationToken);
        if (!result.Succeeded)
        {
            return ServiceError(result.Status, result.Error);
        }

        var actor = await actorService.GetByIdAsync(result.Value, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Value }, actor);
    }

    /// <summary>Updates an actor.</summary>
    /// <remarks>
    /// <c>movieIds</c> replaces the actor's movie list: roles in movies that stay listed keep their
    /// character details, roles in movies left out are removed.
    /// </remarks>
    /// <param name="id">The actor's ID.</param>
    /// <param name="input">The actor's new details and the IDs of their movies.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The actor was updated.</response>
    /// <response code="400">The input is invalid or one of the movies doesn't exist.</response>
    /// <response code="404">No actor has this ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(Guid id, ActorUpdateModel input, CancellationToken cancellationToken)
    {
        input.Id = id;
        return NoContentOrError(await actorService.UpdateAsync(input, cancellationToken));
    }

    /// <summary>Deletes an actor together with all of their roles.</summary>
    /// <param name="id">The actor's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The actor was deleted.</response>
    /// <response code="404">No actor has this ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        NoContentOrError(await actorService.DeleteAsync(id, cancellationToken));
}
