namespace NationalAICompetition.Domain.Scoring;

public sealed record CriterionDefinition(string Name, string Description, decimal MaxScore);

public static class EvaluationCriteriaCatalog
{
    public static IReadOnlyList<CriterionDefinition> All { get; } =
    [
        new("Innovation and Creativity", "Originality of the idea and the approach.", 20m),
        new("AI Utilization", "Depth and appropriateness of the artificial intelligence used.", 20m),
        new("Project Efficiency and Results", "How effectively the project performs and what results it produces.", 15m),
        new("Problem Solving and Social Impact", "Clarity of the problem and the value of the proposed impact.", 15m),
        new("Presentation and Documentation", "Quality of the explanation, documentation, and demonstration.", 10m),
        new("Track-Specific Technical Criteria", "Technical quality for the selected software or hardware track.", 20m)
    ];

    public static decimal TotalMaxScore => All.Sum(criterion => criterion.MaxScore);
}

public static class ScoreRules
{
    public static bool IsWithinRange(decimal score, decimal maxScore) =>
        score >= 0 && score <= maxScore;
}
