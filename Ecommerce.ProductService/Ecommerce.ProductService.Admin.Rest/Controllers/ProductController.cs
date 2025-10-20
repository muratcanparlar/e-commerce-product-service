using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.ProductService.Admin.Rest.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    public ProductController(ILogger<ProductController> logger)
    {
        _logger = logger;
    }
    [HttpGet]
    public IActionResult GetProducts()
    {
        _logger.LogInformation("Fetching products");
        var products = new[] { new { Id = 1, Name = "Sample" } };
        return Ok(products);
    }

    [HttpPost]
    public IActionResult CreateProduct()
    {
        _logger.LogInformation("Added new product");
        return CreatedAtAction(nameof(GetProducts), null);
    }
}

