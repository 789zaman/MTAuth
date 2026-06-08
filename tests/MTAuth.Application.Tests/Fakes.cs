using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Tenants;
using MTAuth.Domain.Users;

namespace MTAuth.Application.Tests;

internal sealed class FakeTenantRepository : ITenantRepository
{
    private readonly List<Tenant> _tenants = [];

    public IReadOnlyCollection<Tenant> Tenants => _tenants;

    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken) =>
        Task.FromResult(_tenants.Any(x => x.Slug == slug.ToLowerInvariant()));

    public Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken) =>
        Task.FromResult(_tenants.SingleOrDefault(x => x.Id == tenantId));

    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        _tenants.Add(tenant);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = [];

    public IReadOnlyCollection<User> Users => _users;

    public Task<bool> ExistsByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken) =>
        Task.FromResult(_users.Any(x => x.TenantId == tenantId && x.Email == email.ToLowerInvariant()));

    public Task<User?> GetByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken) =>
        Task.FromResult(_users.SingleOrDefault(x => x.TenantId == tenantId && x.Email == email.ToLowerInvariant()));

    public Task<User?> GetByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(_users.SingleOrDefault(x => x.TenantId == tenantId && x.Id == userId));

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        _users.Add(user);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.FromResult(1);
    }
}

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => $"hashed:{password}";

    public bool Verify(string password, string passwordHash) => passwordHash == Hash(password);
}

internal sealed class FakeTokenService : ITokenService
{
    private int _counter;

    public string CreateAccessToken(Guid tenantId, Guid userId, string email, IReadOnlyCollection<string> permissions) => $"access:{tenantId}:{userId}:{email}";

    public string CreateRefreshToken() => $"refresh:{++_counter}";

    public string HashToken(string token) => $"hash:{token}";
}

internal sealed class FakeClock : IDateTimeProvider
{
    public DateTimeOffset UtcNow { get; init; } = new(2026, 6, 8, 0, 0, 0, TimeSpan.Zero);
}

internal sealed class FakeEmailService : IEmailService
{
    public int VerificationEmails { get; private set; }

    public int PasswordResetEmails { get; private set; }

    public Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken)
    {
        VerificationEmails++;
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken)
    {
        PasswordResetEmails++;
        return Task.CompletedTask;
    }
}
