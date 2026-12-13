using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Project24.Product.Infrastructure.Persistence;
using Project24.Product.Infrastructure.Repositories;
using Project24.Product.Domain.ValueObjects;
using Project24.Product.Application.Common.Exceptions;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Xunit;

namespace Project24.Product.Infrastructure.IntegrationTests.Persistence;

public sealed class ProductRepositoryTests : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private ProductDbContext db = null!;
    private ProductRepository repository = null!;
    private UnitOfWork unit = null!;

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        db = new ProductDbContext(new DbContextOptionsBuilder<ProductDbContext>()
            .UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        repository = new ProductRepository(db);
        unit = new UnitOfWork(db);
    }

    public async Task DisposeAsync()
    {
        await db.DisposeAsync();
        await connection.DisposeAsync();
    }

    private async Task<ProductEntity> Add(string sku = "SKU-001", string name = "Samsung Phone")
    {
        var product = new ProductEntity(name, "Test description", sku, new Money(49999m));
        await repository.AddAsync(product);
        await unit.SaveChangesAsync();
        return product;
    }

    [Fact]
    public async Task Create_PersistsProductAndMoney()
    {
        var product = await Add();
        db.ChangeTracker.Clear();
        var saved = await repository.GetByIdAsync(product.Id);
        Assert.NotNull(saved);
        Assert.Equal(49999m, saved.Price.Amount);
        Assert.Equal("INR", saved.Price.Currency);
    }

    [Fact]
    public async Task GetBySku_NormalizesInput()
    {
        var product = await Add();
        Assert.Equal(product.Id, (await repository.GetBySkuAsync(" sku-001 "))?.Id);
    }

    [Fact]
    public async Task ExistsBySku_ReturnsCorrectResult()
    {
        await Add();
        Assert.True(await repository.ExistsBySkuAsync("sku-001"));
        Assert.False(await repository.ExistsBySkuAsync("missing"));
    }

    [Fact]
    public async Task GetById_Missing_ReturnsNull()
    {
        Assert.Null(await repository.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task DuplicateSku_IsRejectedByDatabase()
    {
        await Add();
        await repository.AddAsync(new ProductEntity("Other", "Test", "SKU-001", new Money(100m)));
        await Assert.ThrowsAsync<DuplicateSkuException>(() => unit.SaveChangesAsync());
    }

    [Fact]
    public async Task Update_PersistsChangedPrice()
    {
        var product = await Add();
        product.ChangePrice(new Money(45999m));
        repository.Update(product);
        await unit.SaveChangesAsync();
        db.ChangeTracker.Clear();
        Assert.Equal(45999m, (await repository.GetByIdAsync(product.Id))?.Price.Amount);
    }

    [Fact]
    public async Task Delete_RemovesProduct()
    {
        var product = await Add();
        repository.Remove(product);
        await unit.SaveChangesAsync();
        db.ChangeTracker.Clear();
        Assert.Null(await repository.GetByIdAsync(product.Id));
    }

    [Fact]
    public async Task Pagination_ReturnsOrderedPage()
    {
        await Add("A", "Alpha");
        await Add("B", "Beta");
        await Add("C", "Gamma");
        var page = await repository.GetAllAsync(2, 1);
        Assert.Equal("Beta", Assert.Single(page).Name);
    }

    [Fact]
    public async Task Search_MatchesIgnoringAsciiCase()
    {
        await Add("A", "Samsung Phone");
        await Add("B", "Apple Phone");
        var result = await repository.SearchAsync("SAMSUNG", 1, 10);
        Assert.Equal("A", Assert.Single(result).Sku);
    }

    [Fact]
    public async Task Count_SupportsSearchFilter()
    {
        await Add("A", "Samsung Phone");
        await Add("B", "Apple Phone");
        Assert.Equal(2, await repository.CountAsync());
        Assert.Equal(1, await repository.CountAsync("Samsung"));
    }
}
