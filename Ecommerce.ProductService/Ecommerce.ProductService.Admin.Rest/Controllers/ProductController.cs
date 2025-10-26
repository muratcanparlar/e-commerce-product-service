using Ecommerce.ProductService.Application.Abstractions.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Admin.Rest.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IApplicationDbContext _applicationDbContext;

    public ProductController(ILogger<ProductController> logger, IApplicationDbContext applicationDbContext)
    {
        _logger = logger;
        _applicationDbContext = applicationDbContext;
    }
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {

        _logger.LogInformation("Fetching products");
        var res = await _applicationDbContext.Products.ToListAsync();
        var products = new[] { new { Id = 1, Name = "Sample" } };
        return Ok(res);

    }

    [HttpPost]
    public IActionResult CreateProduct()
    {
        _logger.LogInformation("Added new product");
        return CreatedAtAction(nameof(GetProducts), null);
    }
}

