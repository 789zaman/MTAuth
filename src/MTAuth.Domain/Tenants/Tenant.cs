using MTAuth.Domain.Common;
using MTAuth.Domain.Tenants.Events;

namespace MTAuth.Domain.Tenants;

/// <summary>
/// Tenant aggregate root for shared-database shared-schema isolation.
/// </summary>
public sealed class Tenant : Entity
{
    private Tenant()
    {
        Name = string.Empty;
        Slug = string.Empty;
    }

    private Tenant(string name, string slug)
    {
        Name = name;
        Slug = slug;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
        RaiseDomainEvent(new TenantCreatedDomainEvent(Id, Slug, CreatedAt));
    }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the URL-safe tenant slug.
    /// </summary>
    public string Slug { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the tenant accepts traffic.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public static Result<Tenant> Create(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Tenant>.Failure(new Error("Tenant.NameRequired", "Tenant name is required."));
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            return Result<Tenant>.Failure(new Error("Tenant.SlugRequired", "Tenant slug is required."));
        }

        return Result<Tenant>.Success(new Tenant(name.Trim(), slug.Trim().ToLowerInvariant()));
    }
}
