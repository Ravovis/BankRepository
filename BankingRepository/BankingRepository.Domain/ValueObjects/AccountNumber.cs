namespace BankingRepository.Domain.ValueObjects;

public record AccountNumber
{
    public string Value { get; }

    public AccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Account number cannot be empty", nameof(value));

        if (!IsValidFormat(value))
            throw new ArgumentException("Account number format is invalid", nameof(value));

        Value = value.Trim().ToUpper();
    }

    private static bool IsValidFormat(string accountNumber)
    {
        return accountNumber.Length is >= 10 and <= 12 &&
               accountNumber.All(char.IsDigit);
    }

    public static string Generate()
    {
        var random = new Random();
        var accountNumber = "";

        for (var i = 0; i < 10; i++)
        {
            accountNumber += random.Next(0, 10).ToString();
        }

        return accountNumber;
    }

    public override string ToString() => Value;

    public static implicit operator string(AccountNumber accountNumber) => accountNumber.Value;
}