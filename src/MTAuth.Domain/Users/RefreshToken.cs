using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users;

public sealed class RefreshToken : AuditableTenantEntity
{
    private RefreshToken()
    {
        TokenHash = string.Empty;
    }

    private RefreshToken(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
    {
        TenantId = tenantId;
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static RefreshToken Issue(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now) =>
        new(tenantId, userId, tokenHash, expiresAt, now);

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public void Revoke(DateTimeOffset now)
    {
        RevokedAt = now;
        UpdatedAt = now;
    }
}
