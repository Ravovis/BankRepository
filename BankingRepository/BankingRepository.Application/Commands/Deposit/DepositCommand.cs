using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Commands.Deposit;

public record DepositCommand(string AccountNumber, decimal Amount, string Description = "Deposit")
    : IRequest<AccountDto>;