namespace MTAuth.Application.Common.Abstractions;

public interface IAuditWriter
{
    Task WriteAsync(Guid tenantId, Guid? actorUserId, string action, string resource, string? metadata, CancellationToken cancellationToken);
}
