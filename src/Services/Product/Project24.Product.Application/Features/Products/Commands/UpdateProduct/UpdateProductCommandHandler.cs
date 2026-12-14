using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Mappings;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Application.Features.Products.Commands.UpdateProduct;
public sealed class UpdateProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork) : ICommandHandler<UpdateProductCommand, bool>
{
    public async Task<bool> HandleAsync(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (request.ProductId == Guid.Empty) throw new RequestValidationException("Product ID is required.");
        var product = await repository.GetByIdAsync(request.ProductId, cancellationToken) ?? throw new ProductNotFoundException(request.ProductId);
        var validated = new ProductEntity(request.Name, request.Description, product.Sku, new Money(request.Amount, request.Currency));
        product.UpdateDetails(validated.Name, validated.Description);
        product.ChangePrice(validated.Price);
        if (request.IsActive) product.Activate(); else product.Deactivate();
        repository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
