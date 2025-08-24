using System.ComponentModel.DataAnnotations;

namespace BankingRepository.Models.Requests;

public class WithdrawRequest
{
    [Required]
    [StringLength(12, MinimumLength = 10)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 100000)]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string Description { get; set; } = "Withdrawal";
}