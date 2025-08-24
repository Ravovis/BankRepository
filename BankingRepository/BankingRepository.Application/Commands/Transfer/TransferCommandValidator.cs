using FluentValidation;

namespace BankingRepository.Application.Commands.Transfer;

public class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(x => x.FromAccountNumber)
            .NotEmpty().WithMessage("From account number is required")
            .Length(10, 12).WithMessage("From account number must be 10-12 digits")
            .Must(BeNumeric).WithMessage("From account number must contain only digits");

        RuleFor(x => x.ToAccountNumber)
            .NotEmpty().WithMessage("To account number is required")
            .Length(10, 12).WithMessage("To account number must be 10-12 digits")
            .Must(BeNumeric).WithMessage("To account number must contain only digits");

        RuleFor(x => x)
            .Must(x => x.FromAccountNumber != x.ToAccountNumber)
            .WithMessage("From and To account numbers cannot be the same");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Transfer amount must be greater than zero")
            .LessThanOrEqualTo(50000).WithMessage("Transfer amount cannot exceed $50,000 per transaction");

        RuleFor(x => x.Description)
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
    }

    private static bool BeNumeric(string accountNumber)
    {
        return !string.IsNullOrEmpty(accountNumber) && accountNumber.All(char.IsDigit);
    }
}