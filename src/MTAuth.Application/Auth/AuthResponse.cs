namespace MTAuth.Application.Auth;

/// <summary>
/// Authentication response returned after login, registration, or refresh.
/// </summary>
public sealed record AuthResponse(Guid UserId, string AccessToken, string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);
