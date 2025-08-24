using AutoMapper;
using BankingRepository.Application.Commands.CreateAccount;
using BankingRepository.Application.Tests.Helpers;
using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace BankingRepository.Application.Tests.Commands;

public class CreateAccountCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly IMapper _mapper;
    private readonly CreateAccountCommandHandler _handler;

    public CreateAccountCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _mapper = MapperHelper.CreateMapper();

        _unitOfWorkMock.Setup(x => x.Accounts).Returns(_accountRepositoryMock.Object);

        _handler = new CreateAccountCommandHandler(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_Should_CreateAccount()
    {
        // Arrange
        var command = new CreateAccountCommand("Frodo Baggins", 100.50m, "USD");
        var createdAccount = new Account("1234567890", "Frodo Baggins", new Money(100.50m, "USD"));

        _accountRepositoryMock.Setup(x => x.ExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _accountRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Account>())).ReturnsAsync(createdAccount);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.HolderName.Should().Be("Frodo Baggins");
        result.Balance.Should().Be(100.50m);
        result.Currency.Should().Be("USD");

        _accountRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Account>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateAccountNumber_Should_GenerateNew()
    {
        // Arrange
        var command = new CreateAccountCommand("Frodo Baggins", 100.50m, "USD");
        var createdAccount = new Account("1234567891", "Frodo Baggins", new Money(100.50m, "USD"));

        _accountRepositoryMock.SetupSequence(x => x.ExistsAsync(It.IsAny<string>()))
                            .ReturnsAsync(true)  // First generated number exists
                            .ReturnsAsync(false); // Second generated number doesn't exist

        _accountRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Account>())).ReturnsAsync(createdAccount);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        _accountRepositoryMock.Verify(x => x.ExistsAsync(It.IsAny<string>()), Times.Exactly(2));
    }
}