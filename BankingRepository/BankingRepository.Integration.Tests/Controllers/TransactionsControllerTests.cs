using BankingRepository.Integration.Tests.TestFixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BankingRepository.Models.Requests;
using BankingRepository.Models.Responses;
using Xunit;

namespace BankingRepository.Integration.Tests.Controllers;

public class TransactionsControllerTests : IClassFixture<BankingRepositoryWebApplicationFactory>
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public TransactionsControllerTests(BankingRepositoryWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    private async Task<string> CreateTestAccount(string holderName = "Test User", decimal balance = 1000)
    {
        var createRequest = new CreateAccountRequest
        {
            HolderName = holderName,
            InitialBalance = balance,
            Currency = "USD" 
        };

        var response = await _httpClient.PostAsJsonAsync("/api/accounts", createRequest, _jsonOptions);

       
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

 
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();

        return apiResponse.Data!.AccountNumber;
    }


    [Fact]
    public async Task Deposit_WithValidData_Should_IncreaseBalance()
    {
        // Arrange
        var accountNumber = await CreateTestAccount("Galadriel", 500);
        var depositRequest = new DepositRequest
        {
            AccountNumber = accountNumber,
            Amount = 100,
            Description = "Test deposit"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/deposit", depositRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data!.Balance.Should().Be(600);
    }

    [Fact]
    public async Task Deposit_WithInvalidAccountNumber_Should_ReturnNotFound()
    {
        // Arrange
        var depositRequest = new DepositRequest
        {
            AccountNumber = "9999999999",
            Amount = 100,
            Description = "Test deposit"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/deposit", depositRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Withdraw_WithValidData_Should_DecreaseBalance()
    {
        // Arrange
        var accountNumber = await CreateTestAccount("Legolas", 500);
        var withdrawRequest = new WithdrawRequest
        {
            AccountNumber = accountNumber,
            Amount = 100,
            Description = "Test withdrawal"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/withdraw", withdrawRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data!.Balance.Should().Be(400);
    }

    [Fact]
    public async Task Withdraw_WithInsufficientFunds_Should_ReturnBadRequest()
    {
        // Arrange
        var accountNumber = await CreateTestAccount("Gimli", 50);
        var withdrawRequest = new WithdrawRequest
        {
            AccountNumber = accountNumber,
            Amount = 100,
            Description = "Insufficient funds test"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/withdraw", withdrawRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Transfer_WithValidData_Should_TransferFundsBetweenAccounts()
    {
        // Arrange
        var fromAccountNumber = await CreateTestAccount("Galadriel", 1000);
        var toAccountNumber = await CreateTestAccount("Legolas", 500);

        var transferRequest = new TransferRequest
        {
            FromAccountNumber = fromAccountNumber,
            ToAccountNumber = toAccountNumber,
            Amount = 200,
            Description = "Test transfer"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/transfer", transferRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<TransferResponse>>(content, _jsonOptions);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data!.FromAccount.Balance.Should().Be(800);
        apiResponse.Data.ToAccount.Balance.Should().Be(700);
        apiResponse.Data.TransferAmount.Should().Be(200);
    }

    [Fact]
    public async Task Transfer_ToSameAccount_Should_ReturnBadRequest()
    {
        // Arrange
        var accountNumber = await CreateTestAccount("Galadriel", 1000);

        var transferRequest = new TransferRequest
        {
            FromAccountNumber = accountNumber,
            ToAccountNumber = accountNumber,
            Amount = 100,
            Description = "Invalid transfer"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/transfer", transferRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Transfer_WithInsufficientFunds_Should_ReturnBadRequest()
    {
        // Arrange
        var fromAccountNumber = await CreateTestAccount("Galadriel", 100);
        var toAccountNumber = await CreateTestAccount("Legolas", 500);

        var transferRequest = new TransferRequest
        {
            FromAccountNumber = fromAccountNumber,
            ToAccountNumber = toAccountNumber,
            Amount = 200,
            Description = "Insufficient transfer"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/transactions/transfer", transferRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}