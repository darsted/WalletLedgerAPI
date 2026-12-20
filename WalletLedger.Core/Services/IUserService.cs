using WalletLedger.Core.Entities;

namespace WalletLedger.Core.Interfaces;

public interface IUserService
{
    Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task UpdateAsync(
        Guid id,
        string username,
        string email,
        CancellationToken cancellationToken = default);
    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}