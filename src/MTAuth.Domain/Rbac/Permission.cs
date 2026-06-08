using MTAuth.Domain.Common;

namespace MTAuth.Domain.Rbac;

public sealed class Permission : AuditableTenantEntity
{
    private Permission()
    {
        Name = string.Empty;
    }

    public Permission(Guid tenantId, string name)
    {
        TenantId = tenantId;
        Name = name.Trim();
    }

    public string Name { get; private set; }
}
