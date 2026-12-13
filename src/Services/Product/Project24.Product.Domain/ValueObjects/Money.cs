
using System.Globalization;
using Project24.Product.Domain.Exceptions;

namespace Project24.Product.Domain.ValueObjects;

public sealed record Money
{
    public const string DefaultCurrency = "INR";

    public const int DecimalPlaces = 2;

    public decimal Amount { get; private init; }

    public string Currency { get; private init; } = string.Empty;

    // Required for EF Core materialization fallback.
    private Money()
    {
    }

    public Money(
        decimal amount,
        string currency = DefaultCurrency)
    {
        Amount = ValidateAmount(amount);
        Currency = ValidateCurrency(currency);
    }

    public static Money Zero(
        string currency = DefaultCurrency)
    {
        return new Money(0m, currency);
    }

    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        EnsureSameCurrency(other);

        return new Money(
            Amount + other.Amount,
            Currency);
    }

    public Money Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        EnsureSameCurrency(other);

        return new Money(
            Amount - other.Amount,
            Currency);
    }

    public Money Multiply(int quantity)
    {
        if (quantity < 0)
        {
            throw new InvalidMoneyException(
                "Quantity cannot be negative.");
        }

        return new Money(
            Amount * quantity,
            Currency);
    }

    public static Money operator +(
        Money left,
        Money right)
    {
        ArgumentNullException.ThrowIfNull(left);

        return left.Add(right);
    }

    public static Money operator -(
        Money left,
        Money right)
    {
        ArgumentNullException.ThrowIfNull(left);

        return left.Subtract(right);
    }

    public static Money operator *(
        Money money,
        int quantity)
    {
        ArgumentNullException.ThrowIfNull(money);

        return money.Multiply(quantity);
    }

    public override string ToString()
    {
        return $"{Amount.ToString("F2", CultureInfo.InvariantCulture)} {Currency}";
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new CurrencyMismatchException(
                Currency,
                other.Currency);
        }
    }

    private static decimal ValidateAmount(decimal amount)
    {
        if (amount < 0m)
        {
            throw new InvalidMoneyException(
                "Money amount cannot be negative.");
        }

        if (decimal.Round(amount, DecimalPlaces) != amount)
        {
            throw new InvalidMoneyException(
                $"Money amount cannot exceed " +
                $"{DecimalPlaces} decimal places.");
        }

        return amount;
    }

    private static string ValidateCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidMoneyException(
                "Currency is required.");
        }

        string normalizedCurrency =
            currency.Trim().ToUpperInvariant();

        if (normalizedCurrency is not ("INR" or "USD" or "EUR"))
        {
            throw new InvalidMoneyException(
                $"Currency '{normalizedCurrency}' is not supported.");
        }

        return normalizedCurrency;
    }
}
