using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class Team : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public Guid LeaderId { get; set; }
    public TeamStatus Status { get; set; } = TeamStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public Project? Project { get; set; }
}
