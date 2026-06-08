using Microsoft.Extensions.Logging;
using MTAuth.Application.Common.Abstractions;

namespace MTAuth.Infrastructure.Email;

public sealed class LoggingEmailService : IEmailService
{
    private readonly ILogger<LoggingEmailService> _logger;

    public LoggingEmailService(ILogger<LoggingEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Email verification requested for {Email} with token {Token}", email, token);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Password reset requested for {Email} with token {Token}", email, token);
        return Task.CompletedTask;
    }
}
