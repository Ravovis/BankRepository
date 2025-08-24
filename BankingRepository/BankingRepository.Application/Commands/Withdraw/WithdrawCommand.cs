using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Commands.Withdraw;

public record WithdrawCommand(string AccountNumber, decimal Amount, string Description = "Withdrawal")
    : IRequest<AccountDto>;