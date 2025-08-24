using BankingRepository.Integration.Tests.TestFixtures;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BankingRepository.Models.Requests;
using BankingRepository.Models.Responses;
using Xunit;
using Xunit.Abstractions;

namespace BankingRepository.Integration.Tests.Controllers;

public class AccountsControllerTests : IClassFixture<BankingRepositoryWebApplicationFactory>
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ITestOutputHelper _output; 


    public AccountsControllerTests(BankingRepositoryWebApplicationFactory factory, ITestOutputHelper output)
    {
        _httpClient = factory.CreateClient();
        _output = output;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task CreateAccount_WithValidData_Should_ReturnCreatedAccount()
    {
        // Arrange
        var request = new CreateAccountRequest
        {
            HolderName = "Frodo Baggins",
            InitialBalance = 100.50m,
            Currency = "USD"
        };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/api/accounts", request, _jsonOptions);

        var rawContent = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        if (string.IsNullOrEmpty(rawContent))
        {
            throw new Exception("Response content is empty!");
        }

        try
        {
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(rawContent, _jsonOptions);

            _output.WriteLine($"Deserialized apiResponse: {apiResponse != null}");
            _output.WriteLine($"apiResponse.Success: {apiResponse?.Success}");
            _output.WriteLine($"apiResponse.Data: {apiResponse?.Data != null}");

            apiResponse.Should().NotBeNull();
            apiResponse!.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
            apiResponse.Data!.HolderName.Should().Be("Frodo Baggins");
            apiResponse.Data.Balance.Should().Be(100.50m);
            apiResponse.Data.Currency.Should().Be("USD");
            apiResponse.Data.AccountNumber.Should().NotBeNullOrEmpty();
            apiResponse.Data.IsActive.Should().BeTrue();
        }
        catch (JsonException ex)
        {
            _output.WriteLine($"JSON Deserialization Error: {ex.Message}");

            var rawObject = JsonSerializer.Deserialize<object>(rawContent);
            _output.WriteLine($"Raw object: {rawObject}");

            throw;
        }
    }

    [Fact]
    public async Task GetAccount_WithValidAccountNumber_Should_ReturnAccount()
    {
        // Arrange
        var createRequest = new CreateAccountRequest
        {
            HolderName = "Aragorn",
            InitialBalance = 300,
            Currency = "USD"
        };

        var createResponse = await _httpClient.PostAsJsonAsync("/api/accounts", createRequest, _jsonOptions);
        var createContent = await createResponse.Content.ReadAsStringAsync();
        var createApiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(createContent, _jsonOptions);
        var accountNumber = createApiResponse!.Data!.AccountNumber;

        // Act
        var response = await _httpClient.GetAsync($"/api/accounts/{accountNumber}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountResponse>>(content, _jsonOptions);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.AccountNumber.Should().Be(accountNumber);
        apiResponse.Data.HolderName.Should().Be("Aragorn");
        apiResponse.Data.Balance.Should().Be(300);
    }

    [Fact]
    public async Task GetAccount_WithInvalidAccountNumber_Should_ReturnNotFound()
    {
        // Act
        var response = await _httpClient.GetAsync("/api/accounts/9999999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
