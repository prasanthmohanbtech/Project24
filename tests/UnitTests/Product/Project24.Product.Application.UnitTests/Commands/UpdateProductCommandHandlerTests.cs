using Xunit;
using NSubstitute;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
using Project24.Product.Application.Features.Products.Commands.UpdateProduct;

namespace Project24.Product.Application.UnitTests.Commands;

public sealed class UpdateProductCommandHandlerTests
{
    private IProductRepository Repo { get; } = Substitute.For<IProductRepository>();
    private IUnitOfWork Uow { get; } = Substitute.For<IUnitOfWork>();
    private UpdateProductCommandHandler Handler => new(Repo, Uow);
    private static ProductEntity Sample() => new("Phone", "Description", "SKU", new Money(100, "INR"));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdatesProduct(bool active)
    {
        var p = Sample();
        Repo.GetByIdAsync(p.Id, default).Returns(p);
        Assert.True(await Handler.HandleAsync(new(p.Id, "Updated", "New", 200, "INR", active), default));
        Assert.Equal("Updated", p.Name);
        Assert.Equal(200m, p.Price.Amount);
        Assert.Equal(active, p.IsActive);
        Repo.Received(1).Update(p);
        await Uow.Received(1).SaveChangesAsync(default);
    }
    [Fact]
    public async Task MissingProduct() => await Assert.ThrowsAsync<ProductNotFoundException>(() => Handler.HandleAsync(new(Guid.NewGuid(), "Phone", "", 100, "INR", true), default));
    [Fact]
    public async Task EmptyId() => await Assert.ThrowsAsync<RequestValidationException>(() => Handler.HandleAsync(new(Guid.Empty, "Phone", "", 100, "INR", true), default));
    [Fact]
    public async Task InvalidPriceDoesNotMutate()
    {
        var p = Sample();
        Repo.GetByIdAsync(p.Id, default).Returns(p);
        await Assert.ThrowsAnyAsync<DomainException>(() => Handler.HandleAsync(new(p.Id, "Changed", "", -1, "INR", true), default));
        Assert.Equal("Phone", p.Name);
        await Uow.DidNotReceive().SaveChangesAsync(default);
    }
    [Fact]
    public async Task CancellationHonored() => await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler.HandleAsync(new(Guid.NewGuid(), "Phone", "", 100, "INR", true), new CancellationToken(true)));
}
