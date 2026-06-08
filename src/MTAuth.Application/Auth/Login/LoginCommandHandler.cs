using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokenService, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByEmailAsync(request.TenantId, request.Email, cancellationToken);
        if (user is null)
        {
            return Result<AuthResponse>.Failure(new Error("Auth.InvalidCredentials", "Invalid credentials."));
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin(_clock.UtcNow, 5, TimeSpan.FromMinutes(15));
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<AuthResponse>.Failure(new Error("Auth.InvalidCredentials", "Invalid credentials."));
        }

        var loginResult = user.RecordSuccessfulLogin(_clock.UtcNow);
        if (loginResult.IsFailure)
        {
            return Result<AuthResponse>.Failure(loginResult.Error);
        }

        var refreshToken = _tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = _clock.UtcNow.AddDays(30);
        user.IssueRefreshToken(_tokenService.HashToken(refreshToken), refreshTokenExpiresAt, _clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenService.CreateAccessToken(user.TenantId, user.Id, user.Email, []);
        return Result<AuthResponse>.Success(new AuthResponse(user.Id, accessToken, refreshToken, refreshTokenExpiresAt));
    }
}
