using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users;

public sealed class EmailVerificationToken : AuditableTenantEntity
{
    private EmailVerificationToken()
    {
        TokenHash = string.Empty;
    }

    private EmailVerificationToken(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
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

    public static EmailVerificationToken Create(Guid tenantId, Guid userId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now) =>
        new(tenantId, userId, tokenHash, expiresAt, now);

    public bool IsActive(DateTimeOffset now) => ConsumedAt is null && ExpiresAt > now;

    public void Consume(DateTimeOffset now)
    {
        ConsumedAt = now;
        UpdatedAt = now;
    }
}
