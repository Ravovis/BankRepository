namespace BankingRepository.Domain.Exceptions;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message)
    {
    }

    public InsufficientFundsException(decimal currentBalance, decimal requestedAmount)
        : base($"Insufficient funds. Current balance: {currentBalance:C}, Requested amount: {requestedAmount:C}")
    {
    }
}