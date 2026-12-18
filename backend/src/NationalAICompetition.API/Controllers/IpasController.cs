using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/ipas")]
[Authorize(Roles = AppRoles.ReportReaders)]
public class IpasController : ApiControllerBase
{
    [HttpPost("analyze/{submissionId:guid}")]
    [Authorize(Roles = AppRoles.Reviewers)]
    public ActionResult<ApiResponse<IpasReportResponse>> Analyze(Guid submissionId) =>
        NotImplementedYet<IpasReportResponse>(nameof(Analyze));

    [HttpGet("projects/{projectId:guid}/reports")]
    public ActionResult<ApiResponse<IReadOnlyList<IpasReportResponse>>> ByProject(Guid projectId) =>
        NotImplementedYet<IReadOnlyList<IpasReportResponse>>(nameof(ByProject));

    [HttpGet("reports/{reportId:guid}")]
    public ActionResult<ApiResponse<IpasReportResponse>> Get(Guid reportId) =>
        NotImplementedYet<IpasReportResponse>(nameof(Get));

    [HttpGet("reports/{reportId:guid}/download")]
    public ActionResult Download(Guid reportId) =>
        StatusCode(StatusCodes.Status501NotImplemented, ApiResponse<object>.Fail("IPAS report download is not implemented yet."));
}
