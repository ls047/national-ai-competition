using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Application.DTOs;
using NationalAICompetition.Domain.Identity;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/projects")]
[Authorize]
public class ProjectsController : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<ProjectResponse>> Create([FromBody] SaveProjectRequest request) =>
        NotImplementedYet<ProjectResponse>(nameof(Create));

    [HttpGet]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<IReadOnlyList<ProjectResponse>>> List() =>
        NotImplementedYet<IReadOnlyList<ProjectResponse>>(nameof(List));

    [HttpGet("{id:guid}")]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<ProjectResponse>> Get(Guid id) =>
        NotImplementedYet<ProjectResponse>(nameof(Get));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<ProjectResponse>> Update(Guid id, [FromBody] SaveProjectRequest request) =>
        NotImplementedYet<ProjectResponse>(nameof(Update));

    [HttpPost("{id:guid}/submit")]
    [Authorize(Roles = AppRoles.Participant)]
    public ActionResult<ApiResponse<ProjectSubmissionResponse>> Submit(Guid id) =>
        NotImplementedYet<ProjectSubmissionResponse>(nameof(Submit));

    [HttpGet("{id:guid}/submissions")]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<IReadOnlyList<ProjectSubmissionResponse>>> Submissions(Guid id) =>
        NotImplementedYet<IReadOnlyList<ProjectSubmissionResponse>>(nameof(Submissions));

    [HttpPost("{id:guid}/files")]
    [Authorize(Roles = AppRoles.Participant)]
    [RequestSizeLimit(104_857_600)]
    [Consumes("multipart/form-data")]
    public ActionResult<ApiResponse<ProjectSubmissionResponse>> Upload(Guid id, IFormFile file, [FromForm] string category) =>
        NotImplementedYet<ProjectSubmissionResponse>(nameof(Upload));

    [HttpGet("{id:guid}/status")]
    [Authorize(Roles = AppRoles.ProjectReaders)]
    public ActionResult<ApiResponse<ProjectStatusResponse>> Status(Guid id) =>
        NotImplementedYet<ProjectStatusResponse>(nameof(Status));
}
