using Microsoft.EntityFrameworkCore;
using WalletLedger.Core.Entities;
using WalletLedger.Core.Interfaces;
using WalletLedger.Infrastructure.Data;
using System.Linq;

namespace WalletLedger.Infrastructure.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly WalletLedgerDbContext _context;
    public WalletRepository(WalletLedgerDbContext context)
    {
        _context = context;
    }

    // Получаю кошелек по идентификатору
    public async Task<Wallet?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .FirstOrDefaultAsync(
                wallet => wallet.Id == id,
                cancellationToken);
    }
    // Получаю все кошельки указанного пользователя
    public async Task<IReadOnlyList<Wallet>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .Where(wallet => wallet.UserId == userId)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(
        Wallet wallet,
        CancellationToken cancellationToken = default)
    {
        await _context.Wallets.AddAsync(wallet, cancellationToken);
    }
    public void Update(Wallet wallet)
    {
        _context.Wallets.Update(wallet);
    }
    public void Delete(Wallet wallet)
    {
        _context.Wallets.Remove(wallet);
    }

    public async Task<int> DebitIfSufficientAsync(
    Guid walletId,
    decimal amount,
    CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .Where(wallet => wallet.Id == walletId && wallet.Balance >= amount)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    wallet => wallet.Balance,
                    wallet => wallet.Balance - amount),
                cancellationToken);
    }
    public async Task<int> CreditAsync(
        Guid walletId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .Where(wallet => wallet.Id == walletId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    wallet => wallet.Balance,
                    wallet => wallet.Balance + amount), cancellationToken);
    }
}