using Microsoft.AspNetCore.Mvc;
using WalletLedger.Core.DTOs;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // Регистрирую нового пользователя через API
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = await _authService.RegisterAsync(
            request.Username,
            request.Email,
            request.Password,
            cancellationToken);
        return Created(
            "/api/users/me",
            new { Id = userId });
    }

    // Выполняю вход и возвращаю JWT
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var token = await _authService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);
        return Ok(new AuthResponseDto
        {
            Token = token
        });
    }
}
