using System.Text.Json;

namespace Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;
public static class ProductMapping
{
    public static Domain.Entities.Product ToDomainEntity(this CreateProductRequest request)
    {
        return new Domain.Entities.Product
        {
            Name = request.Name,
            Description = request.Description,
            ShortDescription = request.ShortDescription,
            Price = request.Price,
            Sizes = request.Sizes.ToArray(), // Convert List<string> to string[]  
            Colors = request.Colors.ToArray(), // Convert List<string> to string[]  
            Images = JsonSerializer.Serialize(request.Images), // Convert List<string> to string[]  
            CategorySlug = request.CategorySlug,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "system" // This should ideally come from the authenticated user context

        };
    }
}
