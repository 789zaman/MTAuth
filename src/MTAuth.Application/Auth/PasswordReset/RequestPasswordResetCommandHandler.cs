using MediatR;
using MTAuth.Application.Common.Abstractions;
using MTAuth.Domain.Common;

namespace MTAuth.Application.Auth.PasswordReset;

public sealed class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public RequestPasswordResetCommandHandler(IUserRepository users, ITokenService tokenService, IDateTimeProvider clock, IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _users = users;
        _tokenService = tokenService;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<Result> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByEmailAsync(request.TenantId, request.Email, cancellationToken);
        if (user is null)
        {
            return Result.Success();
        }

        var token = _tokenService.CreateRefreshToken();
        user.CreatePasswordReset(_tokenService.HashToken(token), _clock.UtcNow.AddHours(1), _clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _emailService.SendPasswordResetAsync(user.Email, token, cancellationToken);
        return Result.Success();
    }
}
