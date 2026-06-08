using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;
using MTAuth.Domain.Users;

namespace MTAuth.Application.Auth.Register;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _users;
    private readonly ITenantRepository _tenants;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public RegisterUserCommandHandler(IUserRepository users, ITenantRepository tenants, IPasswordHasher passwordHasher, ITokenService tokenService, IDateTimeProvider clock, IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _users = users;
        _tenants = tenants;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _tenants.GetByIdAsync(request.TenantId, cancellationToken);
        if (tenant is null)
        {
            return Result<AuthResponse>.Failure(new Error("Tenant.NotFound", "Tenant was not found."));
        }

        if (await _users.ExistsByEmailAsync(request.TenantId, request.Email, cancellationToken))
        {
            return Result<AuthResponse>.Failure(new Error("User.EmailAlreadyRegistered", "Email is already registered."));
        }

        var userResult = User.Register(request.TenantId, request.Email, _passwordHasher.Hash(request.Password), request.DisplayName);
        if (userResult.IsFailure || userResult.Value is null)
        {
            return Result<AuthResponse>.Failure(userResult.Error);
        }

        var user = userResult.Value;
        var refreshToken = _tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = _clock.UtcNow.AddDays(30);
        user.IssueRefreshToken(_tokenService.HashToken(refreshToken), refreshTokenExpiresAt, _clock.UtcNow);

        var verificationToken = _tokenService.CreateRefreshToken();
        user.CreateEmailVerification(_tokenService.HashToken(verificationToken), _clock.UtcNow.AddHours(24), _clock.UtcNow);

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _emailService.SendEmailVerificationAsync(user.Email, verificationToken, cancellationToken);

        var accessToken = _tokenService.CreateAccessToken(user.TenantId, user.Id, user.Email, []);
        return Result<AuthResponse>.Success(new AuthResponse(user.Id, accessToken, refreshToken, refreshTokenExpiresAt));
    }
}
