using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.Register;

public sealed record RegisterUserCommand(Guid TenantId, string Email, string Password, string DisplayName) : IRequest<Result<AuthResponse>>;
