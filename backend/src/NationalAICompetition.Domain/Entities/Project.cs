using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class Project : Entity
{
    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProblemStatement { get; set; } = string.Empty;
    public string ProposedSolution { get; set; } = string.Empty;
    public string? AiTechnologies { get; set; }
    public string? ProgrammingLanguages { get; set; }
    public string? FrameworksAndLibraries { get; set; }
    public string? AiModels { get; set; }
    public string? Category { get; set; }
    public ProjectTrack Track { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public string? ProjectCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProjectSubmission> Submissions { get; set; } = new List<ProjectSubmission>();
    public ICollection<TechnicalReview> TechnicalReviews { get; set; } = new List<TechnicalReview>();
    public ICollection<JudgeAssignment> JudgeAssignments { get; set; } = new List<JudgeAssignment>();
    public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    public ICollection<IpasReport> IpasReports { get; set; } = new List<IpasReport>();
}
