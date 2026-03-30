using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ByTheNumbers.Api.DTOs;
using ByTheNumbers.Domain.Interfaces.Services;

namespace ByTheNumbers.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new ErrorDto { Message = string.Join(" ", errors) });
        }

        try
        {
            _logger.LogInformation("POST /api/auth/register for {Email}", request.Email);

            var result = await _authService.RegisterAsync(
                request.Email, request.Password, request.FirstName, request.LastName);

            if (!result.Succeeded)
            {
                return BadRequest(new ErrorDto { Message = string.Join(" ", result.Errors) });
            }

            return Ok(new AuthResponse
            {
                AccessToken = result.AccessToken!,
                RefreshToken = result.RefreshToken!,
                ExpiresAt = result.ExpiresAt!.Value,
                User = new UserInfo
                {
                    Id = result.UserId!,
                    Email = result.Email!,
                    FirstName = result.FirstName!,
                    LastName = result.LastName!
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration failed for {Email}", request.Email);
            return StatusCode(500, new ErrorDto
            {
                Message = "Unable to create account. The database may be unavailable. Please try again later."
            });
        }
    }

    /// <summary>
    /// Login with email and password.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new ErrorDto { Message = string.Join(" ", errors) });
        }

        try
        {
            _logger.LogInformation("POST /api/auth/login for {Email}", request.Email);

            var result = await _authService.LoginAsync(request.Email, request.Password);

            if (!result.Succeeded)
            {
                return Unauthorized(new ErrorDto { Message = string.Join(" ", result.Errors) });
            }

            return Ok(new AuthResponse
            {
                AccessToken = result.AccessToken!,
                RefreshToken = result.RefreshToken!,
                ExpiresAt = result.ExpiresAt!.Value,
                User = new UserInfo
                {
                    Id = result.UserId!,
                    Email = result.Email!,
                    FirstName = result.FirstName!,
                    LastName = result.LastName!
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for {Email}", request.Email);
            return StatusCode(500, new ErrorDto
            {
                Message = "Unable to sign in. The database may be unavailable. Please try again later."
            });
        }
    }

    /// <summary>
    /// Refresh an expired access token.
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            _logger.LogInformation("POST /api/auth/refresh");

            var result = await _authService.RefreshTokenAsync(request.AccessToken, request.RefreshToken);

            if (!result.Succeeded)
            {
                return Unauthorized(new ErrorDto { Message = string.Join(" ", result.Errors) });
            }

            return Ok(new AuthResponse
            {
                AccessToken = result.AccessToken!,
                RefreshToken = result.RefreshToken!,
                ExpiresAt = result.ExpiresAt!.Value,
                User = new UserInfo
                {
                    Id = result.UserId!,
                    Email = result.Email!,
                    FirstName = result.FirstName!,
                    LastName = result.LastName!
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh failed");
            return StatusCode(500, new ErrorDto { Message = "Unable to refresh token. Please sign in again." });
        }
    }

    /// <summary>
    /// Logout and invalidate refresh token.
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            return Unauthorized();
        }

        _logger.LogInformation("POST /api/auth/logout for {UserId}", userId);

        await _authService.LogoutAsync(userId);
        return Ok(new { message = "Logged out successfully." });
    }

    /// <summary>
    /// Get the current authenticated user's profile.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var firstName = User.FindFirst(ClaimTypes.GivenName)?.Value;
        var lastName = User.FindFirst(ClaimTypes.Surname)?.Value;

        return Ok(new UserInfo
        {
            Id = userId ?? "",
            Email = email ?? "",
            FirstName = firstName ?? "",
            LastName = lastName ?? ""
        });
    }
}
