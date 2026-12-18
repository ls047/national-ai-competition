using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/results")]
public class ResultsController : ApiControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public ActionResult<ApiResponse<IReadOnlyList<RankingEntryResponse>>> All() =>
        NotImplementedYet<IReadOnlyList<RankingEntryResponse>>(nameof(All));

    [HttpGet("software")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<IReadOnlyList<RankingEntryResponse>>> Software() =>
        NotImplementedYet<IReadOnlyList<RankingEntryResponse>>(nameof(Software));

    [HttpGet("hardware")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<IReadOnlyList<RankingEntryResponse>>> Hardware() =>
        NotImplementedYet<IReadOnlyList<RankingEntryResponse>>(nameof(Hardware));

    [HttpPost("calculate")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<IReadOnlyList<RankingEntryResponse>>> Calculate() =>
        NotImplementedYet<IReadOnlyList<RankingEntryResponse>>(nameof(Calculate));

    [HttpPost("publish")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<object>> Publish([FromBody] PublishResultsRequest request) =>
        NotImplementedYet<object>(nameof(Publish));

    [HttpGet("export")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult Export() =>
        StatusCode(StatusCodes.Status501NotImplemented, ApiResponse<object>.Fail("Results export is not implemented yet."));
}
