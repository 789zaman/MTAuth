namespace MTAuth.Domain.Common;

/// <summary>
/// Base for tenant-aware rows that must carry audit timestamps.
/// </summary>
public abstract class AuditableTenantEntity : Entity, ITenantScoped
{
    /// <inheritdoc />
    public Guid TenantId { get; protected set; }

    /// <summary>
    /// Gets the creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Gets the last update timestamp.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>
    /// Gets a value indicating whether the row is soft deleted.
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Marks the row as deleted without physically removing it.
    /// </summary>
    public void SoftDelete() => IsDeleted = true;
}
