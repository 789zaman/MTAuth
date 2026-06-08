namespace MTAuth.Application.Common.Abstractions;

public interface ICurrentTenant
{
    Guid? TenantId { get; }
}
