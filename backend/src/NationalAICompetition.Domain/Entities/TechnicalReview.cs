using NationalAICompetition.Domain.Common;
using NationalAICompetition.Domain.Enums;

namespace NationalAICompetition.Domain.Entities;

public class TechnicalReview : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid ReviewerId { get; set; }
    public TechnicalReviewStatus Status { get; set; } = TechnicalReviewStatus.Pending;
    public string Notes { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
}
