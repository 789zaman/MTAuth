using MTAuth.Domain.Common;
using MTAuth.Domain.Users.Events;

namespace MTAuth.Domain.Users;

/// <summary>
/// User aggregate root.
/// </summary>
public sealed class User : AuditableTenantEntity
{
    private readonly List<RefreshToken> _refreshTokens = [];
    private readonly List<EmailVerificationToken> _emailVerificationTokens = [];
    private readonly List<PasswordResetToken> _passwordResetTokens = [];

    private User()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        DisplayName = string.Empty;
    }

    private User(Guid tenantId, string email, string passwordHash, string displayName)
    {
        TenantId = tenantId;
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        DisplayName = displayName.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
        RaiseDomainEvent(new UserRegisteredDomainEvent(TenantId, Id, Email, CreatedAt));
    }

    public string Email { get; private set; }

    public string PasswordHash { get; private set; }

    public string DisplayName { get; private set; }

    public bool IsEmailVerified { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public IReadOnlyCollection<EmailVerificationToken> EmailVerificationTokens => _emailVerificationTokens.AsReadOnly();

    public IReadOnlyCollection<PasswordResetToken> PasswordResetTokens => _passwordResetTokens.AsReadOnly();

    public static Result<User> Register(Guid tenantId, string email, string passwordHash, string displayName)
    {
        if (tenantId == Guid.Empty)
        {
            return Result<User>.Failure(new Error("Tenant.Required", "TenantId is required."));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<User>.Failure(new Error("User.EmailRequired", "Email is required."));
        }

        return Result<User>.Success(new User(tenantId, email, passwordHash, displayName));
    }

    public Result RecordSuccessfulLogin(DateTimeOffset now)
    {
        if (LockedUntil > now)
        {
            return Result.Failure(new Error("Auth.AccountLocked", "Account is temporarily locked."));
        }

        FailedLoginCount = 0;
        LockedUntil = null;
        UpdatedAt = now;
        RaiseDomainEvent(new UserLoggedInDomainEvent(TenantId, Id, now));
        return Result.Success();
    }

    public void RecordFailedLogin(DateTimeOffset now, int threshold, TimeSpan lockoutDuration)
    {
        FailedLoginCount++;
        if (FailedLoginCount >= threshold)
        {
            LockedUntil = now.Add(lockoutDuration);
        }

        UpdatedAt = now;
    }

    public RefreshToken IssueRefreshToken(string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
    {
        var token = RefreshToken.Issue(TenantId, Id, tokenHash, expiresAt, now);
        _refreshTokens.Add(token);
        return token;
    }

    public Result RotateRefreshToken(RefreshToken current, string nextTokenHash, DateTimeOffset nextExpiresAt, DateTimeOffset now)
    {
        if (!current.IsActive(now))
        {
            return Result.Failure(new Error("Auth.RefreshTokenInvalid", "Refresh token is invalid or expired."));
        }

        current.Revoke(now);
        _refreshTokens.Add(RefreshToken.Issue(TenantId, Id, nextTokenHash, nextExpiresAt, now));
        RaiseDomainEvent(new RefreshTokenRotatedDomainEvent(TenantId, Id, now));
        return Result.Success();
    }

    public EmailVerificationToken CreateEmailVerification(string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
    {
        var token = EmailVerificationToken.Create(TenantId, Id, tokenHash, expiresAt, now);
        _emailVerificationTokens.Add(token);
        RaiseDomainEvent(new EmailVerificationRequestedDomainEvent(TenantId, Id, Email, now));
        return token;
    }

    public Result VerifyEmail(EmailVerificationToken token, DateTimeOffset now)
    {
        if (!token.IsActive(now))
        {
            return Result.Failure(new Error("Auth.EmailVerificationInvalid", "Email verification token is invalid or expired."));
        }

        token.Consume(now);
        IsEmailVerified = true;
        UpdatedAt = now;
        return Result.Success();
    }

    public PasswordResetToken CreatePasswordReset(string tokenHash, DateTimeOffset expiresAt, DateTimeOffset now)
    {
        var token = PasswordResetToken.Create(TenantId, Id, tokenHash, expiresAt, now);
        _passwordResetTokens.Add(token);
        RaiseDomainEvent(new PasswordResetRequestedDomainEvent(TenantId, Id, Email, now));
        return token;
    }

    public Result ResetPassword(PasswordResetToken token, string passwordHash, DateTimeOffset now)
    {
        if (!token.IsActive(now))
        {
            return Result.Failure(new Error("Auth.PasswordResetInvalid", "Password reset token is invalid or expired."));
        }

        token.Consume(now);
        PasswordHash = passwordHash;
        FailedLoginCount = 0;
        LockedUntil = null;
        UpdatedAt = now;
        return Result.Success();
    }
}
