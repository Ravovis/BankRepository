using FluentValidation;

namespace BankingRepository.Application.Commands.Deposit;

public class DepositCommandValidator : AbstractValidator<DepositCommand>
{
    public DepositCommandValidator()
    {
        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("Account number is required")
            .Length(10, 12).WithMessage("Account number must be 10-12 digits")
            .Must(BeNumeric).WithMessage("Account number must contain only digits");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Deposit amount must be greater than zero")
            .LessThanOrEqualTo(1000000).WithMessage("Deposit amount cannot exceed $1,000,000");

        RuleFor(x => x.Description)
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
    }

    private static bool BeNumeric(string accountNumber)
    {
        return !string.IsNullOrEmpty(accountNumber) && accountNumber.All(char.IsDigit);
    }
}
