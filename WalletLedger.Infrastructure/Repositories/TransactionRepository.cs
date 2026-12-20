using Microsoft.EntityFrameworkCore;
using WalletLedger.Core.Entities;
using WalletLedger.Core.Interfaces;
using WalletLedger.Infrastructure.Data;

namespace WalletLedger.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly WalletLedgerDbContext _context;
    public TransactionRepository(WalletLedgerDbContext context)
    {
        _context = context;
    }

    // Получаю отдельную финансовую операцию
    public async Task<Transaction?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .FirstOrDefaultAsync(
                transaction => transaction.Id == id,
                cancellationToken);
    }
    // Получаю операции, в которых кошелек участвовал как отправитель или получатель
    public async Task<IReadOnlyList<Transaction>> GetByWalletIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(transaction =>
                transaction.FromWalletId == walletId ||
                transaction.ToWalletId == walletId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ToListAsync(cancellationToken);
    }
    // Сохраняю новую запись в истории операций
    public async Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddAsync(
            transaction,
            cancellationToken);
    }
}