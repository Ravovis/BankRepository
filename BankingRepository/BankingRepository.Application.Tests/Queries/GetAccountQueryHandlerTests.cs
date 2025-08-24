using AutoMapper;
using BankingRepository.Application.Tests.Helpers;
using BankingRepository.Application.Queries.GetAccount;
using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace BankingRepository.Application.Tests.Queries;

public class GetAccountQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly IMapper _mapper;
    private readonly GetAccountQueryHandler _handler;

    public GetAccountQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _accountRepositoryMock = new Mock<IAccountRepository>();

        _mapper = MapperHelper.CreateMapper();

        _unitOfWorkMock.Setup(x => x.Accounts).Returns(_accountRepositoryMock.Object);

        _handler = new GetAccountQueryHandler(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ExistingAccount_Should_ReturnAccountDto()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100.50m, "USD"));
        var query = new GetAccountQuery("1234567890");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberAsync("1234567890")).ReturnsAsync(account);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AccountNumber.Should().Be("1234567890");
        result.HolderName.Should().Be("Frodo Baggins");
        result.Balance.Should().Be(100.50m);
        result.Currency.Should().Be("USD");
        result.IsActive.Should().BeTrue();
        result.Transactions.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_NonExistentAccount_Should_ThrowAccountNotFoundException()
    {
        // Arrange
        var query = new GetAccountQuery("9999999999");
        _accountRepositoryMock.Setup(x => x.GetByAccountNumberAsync("9999999999")).ReturnsAsync((Account?)null);

        // Act & Assert
        var action = async () => await _handler.Handle(query, CancellationToken.None);
        await action.Should().ThrowAsync<AccountNotFoundException>()
                    .WithMessage("Account with number '9999999999' was not found.");
    }

    [Fact]
    public async Task Handle_AccountWithTransactions_Should_ReturnMappedTransactions()
    {
        // Arrange
        var account = new Account("1234567890", "Arwen Undómiel", new Money(500m, "USD"));
        
        account.Deposit(new Money(100m, "USD"), "Bonus payment");
        account.Withdraw(new Money(50m, "USD"), "ATM withdrawal");

        var query = new GetAccountQuery("1234567890");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberAsync("1234567890")).ReturnsAsync(account);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AccountNumber.Should().Be("1234567890");
        result.HolderName.Should().Be("Arwen Undómiel");
        result.Balance.Should().Be(550m);
        result.Currency.Should().Be("USD");
        result.Transactions.Should().HaveCount(3);

        result.Transactions.Should().Contain(t => t.Type == "Deposit");
        result.Transactions.Should().Contain(t => t.Type == "Withdrawal");

        result.Transactions.Should().Contain(t => t.Amount == 500m && t.Description.Contains("Initial"));
        result.Transactions.Should().Contain(t => t.Amount == 100m && t.Description == "Bonus payment");
        result.Transactions.Should().Contain(t => t.Amount == 50m && t.Description == "ATM withdrawal");
    }
}