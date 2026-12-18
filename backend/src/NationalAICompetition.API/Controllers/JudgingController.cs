using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/judging")]
[Authorize]
public class JudgingController : ApiControllerBase
{
    [HttpGet("assignments")]
    [Authorize(Roles = AppRoles.Judge)]
    public ActionResult<ApiResponse<IReadOnlyList<AssignmentResponse>>> Assignments() =>
        NotImplementedYet<IReadOnlyList<AssignmentResponse>>(nameof(Assignments));

    [HttpGet("projects/{projectCode}")]
    [Authorize(Roles = AppRoles.Judge)]
    public ActionResult<ApiResponse<AnonymousProjectResponse>> Project(string projectCode) =>
        NotImplementedYet<AnonymousProjectResponse>(nameof(Project));

    [HttpPost("assignments")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<AssignmentResponse>> Assign([FromBody] CreateAssignmentRequest request) =>
        NotImplementedYet<AssignmentResponse>(nameof(Assign));

    [HttpPost("evaluations")]
    [Authorize(Roles = AppRoles.Judge)]
    public ActionResult<ApiResponse<EvaluationResponse>> Evaluate([FromBody] SubmitEvaluationRequest request) =>
        NotImplementedYet<EvaluationResponse>(nameof(Evaluate));

    [HttpGet("evaluations/{projectId:guid}")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<IReadOnlyList<EvaluationResponse>>> Evaluations(Guid projectId) =>
        NotImplementedYet<IReadOnlyList<EvaluationResponse>>(nameof(Evaluations));
}
