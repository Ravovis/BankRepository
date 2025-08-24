using BankingRepository.Application.DTOs;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using AutoMapper;
using MediatR;

namespace BankingRepository.Application.Commands.Withdraw;

public class WithdrawCommandHandler : IRequestHandler<WithdrawCommand, AccountDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WithdrawCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AccountDto> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var account = await _unitOfWork.Accounts.GetByAccountNumberForUpdateAsync(request.AccountNumber);
            if (account == null)
                throw new AccountNotFoundException(request.AccountNumber);

            var withdrawAmount = new Money(request.Amount, account.Balance.Currency);
            account.Withdraw(withdrawAmount, request.Description);

            await _unitOfWork.Accounts.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return _mapper.Map<AccountDto>(account);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}