using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;

public interface ITransactionService
{
    Task DepositAsync(
        Guid walletId,
        Guid userId,
        decimal amount,
        CancellationToken cancellationToken = default);
    Task TransferAsync(
        Guid fromWalletId,
        Guid toWalletId,
        Guid userId,
        decimal amount,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetHistoryAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default);
    Task<Transaction?> GetByIdAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default);
}