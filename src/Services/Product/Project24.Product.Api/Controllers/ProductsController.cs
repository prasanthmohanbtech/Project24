
using Microsoft.AspNetCore.Mvc;
using Project24.Product.Api.Contracts.Requests;
using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Application.Features.Products.Commands.CreateProduct;
using Project24.Product.Application.Features.Products.Commands.UpdateProduct;
using Project24.Product.Application.Features.Products.Commands.DeleteProduct;
using Project24.Product.Application.Features.Products.Queries.GetProduct;
using Project24.Product.Application.Features.Products.Queries.GetProducts;
using Project24.Product.Application.Features.Products.Queries.SearchProducts;

namespace Project24.Product.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public ProductsController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Sku,
            request.Amount,
            request.Currency);

        Guid productId = await _dispatcher.SendAsync(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = productId },
            new { id = productId });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetProduct(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);

        ProductDto? product =
            await _dispatcher.QueryAsync(
                query,
                cancellationToken);

        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>>
        GetProducts(
            CancellationToken cancellationToken,
            [FromQuery] int pageNumber =
                PaginationValidator.DefaultPageNumber,
            [FromQuery] int pageSize =
                PaginationValidator.DefaultPageSize)
    {
        var query = new GetProductsQuery(
            pageNumber,
            pageSize);

        var result = await _dispatcher.QueryAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProduct(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Amount,
            request.Currency,
            request.IsActive!.Value);

        await _dispatcher.SendAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProduct(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);

        await _dispatcher.SendAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<ProductDto>>>
        SearchProducts(
            [FromQuery] string keyword,
            CancellationToken cancellationToken,
            [FromQuery] int pageNumber =
                PaginationValidator.DefaultPageNumber,
            [FromQuery] int pageSize =
                PaginationValidator.DefaultPageSize)
    {
        var query = new SearchProductsQuery(
            keyword,
            pageNumber,
            pageSize);

        var result = await _dispatcher.QueryAsync(
            query,
            cancellationToken);

        return Ok(result);
    }
}
