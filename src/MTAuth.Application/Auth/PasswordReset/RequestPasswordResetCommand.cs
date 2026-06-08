using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.PasswordReset;

public sealed record RequestPasswordResetCommand(Guid TenantId, string Email) : IRequest<Result>;
