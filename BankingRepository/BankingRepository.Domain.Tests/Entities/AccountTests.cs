using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace BankingRepository.Domain.Tests.Entities;

public class AccountTests
{
    [Fact]
    public void Create_Account_With_Valid_Data_Should_Succeed()
    {
        // Arrange
        const string accountNumber = "1234567890";
        const string holderName = "Frodo Baggins";
        var initialBalance = new Money(100.50m);

        // Act
        var account = new Account(accountNumber, holderName, initialBalance);

        // Assert
        account.AccountNumber.Value.Should().Be(accountNumber);
        account.HolderName.Should().Be(holderName);
        account.Balance.Should().Be(initialBalance);
        account.IsActive.Should().BeTrue();
        account.Transactions.Should().HaveCount(1);
        account.Transactions.First().Type.Should().Be(TransactionType.Deposit);
    }

    [Fact]
    public void Create_Account_With_Empty_HolderName_Should_Throw_ArgumentException()
    {
        // Arrange
        const string accountNumber = "1234567890";
        const string holderName = "";
        var initialBalance = new Money(100);

        // Act & Assert
        var action = () => new Account(accountNumber, holderName, initialBalance);
        action.Should().Throw<ArgumentException>()
              .WithParameterName("holderName");
    }

    [Fact]
    public void Create_Account_With_Negative_Balance_Should_Throw_ArgumentException()
    {
        // Arrange
        var accountNumber = "1234567890";
        var holderName = "Frodo Baggins";

        // Act & Assert
        var action = () => new Money(-100);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Deposit_Valid_Amount_Should_Increase_Balance()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100));
        var depositAmount = new Money(50);
        var initialBalance = account.Balance.Amount;

        // Act
        account.Deposit(depositAmount);

        // Assert
        account.Balance.Amount.Should().Be(initialBalance + depositAmount.Amount);
        account.Transactions.Should().HaveCount(2);
        account.Transactions.Last().Type.Should().Be(TransactionType.Deposit);
    }

    [Fact]
    public void Deposit_Negative_Amount_Should_Throw_ArgumentException()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100));

        // Act & Assert
        var action = () => new Money(-50);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Withdraw_Valid_Amount_Should_Decrease_Balance()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100));
        var withdrawAmount = new Money(30);
        var initialBalance = account.Balance.Amount;

        // Act
        account.Withdraw(withdrawAmount);

        // Assert
        account.Balance.Amount.Should().Be(initialBalance - withdrawAmount.Amount);
        account.Transactions.Should().HaveCount(2);
        account.Transactions.Last().Type.Should().Be(TransactionType.Withdrawal);
    }

    [Fact]
    public void Withdraw_Amount_Greater_Than_Balance_Should_Throw_InsufficientFundsException()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(50));
        var withdrawAmount = new Money(100);

        // Act & Assert
        var action = () => account.Withdraw(withdrawAmount);
        action.Should().Throw<InsufficientFundsException>();
    }

    [Fact]
    public void Withdraw_From_Inactive_Account_Should_Throw_InvalidOperationException()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100));
        account.Deactivate();
        var withdrawAmount = new Money(50);

        // Act & Assert
        var action = () => account.Withdraw(withdrawAmount);
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Deactivate_Account_Should_Set_IsActive_To_False()
    {
        // Arrange
        var account = new Account("1234567890", "Frodo Baggins", new Money(100));

        // Act
        account.Deactivate();

        // Assert
        account.IsActive.Should().BeFalse();
    }
}