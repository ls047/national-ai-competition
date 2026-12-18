using NationalAICompetition.Domain.Enums;
using NationalAICompetition.Domain.Scoring;

namespace NationalAICompetition.Tests;

public class CompetitionRulesTests
{
    [Fact]
    public void EvaluationCriteria_SumToOneHundred()
    {
        Assert.Equal(100m, EvaluationCriteriaCatalog.TotalMaxScore);
        Assert.Equal(6, EvaluationCriteriaCatalog.All.Count);
    }

    [Theory]
    [InlineData(ProjectTrack.Software, 1, "NAIC-SW-001")]
    [InlineData(ProjectTrack.Hardware, 2, "NAIC-HW-002")]
    public void ProjectCodes_UseTheTrackPrefix(ProjectTrack track, int sequence, string expected)
    {
        Assert.Equal(expected, ProjectCodes.Format(track, sequence));
    }

    [Fact]
    public void Scores_MustStayInsideTheCriterionMaximum()
    {
        Assert.True(ScoreRules.IsWithinRange(20m, 20m));
        Assert.False(ScoreRules.IsWithinRange(21m, 20m));
        Assert.False(ScoreRules.IsWithinRange(-1m, 20m));
    }
}
