using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Wallet>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    Task AddAsync(
        Wallet wallet,
        CancellationToken cancellationToken = default);
    void Update(Wallet wallet);
    void Delete(Wallet wallet);

    // Списывает деньги, только если баланса достаточно
    Task<int> DebitIfSufficientAsync(
        Guid walletId,
        decimal amount,
        CancellationToken cancellationToken = default);

    // Зачисляет деньги на кошелек
    Task<int> CreditAsync(
        Guid walletId,
        decimal amount,
        CancellationToken cancellationToken = default);
}