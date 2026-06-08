using Microsoft.AspNetCore.Http;
using MTAuth.Application.Common.Abstractions;

namespace MTAuth.Infrastructure.Tenancy;

public sealed class HeaderTenantResolver : ICurrentTenant
{
    public const string HeaderName = "X-Tenant-Id";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HeaderTenantResolver(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? TenantId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault();
            return Guid.TryParse(value, out var tenantId) ? tenantId : null;
        }
    }
}
