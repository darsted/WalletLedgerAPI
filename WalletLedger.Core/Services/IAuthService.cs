namespace WalletLedger.Core.Interfaces;

public interface IAuthService
{
    Task<Guid> RegisterAsync(
        string username,
        string email,
        string password,
        CancellationToken cancellationToken = default);
    Task<string> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}