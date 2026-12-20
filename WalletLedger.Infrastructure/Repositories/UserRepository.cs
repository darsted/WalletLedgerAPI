using Microsoft.EntityFrameworkCore;
using WalletLedger.Core.Entities;
using WalletLedger.Core.Interfaces;
using WalletLedger.Infrastructure.Data;

namespace WalletLedger.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly WalletLedgerDbContext _context;
    public UserRepository(WalletLedgerDbContext context)
    {
        _context = context;
    }
    // Загружаю пользователя вместе с его кошельками
    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(user => user.Wallets)
            .FirstOrDefaultAsync(
                user => user.Id == id,
                cancellationToken);
    }
    // Ищу пользователя по электронной почте
    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                user => user.Email == email,
                cancellationToken);
    }
    public async Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                user => user.Username == username,
                cancellationToken);
    }

    // Добавляю нового пользователя в контекст EF Core
    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }
    public void Update(User user)
    {
        _context.Users.Update(user);
    }
    public void Delete(User user)
    {
        _context.Users.Remove(user);
    }
}