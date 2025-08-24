using FluentValidation;

namespace BankingRepository.Application.Commands.Withdraw;

public class WithdrawCommandValidator : AbstractValidator<WithdrawCommand>
{
    public WithdrawCommandValidator()
    {
        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("Account number is required")
            .Length(10, 12).WithMessage("Account number must be 10-12 digits")
            .Must(BeNumeric).WithMessage("Account number must contain only digits");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Withdrawal amount must be greater than zero")
            .LessThanOrEqualTo(100000).WithMessage("Withdrawal amount cannot exceed $100,000 per transaction");

        RuleFor(x => x.Description)
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
    }

    private static bool BeNumeric(string accountNumber)
    {
        return !string.IsNullOrEmpty(accountNumber) && accountNumber.All(char.IsDigit);
    }
}