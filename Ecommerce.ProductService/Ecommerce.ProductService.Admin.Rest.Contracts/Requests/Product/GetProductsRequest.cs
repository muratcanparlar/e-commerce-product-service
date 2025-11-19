namespace Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;

public class GetProductsRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
