using BankingRepository.Domain.ValueObjects;

namespace BankingRepository.Domain.Entities;

public class Transaction
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public TransactionType Type { get; private set; }
    public Money Amount { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string Reference { get; private set; }

   
    public Account Account { get; private set; } = null!;

    protected Transaction() { } // For EF Core

    public Transaction(int accountId, TransactionType type, Money amount, string description)
    {
        if (amount.Amount <= 0)
            throw new ArgumentException("Transaction amount must be positive", nameof(amount));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));

        AccountId = accountId;
        Type = type;
        Amount = amount;
        Description = description.Trim();
        CreatedAt = DateTime.UtcNow;
        Reference = GenerateReference();
    }

    private static string GenerateReference()
    {
        return $"TRANS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}
