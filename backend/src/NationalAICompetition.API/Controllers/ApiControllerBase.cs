using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;

namespace NationalAICompetition.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> NotImplementedYet<T>(string feature) =>
        StatusCode(StatusCodes.Status501NotImplemented, ApiResponse<T>.Fail($"{feature} is not implemented yet."));
}
