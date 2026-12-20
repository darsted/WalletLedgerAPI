using System;
using System.Linq;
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
[Route("api/wallets")]
[Authorize]
public class WalletsController : ControllerBase
{
    private readonly IWalletService _walletService;
    public WalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    // Получаем ID пользователя из JWT
    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var id))
            throw new UnauthorizedException("Не удалось определить пользователя");
        return id;
    }

    // Создание кошелька
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateWalletDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var wallet = await _walletService.CreateAsync(
            userId,
            request.Currency,
            cancellationToken);
        var response = new WalletResponseDto
        {
            Id = wallet.Id,
            Balance = wallet.Balance,
            Currency = wallet.Currency,
            CreatedAt = wallet.CreatedAt
        };
        return CreatedAtAction(
            nameof(GetById),
            new { id = wallet.Id },
            response);
    }

    // Получение всех кошельков пользователя
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var wallets = await _walletService.GetByUserIdAsync(userId, cancellationToken);
        var response = wallets.Select(wallet => new WalletResponseDto
        {
            Id = wallet.Id,
            Balance = wallet.Balance,
            Currency = wallet.Currency,
            CreatedAt = wallet.CreatedAt
        });
        return Ok(response);
    }

    // Получение одного кошелька
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var wallet = await _walletService.GetByIdAsync(
            id,
            userId,
            cancellationToken);
        if (wallet is null)
            return NotFound(new { Message = "Кошелeк не найден" });
        var response = new WalletResponseDto
        {
            Id = wallet.Id,
            Balance = wallet.Balance,
            Currency = wallet.Currency,
            CreatedAt = wallet.CreatedAt
        };
        return Ok(response);
    }

    // Изменение валюты кошелька
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateWalletDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _walletService.UpdateCurrencyAsync(
            id,
            userId,
            request.Currency,
            cancellationToken);
        return NoContent();
    }

    // Удаление кошелька
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _walletService.DeleteAsync(
            id,
            userId,
            cancellationToken);
        return NoContent();
    }
}