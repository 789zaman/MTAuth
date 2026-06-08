using MTAuth.Domain.Users;

namespace MTAuth.Application.Common.Abstractions;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);
}
