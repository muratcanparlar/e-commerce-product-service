using System.ComponentModel.DataAnnotations;

namespace Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;
public class CreateProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; }

    [Required]
    public List<string> Sizes { get; set; } = new();

    [Required]
    public List<string> Colors { get; set; } = new();

    [Required]
    public Dictionary<string, string> Images { get; set; }

    [Required]
    public string CategorySlug { get; set; } = string.Empty;
}
