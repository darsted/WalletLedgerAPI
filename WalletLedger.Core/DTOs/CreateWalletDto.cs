using System.ComponentModel.DataAnnotations;

namespace WalletLedger.Core.DTOs;

public class CreateWalletDto
{
    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "KZT";
}