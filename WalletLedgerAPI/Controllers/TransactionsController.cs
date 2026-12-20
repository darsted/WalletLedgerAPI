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
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // Получаем ID пользователя из проверенного JWT-токена
    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var id))
            throw new UnauthorizedException("Не удалось определить пользователя");

        return id;
    }

    // Пополнение кошелька
    [HttpPost("deposits")]
    public async Task<IActionResult> Deposit(
        [FromBody] DepositRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _transactionService.DepositAsync(
            request.WalletId,
            userId,
            request.Amount,
            cancellationToken);
        return Ok(new
        {
            Message = "Кошелeк успешно пополнен"
        });
    }

    // Перевод между кошельками
    [HttpPost("transfers")]
    public async Task<IActionResult> Transfer(
        [FromBody] TransferRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _transactionService.TransferAsync(
            request.FromWalletId,
            request.ToWalletId,
            userId,
            request.Amount,
            cancellationToken);
        return Ok(new
        {
            Message = "Перевод успешно выполнен"
        });
    }

    // История операций кошелька
    [HttpGet("wallets/{walletId:guid}")]
    public async Task<IActionResult> GetHistory(
        Guid walletId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var transactions = await _transactionService.GetHistoryAsync(
            walletId,
            userId,
            cancellationToken);
        var result = transactions.Select(transaction =>
            new TransactionResponseDto
            {
                Id = transaction.Id,
                FromWalletId = transaction.FromWalletId,
                ToWalletId = transaction.ToWalletId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                CreatedAt = transaction.CreatedAt
            });
        return Ok(result);
    }

    // Получение одной операции
    [HttpGet("{transactionId:guid}")]
    public async Task<IActionResult> GetById(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var transaction = await _transactionService.GetByIdAsync(
            transactionId,
            userId,
            cancellationToken);
        if (transaction is null)
            return NotFound(new
            {
                Message = "Операция не найдена"
            });
        var result = new TransactionResponseDto
        {
            Id = transaction.Id,
            FromWalletId = transaction.FromWalletId,
            ToWalletId = transaction.ToWalletId,
            Amount = transaction.Amount,
            Type = transaction.Type,
            CreatedAt = transaction.CreatedAt
        };
        return Ok(result);
    }
}