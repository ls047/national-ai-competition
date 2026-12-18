using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class EvaluationScore : Entity
{
    public Guid EvaluationId { get; set; }
    public Evaluation Evaluation { get; set; } = null!;
    public Guid CriteriaId { get; set; }
    public EvaluationCriterion Criterion { get; set; } = null!;
    public decimal Score { get; set; }
    public string? Comment { get; set; }
}
