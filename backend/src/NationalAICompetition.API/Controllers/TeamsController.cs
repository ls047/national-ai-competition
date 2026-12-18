using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/teams")]
[Authorize]
public class TeamsController : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<TeamResponse>> Create([FromBody] CreateTeamRequest request) =>
        NotImplementedYet<TeamResponse>(nameof(Create));

    [HttpGet]
    [Authorize(Roles = AppRoles.Admins)]
    public ActionResult<ApiResponse<IReadOnlyList<TeamResponse>>> List() =>
        NotImplementedYet<IReadOnlyList<TeamResponse>>(nameof(List));

    [HttpGet("{id:guid}")]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<TeamResponse>> Get(Guid id) =>
        NotImplementedYet<TeamResponse>(nameof(Get));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<TeamResponse>> Update(Guid id, [FromBody] UpdateTeamRequest request) =>
        NotImplementedYet<TeamResponse>(nameof(Update));

    [HttpPost("{id:guid}/members")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<TeamMemberResponse>> AddMember(Guid id, [FromBody] AddTeamMemberRequest request) =>
        NotImplementedYet<TeamMemberResponse>(nameof(AddMember));

    [HttpDelete("{id:guid}/members/{userId:guid}")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<object>> RemoveMember(Guid id, Guid userId) =>
        NotImplementedYet<object>(nameof(RemoveMember));

    [HttpGet("{id:guid}/members")]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<IReadOnlyList<TeamMemberResponse>>> Members(Guid id) =>
        NotImplementedYet<IReadOnlyList<TeamMemberResponse>>(nameof(Members));
}
