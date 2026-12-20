using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByWalletIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default);
    Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default);
}