namespace WalletLedger.Core.Exceptions;

// Использую, когда пользователь не имеет права выполнить операцию
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}