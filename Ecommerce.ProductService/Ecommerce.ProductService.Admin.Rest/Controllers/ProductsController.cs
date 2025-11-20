using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;
using Ecommerce.ProductService.Application.Products.Commands.CreateProduct;
using Ecommerce.ProductService.Application.Products.Queries.GetProduct;
using Ecommerce.ProductService.Application.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.ProductService.Admin.Rest.Controllers;

[Route("[controller]")]
[ApiController]
//[Authorize] // require authenticated user for all actions (Member or Admin)
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    private readonly IMediator _mediator;

    public ProductsController(ILogger<ProductsController> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {

        _logger.LogInformation("Fetching products");
        var res = await _mediator.Send(new GetProductsQuery());

        return Ok(res);

    }

    [HttpGet("id")]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        _logger.LogInformation("Fetching product by id");
        var res = await _mediator.Send(new GetProductQuery(id));

        if (res == null)
        {
            return NotFound();
        }
        return Ok(res);
    }


    [HttpPost]
    [Authorize(Roles = "Member")] // only users in the 'Admin' role can create products
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest createProductRequest)
    {
        _logger.LogInformation("Creating product");
        var productId = await _mediator.Send(new CreateProductCommand(createProductRequest));
        _logger.LogInformation("Product created");
        return CreatedAtAction(nameof(GetProduct), new { id = productId }, null);
    }

    [HttpGet("claims")]
    public IActionResult Claims() => Ok(User.Claims.Select(c => new { c.Type, c.Value }));
}
