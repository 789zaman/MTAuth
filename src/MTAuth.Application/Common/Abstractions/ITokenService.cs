namespace MTAuth.Application.Common.Abstractions;

public interface ITokenService
{
    string CreateAccessToken(Guid tenantId, Guid userId, string email, IReadOnlyCollection<string> permissions);

    string CreateRefreshToken();

    string HashToken(string token);
}
