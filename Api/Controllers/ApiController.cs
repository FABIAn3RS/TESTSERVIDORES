using Api.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiController : ControllerBase
{
    protected readonly ISender Sender;

    protected ApiController(ISender sender)
    {
        Sender = sender;
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok();
        }

        return MapFailure(result);
    }

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return MapFailure(result);
    }

    private IActionResult MapFailure(Result result)
    {
        return result.Error.Code switch
        {
            var code when code.EndsWith("NotFound") || code.EndsWith("NotFound") => NotFound(
                CreateProblemDetails("No Encontrado", StatusCodes.Status404NotFound, result.Error)
            ),
            var code when code.EndsWith("Validation") || code.EndsWith("Invalid") => BadRequest(
                CreateProblemDetails(
                    "Error de Validación",
                    StatusCodes.Status400BadRequest,
                    result.Error
                )
            ),
            _ => BadRequest(
                CreateProblemDetails(
                    "Petición Incorrecta",
                    StatusCodes.Status400BadRequest,
                    result.Error
                )
            ),
        };
    }

    private ProblemDetails CreateProblemDetails(string title, int status, Error error)
    {
        return new ProblemDetails
        {
            Title = title,
            Status = status,
            Detail = error.Message,
            Extensions = { { "errorCode", error.Code } },
        };
    }
}
