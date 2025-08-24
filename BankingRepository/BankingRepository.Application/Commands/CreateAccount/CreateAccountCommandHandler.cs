using BankingRepository.Application.DTOs;
using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using AutoMapper;
using MediatR;

namespace BankingRepository.Application.Commands.CreateAccount;

public class CreateAccountCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var accountNumber = AccountNumber.Generate();
        const int maxAttempts = 10;
        var attempts = 0;

        do
        {
            accountNumber = AccountNumber.Generate();
            attempts++;
        } while (await unitOfWork.Accounts.ExistsAsync(accountNumber) && attempts < maxAttempts);

        if (attempts >= maxAttempts)
            throw new InvalidOperationException("Unable to generate unique account number");

        var initialBalance = new Money(request.InitialBalance, request.Currency);
        var account = new Account(accountNumber, request.HolderName, initialBalance);

        var createdAccount = await unitOfWork.Accounts.CreateAsync(account);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<AccountDto>(createdAccount);
    }
}