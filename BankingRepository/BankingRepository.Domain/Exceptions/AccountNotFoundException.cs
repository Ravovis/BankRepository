namespace BankingRepository.Domain.Exceptions;

public class AccountNotFoundException : Exception
{
    public AccountNotFoundException(string accountNumber)
        : base($"Account with number '{accountNumber}' was not found.")
    {
    }

    public AccountNotFoundException(int accountId)
        : base($"Account with ID '{accountId}' was not found.")
    {
    }
}