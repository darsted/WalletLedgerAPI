using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletLedger.Core.DTOs;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Получаем ID текущего пользователя из JWT
    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var id))
            throw new UnauthorizedException("Не удалось определить пользователя");
        return id;
    }

    // Получение своего профиля
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var user = await _userService.GetByIdAsync(
            userId, cancellationToken);
        if (user is null)
            return NotFound(new { Message = "Пользователь не найден" });
        var response = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
        return Ok(response);
    }

    // Изменение своего профиля
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe(
        [FromBody] UpdateUserDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _userService.UpdateAsync(
            userId,
            request.Username,
            request.Email,
            cancellationToken);
        return NoContent();
    }

    // Удаление своего аккаунта
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _userService.DeleteAsync(
            userId, cancellationToken);
        return NoContent();
    }
}