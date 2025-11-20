using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using MediatR;

namespace Ecommerce.ProductService.Application.Categories.Queries.GetCategories;
public record GetCategoriesQuery : IRequest<IQueryable<CategoryResponse>>;
