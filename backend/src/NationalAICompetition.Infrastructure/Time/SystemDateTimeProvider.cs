using NationalAICompetition.Application.Interfaces;

namespace NationalAICompetition.Infrastructure.Time;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
