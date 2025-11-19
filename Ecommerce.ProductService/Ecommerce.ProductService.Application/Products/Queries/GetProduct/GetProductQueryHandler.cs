using System.Text.Json;
using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using Ecommerce.ProductService.Application.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Application.Products.Queries.GetProduct;
public class GetProductQueryHandler(IApplicationDbContext context) : IRequestHandler<GetProductQuery, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(x => x.Id == request.productId, cancellationToken);

        if (product == null)
        {
            return null;
        }

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            ShortDescription = product.ShortDescription,
            Price = product.Price,
            Sizes = product.Sizes,
            Colors = product.Colors,
            Images = JsonSerializer.Deserialize<Dictionary<string, string>>(product.Images),
            CreatedBy = product.CreatedBy,
            CreatedDate = product.CreatedDate
        };
    }
}
