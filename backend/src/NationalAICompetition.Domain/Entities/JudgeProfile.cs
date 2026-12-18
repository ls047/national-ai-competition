using NationalAICompetition.Domain.Common;

namespace NationalAICompetition.Domain.Entities;

public class JudgeProfile : Entity
{
    public Guid UserId { get; set; }
    public string Specialization { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<JudgeAssignment> Assignments { get; set; } = new List<JudgeAssignment>();
    public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
}
