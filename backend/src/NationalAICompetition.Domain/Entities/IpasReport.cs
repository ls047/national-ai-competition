using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class IpasReport : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid SubmissionId { get; set; }
    public ProjectSubmission Submission { get; set; } = null!;
    public IpasAnalysisStatus AnalysisStatus { get; set; } = IpasAnalysisStatus.Pending;
    public string Languages { get; set; } = "{}";
    public string Frameworks { get; set; } = "{}";
    public string CodeStatistics { get; set; } = "{}";
    public string SecurityFindings { get; set; } = "[]";
    public string SimilarityResults { get; set; } = "{}";
    public string PerformanceResults { get; set; } = "{}";
    public string Sha256Hash { get; set; } = string.Empty;
    public string? ReportPath { get; set; }
    public bool FindingsAreSimulated { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
