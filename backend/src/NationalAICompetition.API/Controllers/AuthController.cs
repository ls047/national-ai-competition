using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/auth")]
public class AuthController : ApiControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<AuthResponse>> Register([FromBody] RegisterRequest request) =>
        NotImplementedYet<AuthResponse>(nameof(Register));

    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<AuthResponse>> Login([FromBody] LoginRequest request) =>
        NotImplementedYet<AuthResponse>(nameof(Login));

    [HttpPost("logout")]
    [Authorize]
    public ActionResult<ApiResponse<object>> Logout() =>
        NotImplementedYet<object>(nameof(Logout));

    [HttpGet("me")]
    [Authorize]
    public ActionResult<ApiResponse<CurrentUserResponse>> Me() =>
        NotImplementedYet<CurrentUserResponse>(nameof(Me));

    [HttpPost("refresh")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request) =>
        NotImplementedYet<AuthResponse>(nameof(Refresh));
}
