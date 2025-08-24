using FluentValidation;

namespace BankingRepository.Application.Commands.CreateAccount;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.HolderName)
            .NotEmpty().WithMessage("Holder name is required")
            .MinimumLength(2).WithMessage("Holder name must be at least 2 characters")
            .MaximumLength(100).WithMessage("Holder name must not exceed 100 characters");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("Initial balance cannot be negative");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required")
            .Length(3).WithMessage("Currency must be 3 characters (e.g., USD, EUR)");
    }
}