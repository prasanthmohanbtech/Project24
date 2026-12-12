
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Xunit;

namespace Project24.Product.Domain.UnitTests;

public sealed class ProductTests
{
    private const string DefaultName = "Samsung Galaxy S24";

    private const string DefaultDescription = "Samsung smartphone";

    private const string DefaultSku = "MOB-SAM-S24-001";

    private const decimal DefaultPrice = 49999m;

    // =====================================================
    // TEST HELPER
    // =====================================================

    private static ProductEntity CreateProduct(
        string name = DefaultName,
        string description = DefaultDescription,
        string sku = DefaultSku,
        decimal price = DefaultPrice,
        string currency = Money.DefaultCurrency)
    {
        return new ProductEntity(
            name,
            description,
            sku,
            new Money(price, currency));
    }

    // =====================================================
    // 1. PRODUCT CREATION AND IDENTITY
    // =====================================================

    [Fact]
    public void Constructor_WithValidInput_ShouldCreateProduct()
    {
        var product = CreateProduct(
            sku: "mob-sam-s24-001");

        Assert.NotEqual(Guid.Empty, product.Id);

        Assert.Equal(DefaultName, product.Name);

        Assert.Equal(
            DefaultDescription,
            product.Description);

        Assert.Equal(DefaultSku, product.Sku);

        Assert.Equal(
            new Money(DefaultPrice),
            product.Price);

        Assert.Equal("INR", product.Price.Currency);

        Assert.True(product.IsActive);

        Assert.NotEqual(
            default(DateTime),
            product.CreatedAtUtc);

        Assert.Equal(
            DateTimeKind.Utc,
            product.CreatedAtUtc.Kind);

        Assert.Null(product.UpdatedAtUtc);
    }

    [Fact]
    public void Constructor_WithMultipleProducts_ShouldGenerateUniqueIds()
    {
        var first = CreateProduct();

        var second = CreateProduct();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_ShouldSetValidCreationTimestamp()
    {
        DateTime beforeCreation = DateTime.UtcNow;

        var product = CreateProduct();

        DateTime afterCreation = DateTime.UtcNow;

        Assert.InRange(
            product.CreatedAtUtc,
            beforeCreation,
            afterCreation);

        Assert.Equal(
            DateTimeKind.Utc,
            product.CreatedAtUtc.Kind);
    }

    // =====================================================
    // 2. NAME VALIDATION
    // =====================================================

    [Fact]
    public void Constructor_WithNullName_ShouldThrowException()
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(name: null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhitespaceName_ShouldThrowException(
        string invalidName)
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(name: invalidName));
    }

    [Fact]
    public void Constructor_WithNameExceedingMaximumLength_ShouldThrowException()
    {
        string invalidName = new string(
            'A',
            ProductEntity.MaxNameLength + 1);

        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(name: invalidName));
    }

    [Fact]
    public void Constructor_WithMaximumLengthName_ShouldCreateProduct()
    {
        string name = new string(
            'A',
            ProductEntity.MaxNameLength);

        var product = CreateProduct(name: name);

        Assert.Equal(name, product.Name);

        Assert.Equal(
            ProductEntity.MaxNameLength,
            product.Name.Length);
    }

    [Fact]
    public void Constructor_WithNameContainingWhitespace_ShouldTrimName()
    {
        var product = CreateProduct(
            name: "  Samsung Galaxy S24  ");

        Assert.Equal(DefaultName, product.Name);
    }

    // =====================================================
    // 3. DESCRIPTION VALIDATION
    // =====================================================

    [Fact]
    public void Constructor_WithNullDescription_ShouldThrowException()
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(description: null!));
    }

    [Fact]
    public void Constructor_WithEmptyDescription_ShouldCreateProduct()
    {
        var product = CreateProduct(
            description: string.Empty);

        Assert.Equal(
            string.Empty,
            product.Description);
    }

    [Fact]
    public void Constructor_WithDescriptionExceedingMaximumLength_ShouldThrowException()
    {
        string invalidDescription = new string(
            'D',
            ProductEntity.MaxDescriptionLength + 1);

        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(
                description: invalidDescription));
    }

    [Fact]
    public void Constructor_WithMaximumLengthDescription_ShouldCreateProduct()
    {
        string description = new string(
            'D',
            ProductEntity.MaxDescriptionLength);

        var product = CreateProduct(
            description: description);

        Assert.Equal(
            description,
            product.Description);

        Assert.Equal(
            ProductEntity.MaxDescriptionLength,
            product.Description.Length);
    }

    // =====================================================
    // 4. SKU VALIDATION
    // =====================================================

    [Fact]
    public void Constructor_WithNullSku_ShouldThrowException()
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(sku: null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhitespaceSku_ShouldThrowException(
        string invalidSku)
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(sku: invalidSku));
    }

    [Fact]
    public void Constructor_WithSkuExceedingMaximumLength_ShouldThrowException()
    {
        string invalidSku = new string(
            'S',
            ProductEntity.MaxSkuLength + 1);

        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(sku: invalidSku));
    }

    [Fact]
    public void Constructor_WithMaximumLengthSku_ShouldCreateProduct()
    {
        string sku = new string(
            'S',
            ProductEntity.MaxSkuLength);

        var product = CreateProduct(sku: sku);

        Assert.Equal(sku, product.Sku);

        Assert.Equal(
            ProductEntity.MaxSkuLength,
            product.Sku.Length);
    }

    [Fact]
    public void Constructor_WithLowercaseAndWhitespaceSku_ShouldNormalizeSku()
    {
        var product = CreateProduct(
            sku: "  mob-sam-s24-001  ");

        Assert.Equal(DefaultSku, product.Sku);
    }

    // =====================================================
    // 5. PRICE VALIDATION AND UPDATES
    // =====================================================

    [Fact]
    public void Constructor_WithZeroPrice_ShouldThrowException()
    {
        Assert.Throws<InvalidProductException>(() =>
            CreateProduct(price: 0m));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-5000)]
    public void CreateProduct_WithNegativeMoneyAmount_ShouldThrowException(
        int invalidPrice)
    {
        Assert.Throws<InvalidMoneyException>(() =>
            CreateProduct(price: invalidPrice));
    }

    [Fact]
    public void Constructor_WithSmallPositivePrice_ShouldCreateProduct()
    {
        var product = CreateProduct(price: 0.01m);

        Assert.Equal(
            new Money(0.01m),
            product.Price);
    }

    [Fact]
    public void ChangePrice_WithValidPrice_ShouldUpdatePrice()
    {
        var product = CreateProduct();

        product.ChangePrice(new Money(45999m));

        Assert.Equal(
            new Money(45999m),
            product.Price);

        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void ChangePrice_WithZeroPrice_ShouldPreserveState()
    {
        var product = CreateProduct();

        Assert.Throws<InvalidProductException>(() =>
            product.ChangePrice(Money.Zero()));

        Assert.Equal(
            new Money(DefaultPrice),
            product.Price);

        Assert.Null(product.UpdatedAtUtc);
    }

    [Fact]
    public void ChangePrice_WithSamePrice_ShouldPreserveTimestamp()
    {
        var product = CreateProduct();

        Money originalPrice = product.Price;

        product.ChangePrice(
            new Money(DefaultPrice));

        Assert.Equal(
            new Money(DefaultPrice),
            product.Price);

        Assert.Same(originalPrice, product.Price);

        Assert.Null(product.UpdatedAtUtc);
    }

    [Fact]
    public void Constructor_WithNullPrice_ShouldThrowException()
    {
        Assert.Throws<InvalidProductException>(() =>
            new ProductEntity(
                DefaultName,
                DefaultDescription,
                DefaultSku,
                null!));
    }

    [Fact]
    public void ChangePrice_WithDifferentCurrency_ShouldUpdatePrice()
    {
        var product = CreateProduct();

        product.ChangePrice(
            new Money(DefaultPrice, "USD"));

        Assert.Equal(
            new Money(DefaultPrice, "USD"),
            product.Price);

        Assert.Equal("USD", product.Price.Currency);

        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void ChangePrice_WithNullPrice_ShouldPreserveState()
    {
        var product = CreateProduct();

        Assert.Throws<InvalidProductException>(() =>
            product.ChangePrice(null!));

        Assert.Equal(
            new Money(DefaultPrice),
            product.Price);

        Assert.Null(product.UpdatedAtUtc);
    }

    // =====================================================
    // 6. UPDATE PRODUCT DETAILS
    // =====================================================

    [Fact]
    public void UpdateDetails_WithValidInput_ShouldUpdateProduct()
    {
        var product = CreateProduct();

        Guid originalId = product.Id;

        string originalSku = product.Sku;

        Money originalPrice = product.Price;

        DateTime originalCreatedAt =
            product.CreatedAtUtc;

        product.UpdateDetails(
            "Samsung Galaxy S24 Ultra",
            "  Premium Samsung smartphone  ");

        Assert.Equal(
            "Samsung Galaxy S24 Ultra",
            product.Name);

        Assert.Equal(
            "Premium Samsung smartphone",
            product.Description);

        Assert.Equal(originalId, product.Id);

        Assert.Equal(originalSku, product.Sku);

        Assert.Equal(originalPrice, product.Price);

        Assert.Equal(
            originalCreatedAt,
            product.CreatedAtUtc);

        Assert.True(product.IsActive);

        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_WithInvalidName_ShouldPreserveState()
    {
        var product = CreateProduct();

        Assert.Throws<InvalidProductException>(() =>
            product.UpdateDetails(
                "",
                "Updated description"));

        Assert.Equal(DefaultName, product.Name);

        Assert.Equal(
            DefaultDescription,
            product.Description);

        Assert.Null(product.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_WithInvalidDescription_ShouldPreserveState()
    {
        var product = CreateProduct();

        string invalidDescription = new string(
            'D',
            ProductEntity.MaxDescriptionLength + 1);

        Assert.Throws<InvalidProductException>(() =>
            product.UpdateDetails(
                "Updated product name",
                invalidDescription));

        Assert.Equal(DefaultName, product.Name);

        Assert.Equal(
            DefaultDescription,
            product.Description);

        Assert.Null(product.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_WithNullDescription_ShouldPreserveState()
    {
        var product = CreateProduct();

        Assert.Throws<InvalidProductException>(() =>
            product.UpdateDetails(
                "Updated product name",
                null!));

        Assert.Equal(DefaultName, product.Name);

        Assert.Equal(
            DefaultDescription,
            product.Description);

        Assert.Null(product.UpdatedAtUtc);
    }

    // =====================================================
    // 7. PRODUCT LIFECYCLE
    // =====================================================

    [Fact]
    public void Deactivate_ShouldMakeProductInactive()
    {
        var product = CreateProduct();

        product.Deactivate();

        Assert.False(product.IsActive);

        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void Activate_WithInactiveProduct_ShouldActivateProduct()
    {
        var product = CreateProduct();

        product.Deactivate();

        product.Activate();

        Assert.True(product.IsActive);

        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void Deactivate_WithAlreadyInactiveProduct_ShouldPreserveTimestamp()
    {
        var product = CreateProduct();

        product.Deactivate();

        DateTime? originalTimestamp =
            product.UpdatedAtUtc;

        product.Deactivate();

        Assert.False(product.IsActive);

        Assert.Equal(
            originalTimestamp,
            product.UpdatedAtUtc);
    }

    [Fact]
    public void Activate_WithAlreadyActiveProduct_ShouldPreserveTimestamp()
    {
        var product = CreateProduct();

        product.Activate();

        Assert.True(product.IsActive);

        Assert.Null(product.UpdatedAtUtc);
    }
}
