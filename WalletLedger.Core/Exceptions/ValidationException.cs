namespace WalletLedger.Core.Exceptions;

// Использую для ошибок, связанных с нарушением бизнес-правил
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}