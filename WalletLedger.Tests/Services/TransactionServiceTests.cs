using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WalletLedger.Core.Entities;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;
using WalletLedger.Core.Services;
using Xunit;

namespace WalletLedger.Tests.Services;

public class TransactionServiceTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _senderId = Guid.NewGuid();
    private readonly Guid _receiverId = Guid.NewGuid();
    private TransactionService CreateService(
        decimal senderBalance = 10000,
        string senderCurrency = "KZT",
        string receiverCurrency = "KZT")
    {
        var wallets = new FakeWalletRepository();
        wallets.Wallets.Add(_senderId, new Wallet
        {
            Id = _senderId,
            UserId = _userId,
            Balance = senderBalance,
            Currency = senderCurrency
        });
        wallets.Wallets.Add(_receiverId, new Wallet
        {
            Id = _receiverId,
            UserId = Guid.NewGuid(),
            Balance = 0,
            Currency = receiverCurrency
        });
        return new TransactionService(
            wallets,
            new FakeTransactionRepository(),
            new FakeUnitOfWork());
    }

    [Fact]
    public async Task TransferAsync_WithValidData_TransfersMoney()
    {
        var wallets = new FakeWalletRepository();
        wallets.Wallets.Add(_senderId, new Wallet
        {
            Id = _senderId,
            UserId = _userId,
            Balance = 10000,
            Currency = "KZT"
        });
        wallets.Wallets.Add(_receiverId, new Wallet
        {
            Id = _receiverId,
            UserId = Guid.NewGuid(),
            Balance = 0,
            Currency = "KZT"
        });
        var transactions = new FakeTransactionRepository();
        var service = new TransactionService(wallets, transactions, new FakeUnitOfWork());
        await service.TransferAsync(
            _senderId, _receiverId, _userId, 3000);
        Assert.Equal(7000, wallets.Wallets[_senderId].Balance);
        Assert.Equal(3000, wallets.Wallets[_receiverId].Balance);
        Assert.Single(transactions.Transactions);
    }
    [Fact]
    public async Task TransferAsync_WithInsufficientBalance_ThrowsValidationException()
    {
        var service = CreateService(senderBalance: 1000);
        await Assert.ThrowsAsync<ValidationException>(() =>
            service.TransferAsync(_senderId, _receiverId, _userId, 2000));
    }
    [Fact]
    public async Task TransferAsync_WithNegativeAmount_ThrowsValidationException()
    {
        var service = CreateService();
        await Assert.ThrowsAsync<ValidationException>(() =>
            service.TransferAsync(_senderId, _receiverId, _userId, -100));
    }
    [Fact]
    public async Task TransferAsync_ToSameWallet_ThrowsValidationException()
    {
        var service = CreateService();
        await Assert.ThrowsAsync<ValidationException>(() =>
            service.TransferAsync(_senderId, _senderId, _userId, 100));
    }

    [Fact]
    public async Task TransferAsync_WithMissingWallet_ThrowsNotFoundException()
    {
        var service = CreateService();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.TransferAsync(
                Guid.NewGuid(), _receiverId, _userId, 100));
    }

    [Fact]
    public async Task TransferAsync_WithDifferentCurrencies_ThrowsValidationException()
    {
        var service = CreateService(
            senderCurrency: "KZT",
            receiverCurrency: "USD");
        await Assert.ThrowsAsync<ValidationException>(() =>
            service.TransferAsync(_senderId, _receiverId, _userId, 100));
    }

    [Fact]
    public async Task TransferAsync_WithoutOwnership_ThrowsUnauthorizedException()
    {
        var service = CreateService();
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.TransferAsync(
                _senderId, _receiverId, Guid.NewGuid(), 100));
    }

    [Fact]
    public async Task DepositAsync_WithValidData_AddsMoney()
    {
        var wallets = new FakeWalletRepository();
        wallets.Wallets.Add(_senderId, new Wallet
        {
            Id = _senderId,
            UserId = _userId,
            Balance = 0,
            Currency = "KZT"
        });
        var transactions = new FakeTransactionRepository();
        var unitOfWork = new FakeUnitOfWork(wallets, transactions);
        var service = new TransactionService(wallets, transactions, unitOfWork);
        await service.DepositAsync(_senderId, _userId, 5000);
        Assert.Equal(5000, wallets.Wallets[_senderId].Balance);
        Assert.Single(transactions.Transactions);
        Assert.Equal("Deposit", transactions.Transactions[0].Type);
    }

    [Fact]
    public async Task DepositAsync_WithNegativeAmount_ThrowsValidationException()
    {
        var service = CreateService();
        await Assert.ThrowsAsync<ValidationException>(() =>
            service.DepositAsync(_senderId, _userId, -500));
    }

    [Fact]
    public async Task DepositAsync_WhenSavingFails_RollsBackChanges()
    {
        var wallets = new FakeWalletRepository();

        wallets.Wallets.Add(_senderId, new Wallet
        {
            Id = _senderId,
            UserId = _userId,
            Balance = 1000,
            Currency = "KZT"
        });
        var transactions = new FakeTransactionRepository();
        var unitOfWork = new FakeUnitOfWork(wallets, transactions)
        {
            FailOnSave = true
        };
        var service = new TransactionService(wallets, transactions, unitOfWork);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.DepositAsync(_senderId, _userId, 500));
        Assert.Equal(1000, wallets.Wallets[_senderId].Balance);
        Assert.Empty(transactions.Transactions);
    }

}

// Тестовый репозиторий кошельков вместо настоящей базы данных
internal class FakeWalletRepository : IWalletRepository
{
    public Dictionary<Guid, Wallet> Wallets { get; } = new();
    public Task<Wallet?> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        Wallets.TryGetValue(id, out var wallet);
        return Task.FromResult(wallet);
    }
    public Task<IReadOnlyList<Wallet>> GetByUserIdAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Wallet> result = Wallets.Values
            .Where(w => w.UserId == userId).ToList();
        return Task.FromResult(result);
    }
    public Task AddAsync(
        Wallet wallet, CancellationToken cancellationToken = default)
    {
        Wallets.Add(wallet.Id, wallet);
        return Task.CompletedTask;
    }
    public void Update(Wallet wallet)
    {
        Wallets[wallet.Id] = wallet;
    }
    public void Delete(Wallet wallet)
    {
        Wallets.Remove(wallet.Id);
    }

    public Task<int> DebitIfSufficientAsync(
        Guid walletId, decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!Wallets.TryGetValue(walletId, out var wallet) ||
            wallet.Balance < amount)
        {
            return Task.FromResult(0);
        }
        wallet.Balance -= amount;
        return Task.FromResult(1);
    }

    public Task<int> CreditAsync(
        Guid walletId, decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!Wallets.TryGetValue(walletId, out var wallet))
            return Task.FromResult(0);
        wallet.Balance += amount;
        return Task.FromResult(1);
    }
}

// Тестовый репозиторий истории операций
internal class FakeTransactionRepository : ITransactionRepository
{
    public List<Transaction> Transactions { get; } = new();
    public Task<Transaction?> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            Transactions.FirstOrDefault(t => t.Id == id));
    }
    public Task<IReadOnlyList<Transaction>> GetByWalletIdAsync(
        Guid walletId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> result = Transactions
            .Where(t => t.FromWalletId == walletId ||
                        t.ToWalletId == walletId)
            .ToList();

        return Task.FromResult(result);
    }

    public Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default)
    {
        Transactions.Add(transaction);
        return Task.CompletedTask;
    }
}

// Выполняет тестовую операцию без настоящей БД

internal class FakeUnitOfWork : IUnitOfWork
{
    private readonly FakeWalletRepository? _wallets;
    private readonly FakeTransactionRepository? _transactions;
    public bool FailOnSave { get; set; }
    public FakeUnitOfWork(
        FakeWalletRepository? wallets = null,
        FakeTransactionRepository? transactions = null)
    {
        _wallets = wallets;
        _transactions = transactions;
    }
    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        if (FailOnSave)
            throw new InvalidOperationException("Ошибка сохранения");
        return Task.FromResult(1);
    }
    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        var balances = _wallets?.Wallets.ToDictionary(
            item => item.Key,
            item => item.Value.Balance);
        var savedTransactions = _transactions?.Transactions.ToList();
        try
        {
            await operation(cancellationToken);
            await SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // Восстанавливаем исходные данные при ошибке
            if (_wallets != null && balances != null)
            {
                foreach (var item in balances)
                    _wallets.Wallets[item.Key].Balance = item.Value;
            }
            if (_transactions != null && savedTransactions != null)
            {
                _transactions.Transactions.Clear();
                _transactions.Transactions.AddRange(savedTransactions);
            }
            throw;
        }
    }
}
