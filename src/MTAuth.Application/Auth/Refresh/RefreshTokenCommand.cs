using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.Refresh;

public sealed record RefreshTokenCommand(Guid TenantId, Guid UserId, string RefreshToken) : IRequest<Result<AuthResponse>>;
