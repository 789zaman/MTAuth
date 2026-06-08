using Microsoft.EntityFrameworkCore;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Tenants;

namespace MTAuth.Infrastructure.Persistence.Repositories;

public sealed class TenantRepository : ITenantRepository
{
    private readonly ApplicationDbContext _dbContext;

    public TenantRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken) =>
        _dbContext.Tenants.AnyAsync(x => x.Slug == slug.ToLower(), cancellationToken);

    public Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken) =>
        _dbContext.Tenants.SingleOrDefaultAsync(x => x.Id == tenantId && x.IsActive, cancellationToken);

    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken) =>
        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);
}
