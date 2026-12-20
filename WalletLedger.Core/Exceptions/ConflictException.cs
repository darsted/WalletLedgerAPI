namespace WalletLedger.Core.Exceptions;

// Использую, когда операция конфликтует с существующими данными
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}