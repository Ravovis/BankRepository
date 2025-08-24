using BankingRepository.Application.DTOs;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using AutoMapper;
using MediatR;

namespace BankingRepository.Application.Commands.Transfer;

public class TransferCommandHandler : IRequestHandler<TransferCommand, TransferResultDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TransferCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TransferResultDto> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        if (request.FromAccountNumber == request.ToAccountNumber)
            throw new InvalidTransactionException("Cannot transfer to the same account");

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var fromAccount = await _unitOfWork.Accounts.GetByAccountNumberForUpdateAsync(request.FromAccountNumber);
            if (fromAccount == null)
                throw new AccountNotFoundException(request.FromAccountNumber);

            var toAccount = await _unitOfWork.Accounts.GetByAccountNumberForUpdateAsync(request.ToAccountNumber);
            if (toAccount == null)
                throw new AccountNotFoundException(request.ToAccountNumber);

            if (fromAccount.Balance.Currency != toAccount.Balance.Currency)
                throw new InvalidTransactionException($"Currency mismatch: {fromAccount.Balance.Currency} vs {toAccount.Balance.Currency}");

            var transferAmount = new Money(request.Amount, fromAccount.Balance.Currency);

            fromAccount.Withdraw(transferAmount, $"Transfer to {request.ToAccountNumber}: {request.Description}");
            toAccount.Deposit(transferAmount, $"Transfer from {request.FromAccountNumber}: {request.Description}");

            await _unitOfWork.Accounts.UpdateAsync(fromAccount);
            await _unitOfWork.Accounts.UpdateAsync(toAccount);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new TransferResultDto
            {
                FromAccount = _mapper.Map<AccountDto>(fromAccount),
                ToAccount = _mapper.Map<AccountDto>(toAccount),
                TransferAmount = request.Amount,
                Currency = fromAccount.Balance.Currency,
                Description = request.Description,
                TransferredAt = DateTime.UtcNow
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}