using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class JudgeAssignment : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid JudgeId { get; set; }
    public JudgeProfile Judge { get; set; } = null!;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}
