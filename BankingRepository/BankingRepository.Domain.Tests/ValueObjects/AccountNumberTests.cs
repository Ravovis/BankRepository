using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace BankingRepository.Domain.Tests.ValueObjects;

public class AccountNumberTests
{
    [Fact]
    public void Create_AccountNumber_With_Valid_Format_Should_Succeed()
    {
        // Arrange & Act
        var accountNumber = new AccountNumber("1234567890");

        // Assert
        accountNumber.Value.Should().Be("1234567890");
    }

    [Fact]
    public void Create_AccountNumber_With_Empty_Value_Should_Throw_ArgumentException()
    {
        // Act & Assert
        var action = () => new AccountNumber("");
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_AccountNumber_With_Invalid_Length_Should_Throw_ArgumentException()
    {
        // Act & Assert
        var action = () => new AccountNumber("123");
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_AccountNumber_With_Non_Digits_Should_Throw_ArgumentException()
    {
        // Act & Assert
        var action = () => new AccountNumber("12345ABC90");
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Generate_Should_Return_Valid_AccountNumber()
    {
        // Act
        var accountNumber = AccountNumber.Generate();

        // Assert
        accountNumber.Should().HaveLength(10);
        accountNumber.Should().MatchRegex(@"^\d{10}$");
    }

    [Fact]
    public void Implicit_Conversion_To_String_Should_Work()
    {
        // Arrange
        var accountNumber = new AccountNumber("1234567890");

        // Act
        string value = accountNumber;

        // Assert
        value.Should().Be("1234567890");
    }
}