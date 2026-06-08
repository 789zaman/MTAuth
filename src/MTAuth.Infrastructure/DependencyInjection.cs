using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Infrastructure.Audit;
using MTAuth.Infrastructure.Email;
using MTAuth.Infrastructure.Persistence;
using MTAuth.Infrastructure.Persistence.Repositories;
using MTAuth.Infrastructure.Security;
using MTAuth.Infrastructure.Tenancy;
using MTAuth.Infrastructure.Time;

namespace MTAuth.Infrastructure;

/// <summary>
/// Registers infrastructure adapters.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentTenant, HeaderTenantResolver>();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IEmailService, LoggingEmailService>();
        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        return services;
    }
}
