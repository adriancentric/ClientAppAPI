using ClientAppAPI.Interfaces;
using ClientAppAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAppAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public ActionResult<AuthResponse> Register([FromBody] RegisterRequest request)
    {
        var result = _authService.Register(request);
        if (result == null)
        {
            return Conflict("Username already exists.");
        }

        return Ok(result);
    }

    [HttpPost("login")]
    public ActionResult<AuthResponse> Login([FromBody] LoginRequest request)
    {
        var result = _authService.Login(request);
        if (result == null)
        {
            return Unauthorized("Invalid username or password.");
        }

        return Ok(result);
    }

    [HttpPost("refresh")]
    public ActionResult<AuthResponse> Refresh()
    {
        var result = _authService.Refresh();
        if (result == null)
        {
            return Unauthorized("Invalid or expired refresh token.");
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var username = User.Identity?.Name;
        if (username == null)
        {
            return Unauthorized();
        }

        _authService.Logout(username);
        return NoContent();
    }
}
