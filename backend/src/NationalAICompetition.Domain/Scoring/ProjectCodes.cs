using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Scoring;

public static class ProjectCodes
{
    public static string Format(ProjectTrack track, int sequence)
    {
        var prefix = track == ProjectTrack.Software ? "NAIC-SW" : "NAIC-HW";
        return $"{prefix}-{sequence:000}";
    }
}
