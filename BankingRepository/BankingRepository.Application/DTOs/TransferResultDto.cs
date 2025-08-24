namespace BankingRepository.Application.DTOs;

public class TransferResultDto
{
    public AccountDto FromAccount { get; set; } = null!;
    public AccountDto ToAccount { get; set; } = null!;
    public decimal TransferAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TransferredAt { get; set; }
}