using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);
    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);
    void Update(User user);
    void Delete(User user);
}