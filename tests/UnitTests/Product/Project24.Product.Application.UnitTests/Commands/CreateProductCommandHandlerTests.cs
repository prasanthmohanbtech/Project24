using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Commands.CreateProduct;

namespace Project24.Product.Application.UnitTests.Commands;

public sealed class CreateProductCommandHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private IUnitOfWork Uow { get; } = Substitute.For<IUnitOfWork>();
    private CreateProductCommandHandler Handler => new(Repo, Uow);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Theory]
    [InlineData("SKU1")]
    [InlineData(" sku2 ")]
    public async Task CreatesProduct(string sku)
    {
        var id = await Handler.HandleAsync(new("Phone", "Description", sku, 100, "INR"), default);
        Assert.NotEqual(Guid.Empty, id);
        await Repo.Received(1).AddAsync(Arg.Is<ProductEntity>(p => p.Id == id && p.Sku == sku.Trim().ToUpperInvariant()), default);
        await Uow.Received(1).SaveChangesAsync(default);
    }
    [Fact]
    public async Task DuplicateSkuRejected()
    {
        Repo.ExistsBySkuAsync("SKU", default).Returns(true);
        await Assert.ThrowsAsync<DuplicateSkuException>(() => Handler.HandleAsync(new("Phone", "", "SKU", 100, "INR"), default));
        await Uow.DidNotReceive().SaveChangesAsync(default);
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task InvalidPriceRejected(int price)
    {
        await Assert.ThrowsAnyAsync<DomainException>(() => Handler.HandleAsync(new("Phone", "", "SKU", price, "INR"), default));
        await Uow.DidNotReceive().SaveChangesAsync(default);
    }
    [Fact]
    public async Task CancellationHonored() => await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler.HandleAsync(new("Phone", "", "SKU", 100, "INR"), new CancellationToken(true)));
}
