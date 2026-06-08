using MTAuth.Domain.Common;

namespace MTAuth.Domain.Rbac;

public sealed class Role : AuditableTenantEntity
{
    private Role()
    {
        Name = string.Empty;
    }

    public Role(Guid tenantId, string name)
    {
        TenantId = tenantId;
        Name = name.Trim();
    }

    public string Name { get; private set; }
}
