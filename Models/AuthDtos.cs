namespace Crowdfunding_Platform2.Models;

public record RegisterRequestDto(string Email, string Password);
public record LoginRequestDto(string Email, string Password);
public record RefreshTokenRequestDto(string RefreshToken);
public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt);