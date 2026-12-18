namespace NationalAICompetition.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
