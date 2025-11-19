using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using Ecommerce.ProductService.Application.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Application.Products.Queries.GetProducts;
public class GetProductsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetProductsQuery, IQueryable<ProductResponse>>
{
    public async Task<IQueryable<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        // 1. DATABASE EXECUTION (Server-side)
        // Select all data, but project the Images column as a raw string.
        var rawProducts = await context.Products
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Description,
                x.ShortDescription,
                x.Price,
                x.Sizes,
                x.Colors,
                RawImages = x.Images, // This is the raw JSON string from the database
                x.CreatedBy,
                x.CreatedDate
            })
            .ToListAsync(cancellationToken); // <-- Query executes here, data is loaded into memory.

        // 2. CLIENT-SIDE EXECUTION (In-memory C#)
        // Iterate over the loaded data and perform the deserialization.
        var products = rawProducts.Select(x => new ProductResponse
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            ShortDescription = x.ShortDescription,
            Price = x.Price,
            Sizes = x.Sizes,
            Colors = x.Colors,
            // C# method (JsonSerializer) is safe to call now
            Images = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(x.RawImages),
            CreatedBy = x.CreatedBy,
            CreatedDate = x.CreatedDate
        }); // Note: This is now an IEnumerable<T>

        // Return as IQueryable<T> if the handler signature requires it
        return products.AsQueryable();
    }
}
