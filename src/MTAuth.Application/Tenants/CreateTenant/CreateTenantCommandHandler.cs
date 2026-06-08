using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;
using MTAuth.Domain.Tenants;

namespace MTAuth.Application.Tenants.CreateTenant;

public sealed class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Result<Guid>>
{
    private readonly ITenantRepository _tenants;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTenantCommandHandler(ITenantRepository tenants, IUnitOfWork unitOfWork)
    {
        _tenants = tenants;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        if (await _tenants.ExistsBySlugAsync(request.Slug, cancellationToken))
        {
            return Result<Guid>.Failure(new Error("Tenant.SlugAlreadyExists", "Tenant slug is already in use."));
        }

        var tenantResult = Tenant.Create(request.Name, request.Slug);
        if (tenantResult.IsFailure || tenantResult.Value is null)
        {
            return Result<Guid>.Failure(tenantResult.Error);
        }

        await _tenants.AddAsync(tenantResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(tenantResult.Value.Id);
    }
}
