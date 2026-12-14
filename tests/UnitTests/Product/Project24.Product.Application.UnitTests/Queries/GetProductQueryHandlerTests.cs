using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Queries.GetProduct;

namespace Project24.Product.Application.UnitTests.Queries;

public sealed class GetProductQueryHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private GetProductQueryHandler Handler => new(Repo);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Fact]
    public async Task MapsProduct()
    {
        var p = Sample();
        Repo.GetByIdAsync(p.Id, default).Returns(p);
        var result = await Handler.HandleAsync(new(p.Id), default);
        Assert.NotNull(result);
        Assert.Equal(p.Id, result.Id);
        Assert.Equal(100m, result.Amount);
    }
    [Fact]
    public async Task MissingProductReturnsNull() => Assert.Null(await Handler.HandleAsync(new(Guid.NewGuid()), default));
    [Fact]
    public async Task EmptyId() => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(Guid.Empty), default));
}
