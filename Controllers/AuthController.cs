using Crowdfunding_Platform2.Models;
using Crowdfunding_Platform2.Repositories;
using Crowdfunding_Platform2.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Crowdfunding_Platform2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthController(
        IUserRepository userRepository,
        ITokenService tokenService,
        IOptions<JwtSettings> jwtSettings)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existing = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existing is not null)
        {
            return BadRequest(new { message = "Користувач із таким email уже існує." });
        }

        var user = new User
        {
            Email = normalizedEmail,
            Role = "User"
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.CreateAsync(user);
        return StatusCode(StatusCodes.Status201Created, new { message = "Користувача зареєстровано.", user.Id, user.Email, user.Role });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (user is null)
        {
            return Unauthorized(new { message = "Невірний email або пароль." });
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Невірний email або пароль." });
        }

        var authResponse = await IssueTokensAsync(user);
        return Ok(authResponse);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshTokenRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Unauthorized(new { message = "Refresh token є обов'язковим." });
        }

        var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);
        if (user is null ||
            user.RefreshToken != request.RefreshToken ||
            user.RefreshTokenExpiresAt is null ||
            user.RefreshTokenExpiresAt <= DateTime.UtcNow)
        {
            return Unauthorized(new { message = "Недійсний або прострочений refresh token." });
        }
        var authResponse = await IssueTokensAsync(user);
        return Ok(authResponse);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user)
    {
        var (accessToken, accessExpiresAt) = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = refreshExpiresAt;
        await _userRepository.UpdateAsync(user);

        return new AuthResponseDto(accessToken, refreshToken, accessExpiresAt);
    }
}