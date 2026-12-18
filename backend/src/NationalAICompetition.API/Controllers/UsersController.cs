using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/users")]
[Authorize(Roles = AppRoles.Admins)]
public class UsersController : ApiControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<CurrentUserResponse>>> List() =>
        NotImplementedYet<IReadOnlyList<CurrentUserResponse>>(nameof(List));

    [HttpGet("{id:guid}")]
    public ActionResult<ApiResponse<CurrentUserResponse>> Get(Guid id) =>
        NotImplementedYet<CurrentUserResponse>(nameof(Get));

    [HttpPost]
    public ActionResult<ApiResponse<CurrentUserResponse>> Create([FromBody] CreateUserRequest request) =>
        NotImplementedYet<CurrentUserResponse>(nameof(Create));

    [HttpPut("{id:guid}")]
    public ActionResult<ApiResponse<CurrentUserResponse>> Update(Guid id, [FromBody] UpdateUserRequest request) =>
        NotImplementedYet<CurrentUserResponse>(nameof(Update));

    [HttpPatch("{id:guid}/status")]
    public ActionResult<ApiResponse<CurrentUserResponse>> UpdateStatus(Guid id, [FromBody] UpdateUserStatusRequest request) =>
        NotImplementedYet<CurrentUserResponse>(nameof(UpdateStatus));
}
