using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users;

public sealed class PasswordResetToken : AuditableTenantEntity
{
    private PasswordResetToken()
    {
        TokenHash = string.Empty;
    }

    private PasswordResetToken(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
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

    public DateTimeOffset? ConsumedAt { get; private set; }

    public static PasswordResetToken Create(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now) =>
        new(tenantId, userId, tokenHash, expiresAt, now);

    public bool IsActive(DateTimeOffset now) => ConsumedAt is null && ExpiresAt > now;

    public void Consume(DateTimeOffset now)
    {
        ConsumedAt = now;
        UpdatedAt = now;
    }
}
