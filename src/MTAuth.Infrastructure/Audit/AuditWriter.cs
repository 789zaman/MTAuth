using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Audit;
using MTAuth.Infrastructure.Persistence;

namespace MTAuth.Infrastructure.Audit;

public sealed class AuditWriter : IAuditWriter
{
    private readonly ApplicationDbContext _dbContext;

    public AuditWriter(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task WriteAsync(Guid tenantId, Guid? actorUserId, string action, string resource, string? metadata, CancellationToken cancellationToken)
    {
        await _dbContext.AuditLogs.AddAsync(new AuditLog(tenantId, actorUserId, action, resource, metadata), cancellationToken);
    }
}
