namespace BarsGR.Api.Auth;

public record TokenResponse(string AccessToken, DateTime ExpiresAt, string Name, string Role);
