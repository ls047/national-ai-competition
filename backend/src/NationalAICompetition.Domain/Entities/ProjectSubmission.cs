using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class ProjectSubmission : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int VersionNumber { get; set; }
    public string? SourceCodePath { get; set; }
    public string? DocumentationPath { get; set; }
    public string? VideoPath { get; set; }
    public string? RepositoryUrl { get; set; }
    public string Sha256Hash { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsFinalVersion { get; set; }

    public ICollection<IpasReport> IpasReports { get; set; } = new List<IpasReport>();
}
