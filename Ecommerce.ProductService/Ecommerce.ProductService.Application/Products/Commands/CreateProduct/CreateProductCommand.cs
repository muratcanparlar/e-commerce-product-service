using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;
using MediatR;

namespace Ecommerce.ProductService.Application.Products.Commands.CreateProduct;
public sealed record CreateProductCommand(CreateProductRequest CreateProductRequest) : IRequest<Guid>;

