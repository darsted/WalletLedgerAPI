using System;
using System.ComponentModel.DataAnnotations;

namespace WalletLedger.Core.DTOs;

public class TransferRequestDto
{
    [Required]
    public Guid FromWalletId { get; set; }
    [Required]
    public Guid ToWalletId { get; set; }
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }
}