using Microsoft.EntityFrameworkCore;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Audit;
using MTAuth.Domain.Common;
using MTAuth.Domain.Rbac;
using MTAuth.Domain.Tenants;
using MTAuth.Domain.Users;

namespace MTAuth.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant? _currentTenant;
    private readonly IDateTimeProvider? _clock;
    private readonly IDomainEventDispatcher? _domainEventDispatcher;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentTenant? currentTenant = null, IDateTimeProvider? clock = null, IDomainEventDispatcher? domainEventDispatcher = null)
        : base(options)
    {
        _currentTenant = currentTenant;
        _clock = clock;
        _domainEventDispatcher = domainEventDispatcher;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<User> Users => Set<User>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();

    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    private Guid? CurrentTenantId => _currentTenant?.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("auth");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.Entity<User>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<RefreshToken>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<EmailVerificationToken>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<PasswordResetToken>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<Role>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<Permission>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<UserRole>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<RolePermission>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
        modelBuilder.Entity<AuditLog>().HasQueryFilter(x => (!CurrentTenantId.HasValue || x.TenantId == CurrentTenantId) && !x.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = _clock?.UtcNow ?? DateTimeOffset.UtcNow;
        foreach (var entry in ChangeTracker.Entries<AuditableTenantEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        var domainEntities = ChangeTracker.Entries<Entity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);
        if (_domainEventDispatcher is not null)
        {
            await _domainEventDispatcher.DispatchAsync(domainEntities, cancellationToken);
        }

        return result;
    }
}
