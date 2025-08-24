namespace BankingRepository.Application.DTOs;

public class CreateAccountDto
{
    public string HolderName { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public string Currency { get; set; } = "USD";
}