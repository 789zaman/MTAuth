using MTAuth.Domain.Common;

namespace MTAuth.Domain.Rbac;

public sealed class RolePermission : AuditableTenantEntity
{
    private RolePermission()
    {
    }

    public RolePermission(Guid tenantId, Guid roleId, Guid permissionId)
    {
        TenantId = tenantId;
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public Guid RoleId { get; private set; }

    public Guid PermissionId { get; private set; }
}
