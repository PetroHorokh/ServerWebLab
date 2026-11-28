using System.Net.Mime;
using BLL.Common;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>Base class of the API controllers: JSON responses and the mapping of service results to HTTP responses.</summary>
[ApiController]
[Produces(MediaTypeNames.Application.Json)]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Returns 204 No Content for a successful result and the matching error response otherwise.</summary>
    /// <param name="result">The service result.</param>
    protected ActionResult NoContentOrError(ServiceResult result) =>
        result.Succeeded ? NoContent() : ServiceError(result.Status, result.Error);

    /// <summary>Maps a failed service result to 404 Not Found, 403 Forbidden or 400 Bad Request with a problem details body.</summary>
    /// <param name="status">The failed result's status.</param>
    /// <param name="error">The user-facing error message.</param>
    protected ActionResult ServiceError(ServiceResultStatus status, string? error) => status switch
    {
        ServiceResultStatus.NotFound => NotFound(),
        ServiceResultStatus.Forbidden => Problem(detail: error, statusCode: StatusCodes.Status403Forbidden),
        _ => Problem(detail: error, statusCode: StatusCodes.Status400BadRequest),
    };
}
