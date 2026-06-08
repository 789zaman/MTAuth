using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.Refresh;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenCommandHandler(IUserRepository users, ITokenService tokenService, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    {
        _users = users;
        _tokenService = tokenService;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.TenantId, request.UserId, cancellationToken);
        var currentHash = _tokenService.HashToken(request.RefreshToken);
        var current = user?.RefreshTokens.SingleOrDefault(x => x.TokenHash == currentHash);
        if (user is null || current is null)
        {
            return Result<AuthResponse>.Failure(new Error("Auth.RefreshTokenInvalid", "Refresh token is invalid or expired."));
        }

        var nextRefreshToken = _tokenService.CreateRefreshToken();
        var nextRefreshTokenExpiresAt = _clock.UtcNow.AddDays(30);
        var rotation = user.RotateRefreshToken(current, _tokenService.HashToken(nextRefreshToken), nextRefreshTokenExpiresAt, _clock.UtcNow);
        if (rotation.IsFailure)
        {
            return Result<AuthResponse>.Failure(rotation.Error);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var accessToken = _tokenService.CreateAccessToken(user.TenantId, user.Id, user.Email, []);
        return Result<AuthResponse>.Success(new AuthResponse(user.Id, accessToken, nextRefreshToken, nextRefreshTokenExpiresAt));
    }
}
