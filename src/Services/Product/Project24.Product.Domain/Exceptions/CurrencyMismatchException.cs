
namespace Project24.Product.Domain.Exceptions;

public sealed class CurrencyMismatchException : DomainException
{
    public string FirstCurrency { get; }

    public string SecondCurrency { get; }

    public CurrencyMismatchException(
        string firstCurrency,
        string secondCurrency)
        : base(
            $"Cannot perform a monetary operation between " +
            $"{firstCurrency} and {secondCurrency}.")
    {
        FirstCurrency = firstCurrency;
        SecondCurrency = secondCurrency;
    }
}
