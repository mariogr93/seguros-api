using Microsoft.AspNetCore.Mvc;
using SegurosApi.DTOs;
using SegurosApi.Services;

namespace SegurosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user. RoleName must be one of: Admin, Client, Agent.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName) ||
            !request.RoleName.Trim().Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
            !request.RoleName.Trim().Equals("Client", StringComparison.OrdinalIgnoreCase) &&
            !request.RoleName.Trim().Equals("Agent", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "RoleName must be one of: Admin, Client, Agent." });
        }

        var result = await _authService.RegisterAsync(request, cancellationToken);
        if (result is null)
            return BadRequest(new { message = "Registration failed. Email may already be in use or role is invalid." });

        return Ok(result);
    }

    /// <summary>
    /// Authenticate and return a JWT token.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (result is null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(result);
    }
}
