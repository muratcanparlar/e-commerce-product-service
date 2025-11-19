using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Category;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.ProductService.Admin.Rest.Controllers;
[Route("[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
        _logger.LogInformation("Fetching categories");
        return Ok();
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateCategoryRequest request)
    {
        _logger.LogInformation("Inserted new category");
        return Ok();
    }
}
