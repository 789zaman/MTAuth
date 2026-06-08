using MTAuth.Domain.Common;

namespace MTAuth.Domain.Audit;

public sealed class AuditLog : AuditableTenantEntity
{
    private AuditLog()
    {
        Action = string.Empty;
        Resource = string.Empty;
    }

    public AuditLog(Guid tenantId, Guid? actorUserId, string action, string resource, string? metadata)
    {
        TenantId = tenantId;
        ActorUserId = actorUserId;
        Action = action;
        Resource = resource;
        Metadata = metadata;
    }

    public Guid? ActorUserId { get; private set; }

    public string Action { get; private set; }

    public string Resource { get; private set; }

    public string? Metadata { get; private set; }
}
