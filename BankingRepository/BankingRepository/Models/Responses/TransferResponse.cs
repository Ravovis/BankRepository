namespace BankingRepository.Models.Responses;

public class TransferResponse
{
    public AccountResponse FromAccount { get; set; } = null!;
    public AccountResponse ToAccount { get; set; } = null!;
    public decimal TransferAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TransferredAt { get; set; }
}