using Microsoft.EntityFrameworkCore;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Users;

namespace MTAuth.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _dbContext;

    public UserRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken) =>
        _dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.Email == email.ToLower(), cancellationToken);

    public Task<User?> GetByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken) =>
        _dbContext.Users
            .Include(x => x.RefreshTokens)
            .Include(x => x.EmailVerificationTokens)
            .Include(x => x.PasswordResetTokens)
            .SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Email == email.ToLower(), cancellationToken);

    public Task<User?> GetByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Users
            .Include(x => x.RefreshTokens)
            .Include(x => x.EmailVerificationTokens)
            .Include(x => x.PasswordResetTokens)
            .SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == userId, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken) =>
        await _dbContext.Users.AddAsync(user, cancellationToken);
}
