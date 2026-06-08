namespace MTAuth.Api.Contracts;

public sealed record RegisterUserRequest(string Email, string Password, string DisplayName);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(Guid UserId, string RefreshToken);

public sealed record VerifyEmailRequest(Guid UserId, string Token);

public sealed record RequestPasswordResetRequest(string Email);

public sealed record ResetPasswordRequest(Guid UserId, string Token, string NewPassword);
