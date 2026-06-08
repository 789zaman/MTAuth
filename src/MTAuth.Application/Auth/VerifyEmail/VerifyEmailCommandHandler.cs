using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.VerifyEmail;

public sealed class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    public VerifyEmailCommandHandler(IUserRepository users, ITokenService tokenService, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    {
        _users = users;
        _tokenService = tokenService;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.TenantId, request.UserId, cancellationToken);
        var tokenHash = _tokenService.HashToken(request.Token);
        var token = user?.EmailVerificationTokens.SingleOrDefault(x => x.TokenHash == tokenHash);
        if (user is null || token is null)
        {
            return Result.Failure(new Error("Auth.EmailVerificationInvalid", "Email verification token is invalid or expired."));
        }

        var result = user.VerifyEmail(token, _clock.UtcNow);
        if (result.IsFailure)
        {
            return result;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
