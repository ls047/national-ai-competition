using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController : ApiControllerBase
{
    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<AdminDashboardResponse>> Admin() =>
        NotImplementedYet<AdminDashboardResponse>(nameof(Admin));

    [HttpGet("participant")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<ParticipantDashboardResponse>> Participant() =>
        NotImplementedYet<ParticipantDashboardResponse>(nameof(Participant));

    [HttpGet("judge")]
    [Authorize(Roles = AppRoles.Judge)]
    public ActionResult<ApiResponse<JudgeDashboardResponse>> Judge() =>
        NotImplementedYet<JudgeDashboardResponse>(nameof(Judge));
}
