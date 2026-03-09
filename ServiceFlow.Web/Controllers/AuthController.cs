using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Services;
using ServiceFlow.Application.DTOs; // Ensure this matches your DTO folder

namespace ServiceFlow.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);
        if (result == null) return BadRequest("Registration failed. User may already exist.");

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null) return Unauthorized("Invalid email or password.");

        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto request)
    {
        var result = await _authService.RefreshTokenAsync(request);
        if (result == null) return Unauthorized("Invalid token or session expired.");

        return Ok(result);
    }
}