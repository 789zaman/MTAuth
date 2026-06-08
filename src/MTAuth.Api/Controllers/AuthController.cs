using MediatR;
using Microsoft.AspNetCore.Mvc;
using MTAuth.Api.Contracts;
using MTAuth.Application.Auth.Login;
using MTAuth.Application.Auth.PasswordReset;
using MTAuth.Application.Auth.Refresh;
using MTAuth.Application.Auth.Register;
using MTAuth.Application.Auth.VerifyEmail;

namespace MTAuth.Api.Controllers;

[Route("api/v1/auth")]
public sealed class AuthController : ApiControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RegisterUserCommand(tenantId, request.Email, request.Password, request.DisplayName), cancellationToken);
        return FromResult(result, value => CreatedAtAction(nameof(Register), new { id = value.UserId }, value));
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new LoginCommand(tenantId, request.Email, request.Password), cancellationToken);
        return FromResult(result, Ok);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RefreshTokenCommand(tenantId, request.UserId, request.RefreshToken), cancellationToken);
        return FromResult(result, Ok);
    }

    [HttpPost("verify-email")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> VerifyEmail([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new VerifyEmailCommand(tenantId, request.UserId, request.Token), cancellationToken);
        return FromResult(result);
    }

    [HttpPost("password-reset/request")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestPasswordReset([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] RequestPasswordResetRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RequestPasswordResetCommand(tenantId, request.Email), cancellationToken);
        return FromResult(result);
    }

    [HttpPost("password-reset/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ResetPassword([FromHeader(Name = "X-Tenant-Id")] Guid tenantId, [FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ResetPasswordCommand(tenantId, request.UserId, request.Token, request.NewPassword), cancellationToken);
        return FromResult(result);
    }
}
