using System;
using System.ComponentModel.DataAnnotations;

namespace WalletLedger.Core.DTOs;

public class DepositRequestDto
{
    [Required]
    public Guid WalletId { get; set; }
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }
}