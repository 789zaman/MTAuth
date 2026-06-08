using MTAuth.Domain.Common;

namespace MTAuth.Domain.Rbac;

public sealed class UserRole : AuditableTenantEntity
{
    private UserRole()
    {
    }

    public UserRole(Guid tenantId, Guid userId, Guid roleId)
    {
        TenantId = tenantId;
        UserId = userId;
        RoleId = roleId;
    }

    public Guid UserId { get; private set; }

    public Guid RoleId { get; private set; }
}
