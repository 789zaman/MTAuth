using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.Login;

public sealed record LoginCommand(Guid TenantId, string Email, string Password) : IRequest<Result<AuthResponse>>;
