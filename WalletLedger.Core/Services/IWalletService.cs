using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;
public interface IWalletService
{
    Task<Wallet> CreateAsync(
        Guid userId,
        string currency,
        CancellationToken cancellationToken = default);

    Task<Wallet?> GetByIdAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Wallet>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task UpdateCurrencyAsync(
        Guid walletId,
        Guid userId,
        string currency,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default);
}