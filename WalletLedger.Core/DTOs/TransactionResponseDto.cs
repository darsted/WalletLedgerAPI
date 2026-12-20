namespace WalletLedger.Core.DTOs;

public class TransactionResponseDto
{
    public Guid Id { get; set; }
    public Guid? FromWalletId { get; set; }
    public Guid ToWalletId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}