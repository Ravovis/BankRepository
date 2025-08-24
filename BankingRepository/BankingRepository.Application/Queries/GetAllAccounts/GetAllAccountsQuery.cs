using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Queries.GetAllAccounts;

public record GetAllAccountsQuery : IRequest<IEnumerable<AccountDto>>;