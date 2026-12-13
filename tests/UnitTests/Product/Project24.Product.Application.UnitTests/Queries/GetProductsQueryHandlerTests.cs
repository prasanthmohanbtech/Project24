using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Queries.GetProducts;

namespace Project24.Product.Application.UnitTests.Queries;

public sealed class GetProductsQueryHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private GetProductsQueryHandler Handler => new(Repo);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Fact]
    public async Task ReturnsPage()
    {
        Repo.CountAsync(null, default).Returns(21);
        Repo.GetAllAsync(1, 20, default).Returns((IReadOnlyList<ProductEntity>)new[] { Sample() });
        var result = await Handler.HandleAsync(new(1, 20), default);
        Assert.Single(result.Items);
        Assert.Equal(21, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.True(result.HasNextPage);
    }
    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task InvalidPagination(int page, int size) => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(page, size), default));
    [Fact]
    public async Task CancellationHonored() => await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler.HandleAsync(new(), new CancellationToken(true)));
}
