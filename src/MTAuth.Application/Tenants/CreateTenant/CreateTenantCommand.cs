using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Tenants.CreateTenant;

public sealed record CreateTenantCommand(string Name, string Slug) : IRequest<Result<Guid>>;
