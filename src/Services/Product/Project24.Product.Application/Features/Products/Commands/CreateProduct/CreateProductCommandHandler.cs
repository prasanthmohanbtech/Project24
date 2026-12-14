using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Mappings;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Application.Features.Products.Commands.CreateProduct;
public sealed class CreateProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> HandleAsync(CreateProductCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        var product = new ProductEntity(request.Name, request.Description, request.Sku, new Money(request.Amount, request.Currency));
        if (await repository.ExistsBySkuAsync(product.Sku, cancellationToken)) throw new DuplicateSkuException(product.Sku);
        await repository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}
