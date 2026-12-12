
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using Xunit;

namespace Project24.Product.Domain.UnitTests;

public sealed class MoneyTests
{
    // =====================================================
    // 1. CONSTRUCTION AND VALIDATION
    // 19 test cases
    // =====================================================

    [Fact]
    public void Constructor_WithValidInput_ShouldCreateMoney()
    {
        var money = new Money(49999m, "INR");

        Assert.Equal(49999m, money.Amount);
        Assert.Equal("INR", money.Currency);
    }

    [Fact]
    public void Constructor_WithoutCurrency_ShouldUseDefaultCurrency()
    {
        var money = new Money(1000m);

        Assert.Equal("INR", money.Currency);
    }

    [Fact]
    public void Constructor_WithZeroAmount_ShouldCreateMoney()
    {
        var money = new Money(0m);

        Assert.Equal(0m, money.Amount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-1000)]
    public void Constructor_WithNegativeAmount_ShouldThrowException(
        int amount)
    {
        Assert.Throws<InvalidMoneyException>(() =>
            new Money(amount));
    }

    [Fact]
    public void Constructor_WithValidPrecision_ShouldCreateMoney()
    {
        var money = new Money(100.25m);

        Assert.Equal(100.25m, money.Amount);
    }

    [Fact]
    public void Constructor_WithInvalidPrecision_ShouldThrowException()
    {
        Assert.Throws<InvalidMoneyException>(() =>
            new Money(100.251m));
    }

    [Fact]
    public void Constructor_WithTrailingZeros_ShouldCreateMoney()
    {
        var money = new Money(100.2500m);

        Assert.Equal(100.25m, money.Amount);
    }

    [Theory]
    [InlineData("INR")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public void Constructor_WithSupportedCurrency_ShouldCreateMoney(
        string currency)
    {
        var money = new Money(1000m, currency);

        Assert.Equal(currency, money.Currency);
    }

    [Theory]
    [InlineData("inr", "INR")]
    [InlineData(" usd ", "USD")]
    [InlineData("eur", "EUR")]
    public void Constructor_ShouldNormalizeCurrency(
        string currency,
        string expectedCurrency)
    {
        var money = new Money(1000m, currency);

        Assert.Equal(expectedCurrency, money.Currency);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("INVALID")]
    [InlineData("ABC")]
    public void Constructor_WithInvalidCurrency_ShouldThrowException(
        string currency)
    {
        Assert.Throws<InvalidMoneyException>(() =>
            new Money(1000m, currency));
    }

    [Fact]
    public void Constructor_WithNullCurrency_ShouldThrowException()
    {
        Assert.Throws<InvalidMoneyException>(() =>
            new Money(1000m, null!));
    }

    // =====================================================
    // 2. ZERO FACTORY
    // 2 test cases
    // =====================================================

    [Fact]
    public void Zero_ShouldCreateZeroMoneyWithDefaultCurrency()
    {
        var money = Money.Zero();

        Assert.Equal(0m, money.Amount);
        Assert.Equal("INR", money.Currency);
    }

    [Fact]
    public void Zero_WithCurrency_ShouldPreserveCurrency()
    {
        var money = Money.Zero("USD");

        Assert.Equal(0m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    // =====================================================
    // 3. VALUE EQUALITY
    // 3 test cases
    // =====================================================

    [Fact]
    public void Equality_WithSameValues_ShouldBeEqual()
    {
        var first = new Money(1000m, "INR");

        var second = new Money(1000m, "inr");

        Assert.Equal(first, second);

        Assert.True(first == second);

        Assert.NotSame(first, second);

        Assert.Equal(
            first.GetHashCode(),
            second.GetHashCode());
    }

    [Fact]
    public void Equality_WithDifferentAmounts_ShouldNotBeEqual()
    {
        var first = new Money(1000m);

        var second = new Money(2000m);

        Assert.NotEqual(first, second);

        Assert.True(first != second);
    }

    [Fact]
    public void Equality_WithDifferentCurrencies_ShouldNotBeEqual()
    {
        var first = new Money(1000m, "INR");

        var second = new Money(1000m, "USD");

        Assert.NotEqual(first, second);
    }

    // =====================================================
    // 4. ADDITION
    // 3 test cases
    // =====================================================

    [Fact]
    public void Add_WithSameCurrency_ShouldReturnNewMoney()
    {
        var first = new Money(1000m);

        var second = new Money(500m);

        var result = first.Add(second);

        Assert.Equal(new Money(1500m), result);

        Assert.Equal(1000m, first.Amount);

        Assert.Equal(500m, second.Amount);

        Assert.NotSame(first, result);
    }

    [Fact]
    public void Add_WithDifferentCurrencies_ShouldThrowException()
    {
        var first = new Money(1000m, "INR");

        var second = new Money(500m, "USD");

        var exception =
            Assert.Throws<CurrencyMismatchException>(() =>
                first.Add(second));

        Assert.Equal("INR", exception.FirstCurrency);

        Assert.Equal("USD", exception.SecondCurrency);
    }

    [Fact]
    public void AdditionOperator_ShouldAddMoney()
    {
        var first = new Money(1000m);

        var second = new Money(500m);

        var result = first + second;

        Assert.Equal(new Money(1500m), result);
    }

    // =====================================================
    // 5. SUBTRACTION
    // 4 test cases
    // =====================================================

    [Fact]
    public void Subtract_WithValidAmount_ShouldReturnNewMoney()
    {
        var first = new Money(1000m);

        var second = new Money(500m);

        var result = first.Subtract(second);

        Assert.Equal(new Money(500m), result);

        Assert.Equal(1000m, first.Amount);

        Assert.Equal(500m, second.Amount);
    }

    [Fact]
    public void Subtract_WithNegativeResult_ShouldThrowException()
    {
        var first = new Money(500m);

        var second = new Money(1000m);

        Assert.Throws<InvalidMoneyException>(() =>
            first.Subtract(second));
    }

    [Fact]
    public void Subtract_WithDifferentCurrencies_ShouldThrowException()
    {
        var first = new Money(1000m, "INR");

        var second = new Money(500m, "USD");

        Assert.Throws<CurrencyMismatchException>(() =>
            first.Subtract(second));
    }

    [Fact]
    public void SubtractionOperator_ShouldSubtractMoney()
    {
        var first = new Money(1000m);

        var second = new Money(500m);

        var result = first - second;

        Assert.Equal(new Money(500m), result);
    }

    // =====================================================
    // 6. MULTIPLICATION
    // 4 test cases
    // =====================================================

    [Fact]
    public void Multiply_WithPositiveQuantity_ShouldReturnTotal()
    {
        var money = new Money(1000m);

        var result = money.Multiply(3);

        Assert.Equal(new Money(3000m), result);

        Assert.Equal(1000m, money.Amount);
    }

    [Fact]
    public void Multiply_WithZeroQuantity_ShouldReturnZero()
    {
        var money = new Money(1000m);

        var result = money.Multiply(0);

        Assert.Equal(Money.Zero(), result);
    }

    [Fact]
    public void Multiply_WithNegativeQuantity_ShouldThrowException()
    {
        var money = new Money(1000m);

        Assert.Throws<InvalidMoneyException>(() =>
            money.Multiply(-1));
    }

    [Fact]
    public void MultiplicationOperator_ShouldMultiplyMoney()
    {
        var money = new Money(1000m);

        var result = money * 3;

        Assert.Equal(new Money(3000m), result);
    }

    // =====================================================
    // 7. FORMATTING
    // 1 test case
    // =====================================================

    [Fact]
    public void ToString_ShouldReturnAmountAndCurrency()
    {
        var money = new Money(1000.5m, "INR");

        Assert.Equal("1000.50 INR", money.ToString());
    }
}
