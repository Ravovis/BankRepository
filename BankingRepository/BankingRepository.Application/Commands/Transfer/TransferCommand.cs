using BankingRepository.Application.DTOs;
using MediatR;

namespace BankingRepository.Application.Commands.Transfer;

public record TransferCommand(string FromAccountNumber, string ToAccountNumber, decimal Amount, string Description = "Transfer")
    : IRequest<TransferResultDto>;