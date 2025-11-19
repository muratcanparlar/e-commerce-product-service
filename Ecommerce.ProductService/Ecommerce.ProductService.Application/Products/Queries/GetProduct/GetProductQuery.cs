using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using MediatR;

namespace Ecommerce.ProductService.Application.Products.Queries.GetProduct;
public sealed record GetProductQuery(Guid productId) : IRequest<ProductResponse?>;
