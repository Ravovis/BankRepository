using System.ComponentModel.DataAnnotations;

namespace BankingRepository.Models.Requests;

public class TransferRequest
{
    [Required]
    [StringLength(12, MinimumLength = 10)]
    public string FromAccountNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(12, MinimumLength = 10)]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 50000)]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string Description { get; set; } = "Transfer";
}