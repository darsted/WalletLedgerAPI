using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WalletLedger.Core.Entities;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.Core.Services;

public class TransactionService : ITransactionService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    public TransactionService(
        IWalletRepository walletRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    // Пополнение кошелька
    public async Task DepositAsync(
        Guid walletId,
        Guid userId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
            throw new ValidationException("Сумма пополнения должна быть больше нуля");
        var wallet = await _walletRepository.GetByIdAsync(
            walletId, cancellationToken);
        if (wallet is null)
            throw new NotFoundException("Кошелeк не найден");
        if (wallet.UserId != userId)
            throw new UnauthorizedException("Нет доступа к этому кошельку");
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var updated = await _walletRepository.CreditAsync(
                walletId, amount, ct);
            if (updated == 0)
                throw new NotFoundException("Кошелeк не найден");
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromWalletId = null,
                ToWalletId = walletId,
                Amount = amount,
                Type = "Deposit",
                CreatedAt = DateTime.UtcNow
            };
            await _transactionRepository.AddAsync(transaction, ct);
        }, cancellationToken);
    }

    // Перевод денег между двумя кошельками
    public async Task TransferAsync(
        Guid fromWalletId,
        Guid toWalletId,
        Guid userId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
            throw new ValidationException("Сумма перевода должна быть больше нуля");
        if (fromWalletId == toWalletId)
            throw new ValidationException("Нельзя переводить деньги самому себе");

        var fromWallet = await _walletRepository.GetByIdAsync(
            fromWalletId, cancellationToken);
        if (fromWallet is null)
            throw new NotFoundException("Кошелёк отправителя не найден");

        var toWallet = await _walletRepository.GetByIdAsync(
            toWalletId, cancellationToken);
        if (toWallet is null)
            throw new NotFoundException("Кошелёк получателя не найден");
        if (fromWallet.UserId != userId)
            throw new UnauthorizedException("Вы не являетесь владельцем кошелька отправителя");
        if (fromWallet.Currency != toWallet.Currency)
            throw new ValidationException("Валюты кошельков должны совпадать");
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            // Списание выполняется только при достаточном балансе
            var debited = await _walletRepository.DebitIfSufficientAsync(
                fromWalletId, amount, ct);
            if (debited == 0)
                throw new ValidationException("Недостаточно средств");
            var credited = await _walletRepository.CreditAsync(
                toWalletId, amount, ct);
            if (credited == 0)
                throw new NotFoundException("Кошелeк получателя не найден");
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromWalletId = fromWalletId,
                ToWalletId = toWalletId,
                Amount = amount,
                Type = "Transfer",
                CreatedAt = DateTime.UtcNow
            };
            await _transactionRepository.AddAsync(transaction, ct);
        }, cancellationToken);
    }

    // Получение истории операций конкретного кошелька
    public async Task<IReadOnlyList<Transaction>> GetHistoryAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(
            walletId, cancellationToken);
        if (wallet is null)
            throw new NotFoundException("Кошелёк не найден");
        if (wallet.UserId != userId)
            throw new UnauthorizedException("Нет доступа к этому кошельку");
        return await _transactionRepository.GetByWalletIdAsync(
            walletId, cancellationToken);
    }

    // Получение одной операции с проверкой доступа
    public async Task<Transaction?> GetByIdAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionRepository.GetByIdAsync(
            transactionId, cancellationToken);
        if (transaction is null)
            return null;

        var toWallet = await _walletRepository.GetByIdAsync(
            transaction.ToWalletId, cancellationToken);
        if (toWallet?.UserId == userId)
            return transaction;
        if (transaction.FromWalletId.HasValue)
        {
            var fromWallet = await _walletRepository.GetByIdAsync(
                transaction.FromWalletId.Value, cancellationToken);
            if (fromWallet?.UserId == userId)
                return transaction;
        }
        throw new UnauthorizedException("Нет доступа к этой операции");
    }
}