using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.ValueObjects;

namespace BankingRepository.Domain.Entities;

public class Account
{
    public int Id { get; private set; }
    public AccountNumber AccountNumber { get; private set; }
    public string HolderName { get; private set; }
    public Money Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Transaction> _transactions = [];
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    protected Account() { } // For EF Core

    public Account(string accountNumber, string holderName, Money initialBalance)
    {
        if (string.IsNullOrWhiteSpace(holderName))
            throw new ArgumentException("Holder name cannot be empty", nameof(holderName));

        if (initialBalance.Amount < 0)
            throw new ArgumentException("Initial balance cannot be negative", nameof(initialBalance));

        AccountNumber = new AccountNumber(accountNumber);
        HolderName = holderName.Trim();
        Balance = initialBalance;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        IsActive = true;

        AddTransaction(TransactionType.Deposit, initialBalance, "Initial deposit");
    }

    public void Deposit(Money amount, string description = "Deposit")
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot deposit to inactive account");

        if (amount.Amount <= 0)
            throw new ArgumentException("Deposit amount must be positive", nameof(amount));

        Balance = Balance.Add(amount);
        UpdatedAt = DateTime.UtcNow;
        AddTransaction(TransactionType.Deposit, amount, description);
    }

    public void Withdraw(Money amount, string description = "Withdrawal")
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot withdraw from inactive account");

        if (amount.Amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));

        if (Balance.Amount < amount.Amount)
            throw new InsufficientFundsException($"Insufficient funds. Current balance: {Balance.Amount}, Withdrawal amount: {amount.Amount}");

        Balance = Balance.Subtract(amount);
        UpdatedAt = DateTime.UtcNow;
        AddTransaction(TransactionType.Withdrawal, amount, description);
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    private void AddTransaction(TransactionType type, Money amount, string description)
    {
        var transaction = new Transaction(Id, type, amount, description);
        _transactions.Add(transaction);
    }
}