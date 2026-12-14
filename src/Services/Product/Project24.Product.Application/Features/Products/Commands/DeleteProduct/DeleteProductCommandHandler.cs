using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Mappings;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Application.Features.Products.Commands.DeleteProduct;
public sealed class DeleteProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteProductCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (request.ProductId == Guid.Empty) throw new RequestValidationException("Product ID is required.");
        var product = await repository.GetByIdAsync(request.ProductId, cancellationToken) ?? throw new ProductNotFoundException(request.ProductId);
        repository.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
