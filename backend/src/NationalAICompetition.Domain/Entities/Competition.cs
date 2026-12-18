using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class Competition : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? RegistrationOpensAt { get; set; }
    public DateTime? RegistrationClosesAt { get; set; }
    public DateTime? SubmissionDeadline { get; set; }
    public int MaxTeamMembers { get; set; } = 5;
    public bool ResultsPublished { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
