using BankingRepository.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace BankingRepository.Domain.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Create_Money_With_Valid_Amount_Should_Succeed()
    {
        // Arrange & Act
        var money = new Money(100.50m, "USD");

        // Assert
        money.Amount.Should().Be(100.50m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Create_Money_With_Negative_Amount_Should_Throw_ArgumentException()
    {
        // Act & Assert
        var action = () => new Money(-100, "USD");
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Add_Same_Currency_Should_Return_Correct_Sum()
    {
        // Arrange
        var money1 = new Money(100, "USD");
        var money2 = new Money(50, "USD");

        // Act
        var result = money1.Add(money2);

        // Assert
        result.Amount.Should().Be(150);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Add_Different_Currency_Should_Throw_InvalidOperationException()
    {
        // Arrange
        var money1 = new Money(100, "USD");
        var money2 = new Money(50, "EUR");

        // Act & Assert
        var action = () => money1.Add(money2);
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Subtract_Same_Currency_Should_Return_Correct_Difference()
    {
        // Arrange
        var money1 = new Money(100, "USD");
        var money2 = new Money(30, "USD");

        // Act
        var result = money1.Subtract(money2);

        // Assert
        result.Amount.Should().Be(70);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Subtract_Resulting_In_Negative_Should_Throw_InvalidOperationException()
    {
        // Arrange
        var money1 = new Money(50, "USD");
        var money2 = new Money(100, "USD");

        // Act & Assert
        var action = () => money1.Subtract(money2);
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Money_Operators_Should_Work_Correctly()
    {
        // Arrange
        var money1 = new Money(100, "USD");
        var money2 = new Money(50, "USD");

        // Act & Assert
        var sum = money1 + money2;
        sum.Amount.Should().Be(150);

        var difference = money1 - money2;
        difference.Amount.Should().Be(50);

        (money1 > money2).Should().BeTrue();
        (money1 < money2).Should().BeFalse();
    }
}