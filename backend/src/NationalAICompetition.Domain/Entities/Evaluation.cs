using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class Evaluation : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid JudgeId { get; set; }
    public JudgeProfile Judge { get; set; } = null!;
    public decimal TotalScore { get; set; }
    public string Comments { get; set; } = string.Empty;
    public EvaluationStatus Status { get; set; } = EvaluationStatus.Draft;
    public DateTime? SubmittedAt { get; set; }

    public ICollection<EvaluationScore> Scores { get; set; } = new List<EvaluationScore>();
}
