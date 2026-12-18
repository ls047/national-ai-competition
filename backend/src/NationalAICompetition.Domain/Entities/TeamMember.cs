using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class TeamMember : Entity
{
    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public Guid UserId { get; set; }
    public string MemberRole { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
