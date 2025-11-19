namespace Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
public class ProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ShortDescription { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string[] Sizes { get; set; } = Array.Empty<string>();
    public string[] Colors { get; set; } = Array.Empty<string>();
    public Dictionary<string, string> Images { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTime UpdatedDate { get; set; }
    public string UpdatedBy { get; set; }
    public string CategorySlug { get; set; }
}
