using BankingRepository.Integration.Tests.TestFixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BankingRepository.Models.Requests;
using BankingRepository.Models.Responses;
using Xunit;

namespace BankingRepository.Integration.Tests.Scenarios;

public class BankingWorkflowTests(BankingRepositoryWebApplicationFactory factory)
    : IClassFixture<BankingRepositoryWebApplicationFactory>
{
    private readonly HttpClient _httpClient = factory.CreateClient();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [Fact]
    public async Task CompleteBankingWorkflow_Should_ExecuteSuccessfully()
    {
        // Step 1: Create two accounts
        var aliceRequest = new CreateAccountRequest
        {
            HolderName = "Arwen Undómiel",
            InitialBalance = 1000,
            Currency = "USD"
        };

        var bobRequest = new CreateAccountRequest
        {
            HolderName = "Boromir",
            InitialBalance = 500,
            Currency = "USD"
        };

        var aliceResponse = await _httpClient.PostAsJsonAsync("/api/accounts", aliceRequest, _jsonOptions);
        var bobResponse = await _httpClient.PostAsJsonAsync("/api/accounts", bobRequest, _jsonOptions);

        aliceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        bobResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var aliceContent = await aliceResponse.Content.ReadAsStringAsync();
        var bobContent = await bobResponse.Content.ReadAsStringAsync();

        var aliceApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(aliceContent, _jsonOptions);
        var bobApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(bobContent, _jsonOptions);

        var aliceAccountNumber = aliceApiResponse!.Data!.AccountNumber;
        var bobAccountNumber = bobApiResponse!.Data!.AccountNumber;

        // Step 2: Arwen deposits more money
        var depositRequest = new DepositRequest
        {
            AccountNumber = aliceAccountNumber,
            Amount = 200,
            Description = "Salary deposit"
        };

        var depositResponse = await _httpClient.PostAsJsonAsync("/api/transactions/deposit", depositRequest, _jsonOptions);
        depositResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Step 3: Arwen transfers money to Boromir
        var transferRequest = new TransferRequest
        {
            FromAccountNumber = aliceAccountNumber,
            ToAccountNumber = bobAccountNumber,
            Amount = 300,
            Description = "Payment to Boromir"
        };

        var transferResponse = await _httpClient.PostAsJsonAsync("/api/transactions/transfer", transferRequest, _jsonOptions);
        transferResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var transferContent = await transferResponse.Content.ReadAsStringAsync();
        var transferApiResponse = JsonSerializer.Deserialize<ApiResponse<TransferResponse>>(transferContent, _jsonOptions);

        // Verify final balances
        transferApiResponse!.Data!.FromAccount.Balance.Should().Be(900); 
        transferApiResponse.Data.ToAccount.Balance.Should().Be(800);

        // Step 4: Boromir withdraws some money
        var withdrawRequest = new WithdrawRequest
        {
            AccountNumber = bobAccountNumber,
            Amount = 150,
            Description = "Cash withdrawal"
        };

        var withdrawResponse = await _httpClient.PostAsJsonAsync("/api/transactions/withdraw", withdrawRequest, _jsonOptions);
        withdrawResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var withdrawContent = await withdrawResponse.Content.ReadAsStringAsync();
        var withdrawApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(withdrawContent, _jsonOptions);

        withdrawApiResponse!.Data!.Balance.Should().Be(650);

        // Step 5: Get all accounts and verify the final state
        var allAccountsResponse = await _httpClient.GetAsync("/api/accounts");
        allAccountsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var allAccountsContent = await allAccountsResponse.Content.ReadAsStringAsync();
        var allAccountsApiResponse = JsonSerializer.Deserialize<ApiResponse<IEnumerable<AccountResponse>>>(allAccountsContent, _jsonOptions);

        allAccountsApiResponse!.Data!.Should().HaveCount(c => c >= 2);

        var alice = allAccountsApiResponse.Data!.First(a => a.AccountNumber == aliceAccountNumber);
        var bob = allAccountsApiResponse.Data!.First(a => a.AccountNumber == bobAccountNumber);

        alice.Balance.Should().Be(900);
        bob.Balance.Should().Be(650);

        alice.Transactions.Should().HaveCount(c => c >= 3); 
        bob.Transactions.Should().HaveCount(c => c >= 3); 
    }

    [Fact]
    public async Task CreateMultipleAccounts_Should_GenerateUniqueAccountNumbers()
    {
        // Arrange
        var accountRequests = new[]
        {
            new CreateAccountRequest { HolderName = "Faramir", InitialBalance = 100, Currency = "USD" },
            new CreateAccountRequest { HolderName = "Éowyn", InitialBalance = 200, Currency = "USD" },
            new CreateAccountRequest { HolderName = "Merry", InitialBalance = 300, Currency = "USD" },
            new CreateAccountRequest { HolderName = "Pippin", InitialBalance = 400, Currency = "USD" },
            new CreateAccountRequest { HolderName = "Treebeard", InitialBalance = 500, Currency = "USD" }
        };

        var accountNumbers = new List<string>();

        // Act
        foreach (var request in accountRequests)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/accounts", request, _jsonOptions);
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

            accountNumbers.Add(apiResponse!.Data!.AccountNumber);
        }

        // Assert
        accountNumbers.Should().HaveCount(5);
        accountNumbers.Should().OnlyHaveUniqueItems();

        accountNumbers.Should().AllSatisfy(number =>
        {
            number.Should().MatchRegex(@"^\d{10,12}$");
        });
    }

    [Fact]
    public async Task ConcurrentTransactions_Should_MaintainDataConsistency()
    {
        // Arrange
        var createRequest = new CreateAccountRequest
        {
            HolderName = "Théoden",
            InitialBalance = 1000,
            Currency = "USD"
        };

        var createResponse = await _httpClient.PostAsJsonAsync("/api/accounts", createRequest, _jsonOptions);
        var createContent = await createResponse.Content.ReadAsStringAsync();
        var createApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(createContent, _jsonOptions);
        var accountNumber = createApiResponse!.Data!.AccountNumber;

        // Act
        var depositTasks = Enumerable.Range(1, 10).Select(async i =>
        {
            var depositRequest = new DepositRequest
            {
                AccountNumber = accountNumber,
                Amount = 50,
                Description = $"Concurrent deposit {i}"
            };

            return await _httpClient.PostAsJsonAsync("/api/transactions/deposit", depositRequest, _jsonOptions);
        });

        var depositResponses = await Task.WhenAll(depositTasks);

        // Assert
        foreach (var response in depositResponses)
        {
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        
        var finalResponse = await _httpClient.GetAsync($"/api/accounts/{accountNumber}");
        finalResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var finalContent = await finalResponse.Content.ReadAsStringAsync();
        var finalApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(finalContent, _jsonOptions);

        
        finalApiResponse!.Data!.Balance.Should().Be(1500);

        
        finalApiResponse.Data.Transactions.Should().HaveCount(11);
    }

    [Fact]
    public async Task ErrorScenarios_Should_ReturnAppropriateErrorMessages()
    {
        // Test 1: Invalid account creation
        var invalidCreateRequest = new CreateAccountRequest
        {
            HolderName = "",
            InitialBalance = -100,
            Currency = "INVALID"
        };

        var invalidCreateResponse = await _httpClient.PostAsJsonAsync("/api/accounts", invalidCreateRequest, _jsonOptions);
        invalidCreateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Test 2: Transaction on non-existent account
        var invalidDepositRequest = new DepositRequest
        {
            AccountNumber = "9999999999",
            Amount = 100,
            Description = "Test deposit"
        };

        var invalidDepositResponse = await _httpClient.PostAsJsonAsync("/api/transactions/deposit", invalidDepositRequest, _jsonOptions);
        invalidDepositResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var errorContent = await invalidDepositResponse.Content.ReadAsStringAsync();
        var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent, _jsonOptions);

        errorResponse!.Success.Should().BeFalse();
        errorResponse.Message.Should().Contain("not found");

        // Test 3: Invalid transfer amount
        var account = await CreateTestAccount("Saruman", 100);

        var invalidTransferRequest = new TransferRequest
        {
            FromAccountNumber = account,
            ToAccountNumber = account,
            Amount = 50,
            Description = "Invalid transfer"
        };

        var invalidTransferResponse = await _httpClient.PostAsJsonAsync("/api/transactions/transfer", invalidTransferRequest, _jsonOptions);
        invalidTransferResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateAccount_WithInvalidData_Should_ReturnBadRequest()
    {
        // Arrange
        var request = new CreateAccountRequest
        {
            HolderName = "",
            InitialBalance = -10,
            Currency = "USD"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/accounts", request, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<string> CreateTestAccount(string holderName, decimal initialBalance, string currency = "USD")
    {
        var request = new CreateAccountRequest
        {
            HolderName = holderName,
            InitialBalance = initialBalance,
            Currency = currency
        };

        var response = await _httpClient.PostAsJsonAsync("/api/accounts", request, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

        return apiResponse!.Data!.AccountNumber;
    }
}