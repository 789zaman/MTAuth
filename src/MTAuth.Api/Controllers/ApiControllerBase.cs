using Microsoft.AspNetCore.Mvc;
using MTAuth.Domain.Common;

namespace MTAuth.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult(Result result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return ToProblem(result.Error);
    }

    protected IActionResult FromResult<T>(Result<T> result, Func<T, IActionResult> onSuccess)
    {
        if (result.IsSuccess && result.Value is not null)
        {
            return onSuccess(result.Value);
        }

        return ToProblem(result.Error);
    }

    private ObjectResult ToProblem(Error error)
    {
        var status = error.Code switch
        {
            string code when code.Contains("NotFound", StringComparison.OrdinalIgnoreCase) => StatusCodes.Status404NotFound,
            string code when code.Contains("InvalidCredentials", StringComparison.OrdinalIgnoreCase) => StatusCodes.Status401Unauthorized,
            string code when code.Contains("Locked", StringComparison.OrdinalIgnoreCase) => StatusCodes.Status423Locked,
            string code when code.Contains("Already", StringComparison.OrdinalIgnoreCase) => StatusCodes.Status409Conflict,
            string code when code.Contains("Validation", StringComparison.OrdinalIgnoreCase) => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status400BadRequest
        };

        return Problem(statusCode: status, title: error.Code, detail: error.Message);
    }
}
