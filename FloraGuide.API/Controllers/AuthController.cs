using Microsoft.AspNetCore.Mvc;
using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Services.Interfaces;

namespace FloraGuide.API.Controllers;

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
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);

        if (string.IsNullOrEmpty(result.Token) && 
            result.Message != "Registration successful. Please verify your email.")
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (string.IsNullOrEmpty(result.Token))
        {
            return Unauthorized(new { message = result.Message });
        }

        return Ok(result);
    }
}