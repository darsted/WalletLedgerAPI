using System;

namespace WalletLedger.Core.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid? FromWalletId { get; set; }
        public Guid ToWalletId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Wallet? FromWallet { get; set; }
        public Wallet ToWallet { get; set; } = null!;
    }
}
