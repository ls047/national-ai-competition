namespace NationalAICompetition.Application.Interfaces;

public interface ITokenService
{
    AccessToken CreateAccessToken(Guid userId, string email, string fullName, IEnumerable<string> roles);
}

public sealed record AccessToken(string Token, DateTime ExpiresAt);
