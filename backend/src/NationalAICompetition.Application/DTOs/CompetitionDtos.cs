using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Application.DTOs;

public record RegisterRequest(string FullName, string Email, string Password, string? PhoneNumber);
public record LoginRequest(string Email, string Password);
public record RefreshTokenRequest(string RefreshToken);
public record AuthResponse(string AccessToken, DateTime ExpiresAt, CurrentUserResponse User);
public record CurrentUserResponse(Guid Id, string FullName, string Email, string? PhoneNumber, IReadOnlyList<string> Roles, bool IsActive);

public record CreateUserRequest(string FullName, string Email, string Password, string? PhoneNumber, string Role);
public record UpdateUserRequest(string FullName, string? PhoneNumber, string? Role);
public record UpdateUserStatusRequest(bool IsActive);

public record CreateTeamRequest(string Name, string Description, string Governorate, string Institution);
public record UpdateTeamRequest(string Name, string Description, string Governorate, string Institution);
public record AddTeamMemberRequest(Guid UserId, string MemberRole);
public record TeamMemberResponse(Guid Id, Guid UserId, string MemberRole, DateTime JoinedAt);
public record TeamResponse(
    Guid Id,
    string Name,
    string Description,
    string Governorate,
    string Institution,
    Guid LeaderId,
    TeamStatus Status,
    DateTime CreatedAt);

public record SaveProjectRequest(
    string Title,
    string Description,
    string ProblemStatement,
    string ProposedSolution,
    ProjectTrack Track,
    string? AiTechnologies,
    string? ProgrammingLanguages,
    string? FrameworksAndLibraries,
    string? AiModels,
    string? Category,
    string? RepositoryUrl);

public record ProjectResponse(
    Guid Id,
    Guid TeamId,
    string Title,
    string? ProjectCode,
    ProjectTrack Track,
    ProjectStatus Status,
    DateTime CreatedAt);

public record ProjectSubmissionResponse(
    Guid Id,
    Guid ProjectId,
    int VersionNumber,
    string? SourceCodePath,
    string? DocumentationPath,
    string? VideoPath,
    string? RepositoryUrl,
    string Sha256Hash,
    DateTime SubmittedAt,
    bool IsFinalVersion);

public record ProjectStatusResponse(Guid ProjectId, ProjectStatus Status, string? ProjectCode);

public record CreateReviewRequest(TechnicalReviewStatus Status, string Notes);
public record UpdateReviewStatusRequest(TechnicalReviewStatus Status, string Notes);
public record TechnicalReviewResponse(
    Guid Id,
    Guid ProjectId,
    Guid ReviewerId,
    TechnicalReviewStatus Status,
    string Notes,
    DateTime ReviewedAt);

public record IpasReportResponse(
    Guid Id,
    Guid ProjectId,
    Guid SubmissionId,
    IpasAnalysisStatus AnalysisStatus,
    string Languages,
    string Frameworks,
    string CodeStatistics,
    string SecurityFindings,
    string SimilarityResults,
    string PerformanceResults,
    string Sha256Hash,
    bool FindingsAreSimulated,
    DateTime CreatedAt);

public record CreateAssignmentRequest(Guid ProjectId, Guid JudgeId);
public record AssignmentResponse(Guid Id, Guid ProjectId, string? ProjectCode, Guid JudgeId, DateTime AssignedAt);
public record AnonymousProjectResponse(
    string ProjectCode,
    string Title,
    string Description,
    string ProblemStatement,
    string ProposedSolution,
    ProjectTrack Track,
    string? AiTechnologies,
    string? ProgrammingLanguages,
    string? FrameworksAndLibraries,
    string? AiModels);
public record EvaluationScoreInput(Guid CriteriaId, decimal Score, string? Comment);
public record SubmitEvaluationRequest(Guid ProjectId, string Comments, IReadOnlyList<EvaluationScoreInput> Scores);
public record EvaluationResponse(Guid Id, Guid ProjectId, Guid JudgeId, decimal TotalScore, EvaluationStatus Status, DateTime? SubmittedAt);

public record RankingEntryResponse(int Rank, string ProjectCode, string Title, ProjectTrack Track, decimal Score, string? TeamName);
public record PublishResultsRequest(bool Publish);

public record AdminDashboardResponse(
    int TotalParticipants,
    int TotalTeams,
    int TotalProjects,
    int SoftwareProjects,
    int HardwareProjects,
    int AwaitingTechnicalReview,
    int ApprovedProjects,
    int QualifiedProjects,
    IReadOnlyDictionary<string, int> GovernorateDistribution);

public record ParticipantDashboardResponse(
    string? TeamName,
    TeamStatus? TeamStatus,
    string? ProjectTitle,
    ProjectStatus? ProjectStatus,
    string? ProjectCode,
    DateTime? SubmissionDeadline,
    int UnreadNotifications);

public record JudgeDashboardResponse(int AssignedProjects, int PendingEvaluations, int CompletedEvaluations);
