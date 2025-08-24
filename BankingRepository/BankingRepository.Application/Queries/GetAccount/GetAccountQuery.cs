using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Queries.GetAccount;

public record GetAccountQuery(string AccountNumber) : IRequest<AccountDto>;