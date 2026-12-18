using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/reviews")]
[Authorize(Roles = AppRoles.Reviewers)]
public class ReviewsController : ApiControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<TechnicalReviewResponse>>> List() =>
        NotImplementedYet<IReadOnlyList<TechnicalReviewResponse>>(nameof(List));

    [HttpGet("{projectId:guid}")]
    public ActionResult<ApiResponse<IReadOnlyList<TechnicalReviewResponse>>> Get(Guid projectId) =>
        NotImplementedYet<IReadOnlyList<TechnicalReviewResponse>>(nameof(Get));

    [HttpPost("{projectId:guid}")]
    public ActionResult<ApiResponse<TechnicalReviewResponse>> Create(Guid projectId, [FromBody] CreateReviewRequest request) =>
        NotImplementedYet<TechnicalReviewResponse>(nameof(Create));

    [HttpPatch("{projectId:guid}/status")]
    public ActionResult<ApiResponse<TechnicalReviewResponse>> UpdateStatus(Guid projectId, [FromBody] UpdateReviewStatusRequest request) =>
        NotImplementedYet<TechnicalReviewResponse>(nameof(UpdateStatus));
}
