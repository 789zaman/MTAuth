using MediatR;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.VerifyEmail;

public sealed record VerifyEmailCommand(Guid TenantId, Guid UserId, string Token) : IRequest<Result>;
