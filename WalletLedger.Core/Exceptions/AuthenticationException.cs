namespace WalletLedger.Core.Exceptions;

// Использую это исключение, когда пользователь не прошeл вход в систему
public class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message)
    {
    }
}