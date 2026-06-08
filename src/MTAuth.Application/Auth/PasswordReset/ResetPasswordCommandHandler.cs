using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.PasswordReset;

public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    public ResetPasswordCommandHandler(IUserRepository users, ITokenService tokenService, IPasswordHasher passwordHasher, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    {
        _users = users;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.TenantId, request.UserId, cancellationToken);
        var tokenHash = _tokenService.HashToken(request.Token);
        var token = user?.PasswordResetTokens.SingleOrDefault(x => x.TokenHash == tokenHash);
        if (user is null || token is null)
        {
            return Result.Failure(new Error("Auth.PasswordResetInvalid", "Password reset token is invalid or expired."));
        }

        var result = user.ResetPassword(token, _passwordHasher.Hash(request.NewPassword), _clock.UtcNow);
        if (result.IsFailure)
        {
            return result;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
