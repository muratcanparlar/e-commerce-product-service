using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Category;
using Ecommerce.ProductService.Application.Categories.Commands.CreateCategories;
using Ecommerce.ProductService.Application.Categories.Queries.GetCategories;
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
    public async Task<IActionResult> GetCategories()
    {
        _logger.LogInformation("Fetching categories");
        var categories = await _mediator.Send(new GetCategoriesQuery());
        return Ok(categories);
    }

    [HttpGet("id")]
    public IActionResult GetCategory(int id)
    {
        _logger.LogInformation("Fetching categories");
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        _logger.LogInformation("Creating Category");

        var categoryId = await _mediator.Send(new CreateCategoryCommand(request));

        _logger.LogInformation("Category created");

        return CreatedAtAction(nameof(GetCategory), new { id = categoryId }, null);
    }
}
