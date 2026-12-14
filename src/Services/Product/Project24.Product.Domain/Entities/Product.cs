
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;

namespace Project24.Product.Domain.Entities;

public sealed class Product
{
    public const int MaxNameLength = 200;

    public const int MaxDescriptionLength = 2000;

    public const int MaxSkuLength = 50;

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Sku { get; private set; } = string.Empty;

    public Money Price { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    // Supports future EF Core materialization.
    private Product()
    {
    }

    public Product(
        string name,
        string description,
        string sku,
        Money price)
    {
        Id = Guid.NewGuid();

        Name = ValidateName(name);

        Description = ValidateDescription(description);

        Sku = ValidateSku(sku);

        Price = ValidatePrice(price);

        IsActive = true;

        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string description)
    {
        string validatedName = ValidateName(name);

        string validatedDescription =
            ValidateDescription(description);

        Name = validatedName;

        Description = validatedDescription;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangePrice(Money newPrice)
    {
        Money validatedPrice = ValidatePrice(newPrice);

        if (Price == validatedPrice)
        {
            return;
        }

        Price = validatedPrice;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidProductException(
                "Product name is required.");
        }

        string normalizedName = name.Trim();

        if (normalizedName.Length > MaxNameLength)
        {
            throw new InvalidProductException(
                $"Product name cannot exceed " +
                $"{MaxNameLength} characters.");
        }

        return normalizedName;
    }

    private static string ValidateDescription(
        string description)
    {
        if (description is null)
        {
            throw new InvalidProductException(
                "Product description cannot be null.");
        }

        string normalizedDescription = description.Trim();

        if (normalizedDescription.Length > MaxDescriptionLength)
        {
            throw new InvalidProductException(
                $"Description cannot exceed " +
                $"{MaxDescriptionLength} characters.");
        }

        return normalizedDescription;
    }

    private static string ValidateSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new InvalidProductException(
                "Product SKU is required.");
        }

        string normalizedSku =
            sku.Trim().ToUpperInvariant();

        if (normalizedSku.Length > MaxSkuLength)
        {
            throw new InvalidProductException(
                $"SKU cannot exceed " +
                $"{MaxSkuLength} characters.");
        }

        return normalizedSku;
    }

    private static Money ValidatePrice(Money price)
    {
        if (price is null)
        {
            throw new InvalidProductException(
                "Product price is required.");
        }

        if (price.Amount <= 0m)
        {
            throw new InvalidProductException(
                "Product price must be greater than zero.");
        }

        return price;
    }
}
