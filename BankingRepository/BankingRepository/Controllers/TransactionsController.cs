using BankingRepository.Application.Commands.Deposit;
using BankingRepository.Application.Commands.Transfer;
using BankingRepository.Application.Commands.Withdraw;
using BankingRepository.Models.Requests;
using BankingRepository.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BankingRepository.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(IMediator mediator, ILogger<TransactionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Deposit funds into an account
    /// </summary>
    [HttpPost("deposit")]
    [ProducesResponseType(typeof(ApiResponse<AccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> Deposit([FromBody] DepositRequest request)
    {
        _logger.LogInformation("Depositing {Amount} to account {AccountNumber}", request.Amount, request.AccountNumber);

        var command = new DepositCommand(request.AccountNumber, request.Amount, request.Description);
        var account = await _mediator.Send(command);

        var response = new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            HolderName = account.HolderName,
            Balance = account.Balance,
            Currency = account.Currency,
            CreatedAt = account.CreatedAt,
            IsActive = account.IsActive,
            Transactions = account.Transactions?.Select(t => new TransactionResponse
            {
                Id = t.Id,
                Type = t.Type,
                Amount = t.Amount,
                Currency = t.Currency,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                Reference = t.Reference
            }).ToList() ?? []
        };

        return Ok(ApiResponse<AccountResponse>.CreateSuccess(response, "Deposit completed successfully"));
    }

    /// <summary>
    /// Withdraw funds from an account
    /// </summary>
    [HttpPost("withdraw")]
    [ProducesResponseType(typeof(ApiResponse<AccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> Withdraw([FromBody] WithdrawRequest request)
    {
        _logger.LogInformation("Withdrawing {Amount} from account {AccountNumber}", request.Amount, request.AccountNumber);

        var command = new WithdrawCommand(request.AccountNumber, request.Amount, request.Description);
        var account = await _mediator.Send(command);

        var response = new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            HolderName = account.HolderName,
            Balance = account.Balance,
            Currency = account.Currency,
            CreatedAt = account.CreatedAt,
            IsActive = account.IsActive,
            Transactions = account.Transactions?.Select(t => new TransactionResponse
            {
                Id = t.Id,
                Type = t.Type,
                Amount = t.Amount,
                Currency = t.Currency,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                Reference = t.Reference
            }).ToList() ?? []
        };

        return Ok(ApiResponse<AccountResponse>.CreateSuccess(response, "Withdrawal completed successfully"));
    }

    /// <summary>
    /// Transfer funds between accounts
    /// </summary>
    [HttpPost("transfer")]
    [ProducesResponseType(typeof(ApiResponse<TransferResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TransferResponse>>> Transfer([FromBody] TransferRequest request)
    {
        _logger.LogInformation("Transferring {Amount} from {FromAccount} to {ToAccount}",
            request.Amount, request.FromAccountNumber, request.ToAccountNumber);

        var command = new TransferCommand(request.FromAccountNumber, request.ToAccountNumber, request.Amount, request.Description);
        var result = await _mediator.Send(command);

        var response = new TransferResponse
        {
            FromAccount = new AccountResponse
            {
                Id = result.FromAccount.Id,
                AccountNumber = result.FromAccount.AccountNumber,
                HolderName = result.FromAccount.HolderName,
                Balance = result.FromAccount.Balance,
                Currency = result.FromAccount.Currency,
                CreatedAt = result.FromAccount.CreatedAt,
                IsActive = result.FromAccount.IsActive,
                Transactions = result.FromAccount.Transactions?.Select(t => new TransactionResponse
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Currency = t.Currency,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    Reference = t.Reference
                }).ToList() ?? []
            },
            ToAccount = new AccountResponse
            {
                Id = result.ToAccount.Id,
                AccountNumber = result.ToAccount.AccountNumber,
                HolderName = result.ToAccount.HolderName,
                Balance = result.ToAccount.Balance,
                Currency = result.ToAccount.Currency,
                CreatedAt = result.ToAccount.CreatedAt,
                IsActive = result.ToAccount.IsActive,
                Transactions = result.ToAccount.Transactions?.Select(t => new TransactionResponse
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Currency = t.Currency,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    Reference = t.Reference
                }).ToList() ?? []
            },
            TransferAmount = result.TransferAmount,
            Currency = result.Currency,
            Description = result.Description,
            TransferredAt = result.TransferredAt
        };

        return Ok(ApiResponse<TransferResponse>.CreateSuccess(response, "Transfer completed successfully"));
    }
}