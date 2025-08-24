using BankingRepository.Application.DTOs;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace BankingRepository.Application.Queries.GetAccount;

public class GetAccountQueryHandler : IRequestHandler<GetAccountQuery, AccountDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAccountQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AccountDto> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await _unitOfWork.Accounts.GetByAccountNumberAsync(request.AccountNumber);
        if (account == null)
            throw new AccountNotFoundException(request.AccountNumber);

        return _mapper.Map<AccountDto>(account);
    }
}