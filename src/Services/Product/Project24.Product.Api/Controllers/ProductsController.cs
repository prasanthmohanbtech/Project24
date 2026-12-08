using Microsoft.AspNetCore.Mvc;

namespace Project24.Product.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(new
        {
            Service = "Project24.Product.Api",
            Message = "Product microservice is running"
        });
    }
}
