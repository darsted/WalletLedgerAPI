using System.ComponentModel.DataAnnotations;

namespace WalletLedger.Core.DTOs;

public class UpdateWalletDto
{
    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "KZT";
}