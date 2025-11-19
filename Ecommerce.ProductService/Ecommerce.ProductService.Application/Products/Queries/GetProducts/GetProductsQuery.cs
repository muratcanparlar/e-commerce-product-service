using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using MediatR;


namespace Ecommerce.ProductService.Application.Products.Queries.GetProducts;
public record GetProductsQuery() : IRequest<IQueryable<ProductResponse>>;
