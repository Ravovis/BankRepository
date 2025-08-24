using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Commands.CreateAccount;

public record CreateAccountCommand(string HolderName, decimal InitialBalance, string Currency = "USD")
    : IRequest<AccountDto>;