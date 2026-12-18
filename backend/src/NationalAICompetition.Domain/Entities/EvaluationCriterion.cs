using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class EvaluationCriterion : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MaxScore { get; set; }
    public ProjectTrack? Track { get; set; }

    public ICollection<EvaluationScore> Scores { get; set; } = new List<EvaluationScore>();
}
