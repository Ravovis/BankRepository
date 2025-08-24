using AutoMapper;
using BankingRepository.Application.Commands.Deposit;
using BankingRepository.Application.Tests.Helpers;
using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace BankingRepository.Application.Tests.Commands;

public class DepositCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly IMapper _mapper;
    private readonly DepositCommandHandler _handler;

    public DepositCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _mapper = MapperHelper.CreateMapper();

        _unitOfWorkMock.Setup(x => x.Accounts).Returns(_accountRepositoryMock.Object);

        _handler = new DepositCommandHandler(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_Should_DepositToAccount()
    {
        // Arrange
        var account = new Account("1234567890", "Samwise Gamgee", new Money(100, "USD"));
        var command = new DepositCommand("1234567890", 50, "Test deposit");

        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("1234567890")).ReturnsAsync(account);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Balance.Should().Be(150);
        _accountRepositoryMock.Verify(x => x.UpdateAsync(account), Times.Once);
        _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistentAccount_Should_ThrowAccountNotFoundException()
    {
        // Arrange
        var command = new DepositCommand("9999999999", 50, "Test deposit");
        _accountRepositoryMock.Setup(x => x.GetByAccountNumberForUpdateAsync("9999999999")).ReturnsAsync((Account?)null);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.RollbackTransactionAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        var action = async () => await _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<AccountNotFoundException>();
        _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(), Times.Once);
    }
}
