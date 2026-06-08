namespace MTAuth.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "MTAuth";

    public string Audience { get; init; } = "MTAuth.Api";

    public string SigningKey { get; init; } = "development-key-change-me-development-key-change-me";

    public int AccessTokenMinutes { get; init; } = 15;
}
