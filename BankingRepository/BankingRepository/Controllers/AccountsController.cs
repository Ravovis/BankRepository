using BankingRepository.Application.Commands.CreateAccount;
using BankingRepository.Application.Queries.GetAccount;
using BankingRepository.Application.Queries.GetAllAccounts;
using BankingRepository.Models.Requests;
using BankingRepository.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BankingRepository.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(IMediator mediator, ILogger<AccountsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all accounts
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AccountResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<AccountResponse>>>> GetAllAccounts()
    {
        _logger.LogInformation("Getting all accounts");

        var accounts = await _mediator.Send(new GetAllAccountsQuery());
        var response = accounts.Select(account => new AccountResponse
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
        });

        return Ok(ApiResponse<IEnumerable<AccountResponse>>.CreateSuccess(response, "Accounts retrieved successfully"));
    }

    /// <summary>
    /// Get account by account number
    /// </summary>
    [HttpGet("{accountNumber}")]
    [ProducesResponseType(typeof(ApiResponse<AccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> GetAccount(string accountNumber)
    {
        _logger.LogInformation("Getting account {AccountNumber}", accountNumber);

        var account = await _mediator.Send(new GetAccountQuery(accountNumber));
        var response = new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            HolderName = account.HolderName,
            Balance = account.Balance,
            Currency = account.Currency,
            CreatedAt = account.CreatedAt,
            IsActive = account.IsActive,
            Transactions = account.Transactions.Select(t => new TransactionResponse
            {
                Id = t.Id,
                Type = t.Type,
                Amount = t.Amount,
                Currency = t.Currency,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                Reference = t.Reference
            }).ToList()
        };

        return Ok(ApiResponse<AccountResponse>.CreateSuccess(response, "Account retrieved successfully"));
    }

    /// <summary>
    /// Create a new account
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AccountResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> CreateAccount([FromBody] CreateAccountRequest request)
    {
        _logger.LogInformation("Creating account for {HolderName}", request.HolderName);

        var command = new CreateAccountCommand(request.HolderName, request.InitialBalance, request.Currency);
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

        return CreatedAtAction(
            nameof(GetAccount),
            new { accountNumber = account.AccountNumber },
            ApiResponse<AccountResponse>.CreateSuccess(response, "Account created successfully"));
    }
}