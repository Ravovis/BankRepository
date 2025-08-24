using System.ComponentModel.DataAnnotations;

namespace BankingRepository.Models.Requests;

public class CreateAccountRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string HolderName { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal InitialBalance { get; set; }

    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "USD";
}