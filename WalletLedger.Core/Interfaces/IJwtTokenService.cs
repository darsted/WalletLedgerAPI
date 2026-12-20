namespace WalletLedger.Core.Interfaces;

// Определяю контракт генерации JWT для пользователя
public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email);
}