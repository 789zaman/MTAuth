namespace MTAuth.Domain.Common;

/// <summary>
/// Indicates that an entity is isolated by tenant in the shared schema.
/// </summary>
public interface ITenantScoped
{
    /// <summary>
    /// Gets the tenant identifier.
    /// </summary>
    Guid TenantId { get; }
}
