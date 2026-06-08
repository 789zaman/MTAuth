using MTAuth.Domain.Tenants;

namespace MTAuth.Application.Common.Abstractions;

public interface ITenantRepository
{
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken);

    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
}
