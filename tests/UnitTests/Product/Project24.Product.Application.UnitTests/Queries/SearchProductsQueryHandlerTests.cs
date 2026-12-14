using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Queries.SearchProducts;

namespace Project24.Product.Application.UnitTests.Queries;

public sealed class SearchProductsQueryHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private SearchProductsQueryHandler Handler => new(Repo);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Fact]
    public async Task TrimsKeywordAndMapsResults()
    {
        Repo.CountAsync("Phone", default).Returns(1);
        Repo.SearchAsync("Phone", 1, 20, default).Returns((IReadOnlyList<ProductEntity>)new[] { Sample() });
        var result = await Handler.HandleAsync(new(" Phone "), default);
        Assert.Single(result.Items);
        Assert.Equal(1, result.TotalCount);
        await Repo.Received(1).SearchAsync("Phone", 1, 20, default);
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankKeyword(string keyword) => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(keyword), default));
    [Fact]
    public async Task LongKeyword() => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(new string('a', 201)), default));
    [Fact]
    public async Task InvalidPagination() => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new("Phone", 0, 20), default));
    [Fact]
    public async Task CancellationHonored() => await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler.HandleAsync(new("Phone"), new CancellationToken(true)));
}
