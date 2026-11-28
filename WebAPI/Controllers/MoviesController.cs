using BLL.Common;
using BLL.Models.Actions;
using BLL.Models.ViewModels;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>Movies and their cast. Anyone, including guests, can read them; adding, editing and deleting requires the Admin role.</summary>
[Route("api/movies")]
[Authorize(Roles = AppRoles.Admin)]
public class MoviesController(IMovieService movieService) : ApiControllerBase
{
    /// <summary>Lists all movies with their actors.</summary>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">All movies.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MovieViewModel>>> GetAll(CancellationToken cancellationToken) =>
        await movieService.GetAllAsync(cancellationToken);

    /// <summary>Lists every movie's ID, title and release year, for pickers such as an actor's movies.</summary>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">The ID, title and release year of every movie.</response>
    [HttpGet("summaries")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MovieSummaryViewModel>>> GetSummaries(CancellationToken cancellationToken) =>
        await movieService.GetSummariesAsync(cancellationToken);

    /// <summary>Returns one movie with its full cast: character names, lead roles and billing order.</summary>
    /// <remarks>The movie's chat is available from <c>GET /api/chat/movies/{movieId}/messages</c>.</remarks>
    /// <param name="id">The movie's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="200">The movie and its cast.</response>
    /// <response code="404">No movie has this ID.</response>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDetailsViewModel>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var movie = await movieService.GetDetailsAsync(id, cancellationToken);
        return movie is null ? NotFound() : movie;
    }

    /// <summary>Adds a movie. Requires the Admin role.</summary>
    /// <remarks><c>actorIds</c> adds a role without character details for each listed actor.</remarks>
    /// <param name="input">The movie's details and the IDs of its actors.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="201">The movie was added; the body is the new movie and <c>Location</c> points to it.</response>
    /// <response code="400">The input is invalid or one of the actors doesn't exist.</response>
    /// <response code="401">Nobody is signed in.</response>
    /// <response code="403">The signed-in user isn't an admin.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<MovieDetailsViewModel>> Create(MovieCreateModel input, CancellationToken cancellationToken)
    {
        var result = await movieService.CreateAsync(input, cancellationToken);
        if (!result.Succeeded)
        {
            return ServiceError(result.Status, result.Error);
        }

        var movie = await movieService.GetDetailsAsync(result.Value, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Value }, movie);
    }

    /// <summary>Updates a movie. Requires the Admin role.</summary>
    /// <remarks>
    /// <c>actorIds</c> replaces the movie's actor list: roles of actors who stay listed keep their
    /// character details, roles of actors left out are removed.
    /// </remarks>
    /// <param name="id">The movie's ID.</param>
    /// <param name="input">The movie's new details and the IDs of its actors.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The movie was updated.</response>
    /// <response code="400">The input is invalid or one of the actors doesn't exist.</response>
    /// <response code="401">Nobody is signed in.</response>
    /// <response code="403">The signed-in user isn't an admin.</response>
    /// <response code="404">No movie has this ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(Guid id, MovieUpdateModel input, CancellationToken cancellationToken)
    {
        input.Id = id;
        return NoContentOrError(await movieService.UpdateAsync(input, cancellationToken));
    }

    /// <summary>Deletes a movie together with its roles and its chat. Requires the Admin role.</summary>
    /// <param name="id">The movie's ID.</param>
    /// <param name="cancellationToken">Aborts the request.</param>
    /// <response code="204">The movie was deleted.</response>
    /// <response code="401">Nobody is signed in.</response>
    /// <response code="403">The signed-in user isn't an admin.</response>
    /// <response code="404">No movie has this ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        NoContentOrError(await movieService.DeleteAsync(id, cancellationToken));
}
