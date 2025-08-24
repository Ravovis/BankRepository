using AutoMapper;
using BankingRepository.Application.Commands.Transfer;
using BankingRepository.Application.Tests.Helpers;
using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace BankingRepository.Application.Tests.Commands;

public class TransferCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly IMapper _mapper;
    private readonly TransferCommandHandler _handler;

    public TransferCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _mapper = MapperHelper.CreateMapper();

        _unitOfWorkMock.Setup(x => x.Accounts).Returns(_accountRepositoryMock.Object);

        _handler = new TransferCommandHandler(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidTransfer_Should_TransferFundsBetweenAccounts()
    {
        // Arrange
        var fromAccount = new Account("1111111111", "Gandalf", new Money(200, "USD"));
        var toAccount = new Account("2222222222", "Aragorn", new Money(100, "USD"));
        var command = new TransferCommand("1111111111", "2222222222", 75, "Test transfer");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("1111111111")).ReturnsAsync(fromAccount);
        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("2222222222")).ReturnsAsync(toAccount);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.FromAccount.Balance.Should().Be(125);
        result.ToAccount.Balance.Should().Be(175);
        result.TransferAmount.Should().Be(75);
        result.Currency.Should().Be("USD");

        _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(), Times.Once);
        _accountRepositoryMock.Verify(x => x.UpdateAsync(fromAccount), Times.Once);
        _accountRepositoryMock.Verify(x => x.UpdateAsync(toAccount), Times.Once);
    }

    [Fact]
    public async Task Handle_SameAccount_Should_ThrowInvalidTransactionException()
    {
        // Arrange
        var command = new TransferCommand("1111111111", "1111111111", 50, "Invalid transfer");

        // Act & Assert
        var action = async () => await _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<InvalidTransactionException>()
                    .WithMessage("Cannot transfer to the same account");
    }

    [Fact]
    public async Task Handle_InsufficientFunds_Should_ThrowInsufficientFundsException()
    {
        // Arrange
        var fromAccount = new Account("1111111111", "Gandalf", new Money(50, "USD"));
        var toAccount = new Account("2222222222", "Aragorn", new Money(100, "USD"));
        var command = new TransferCommand("1111111111", "2222222222", 100, "Insufficient transfer");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("1111111111")).ReturnsAsync(fromAccount);
        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("2222222222")).ReturnsAsync(toAccount);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.RollbackTransactionAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        var action = async () => await _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<InsufficientFundsException>();
        _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_DifferentCurrencies_Should_ThrowInvalidTransactionException()
    {
        // Arrange
        var fromAccount = new Account("1111111111", "Gandalf", new Money(100, "USD"));
        var toAccount = new Account("2222222222", "Aragorn", new Money(100, "EUR"));
        var command = new TransferCommand("1111111111", "2222222222", 50, "Currency mismatch");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("1111111111")).ReturnsAsync(fromAccount);
        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("2222222222")).ReturnsAsync(toAccount);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.RollbackTransactionAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        var action = async () => await _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<InvalidTransactionException>()
                    .WithMessage("Currency mismatch: USD vs EUR");
        _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(), Times.Once);
    }
}