using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.PasswordReset;

public sealed record ResetPasswordCommand(Guid TenantId, Guid UserId, string Token, string NewPassword) : IRequest<Result>;
