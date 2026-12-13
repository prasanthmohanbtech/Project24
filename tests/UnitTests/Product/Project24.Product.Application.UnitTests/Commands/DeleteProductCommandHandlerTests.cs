using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Commands.DeleteProduct;

namespace Project24.Product.Application.UnitTests.Commands;

public sealed class DeleteProductCommandHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private IUnitOfWork Uow { get; } = Substitute.For<IUnitOfWork>();
    private DeleteProductCommandHandler Handler => new(Repo, Uow);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Fact]
    public async Task DeletesProduct()
    {
        var p = Sample();
        Repo.GetByIdAsync(p.Id, default).Returns(p);
        Assert.True(await Handler.HandleAsync(new(p.Id), default));
        Repo.Received(1).Remove(p);
        await Uow.Received(1).SaveChangesAsync(default);
    }
    [Fact]
    public async Task MissingProduct() => await Assert.ThrowsAsync<ProductNotFoundException>(() => Handler.HandleAsync(new(Guid.NewGuid()), default));
    [Fact]
    public async Task EmptyId() => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(Guid.Empty), default));
    [Fact]
    public async Task CancellationHonored() => await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler.HandleAsync(new(Guid.NewGuid()), new CancellationToken(true)));
}
