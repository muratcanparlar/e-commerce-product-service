using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Category;
using MediatR;

namespace Ecommerce.ProductService.Application.Categories.Commands.CreateCategories;
public record CreateCategoryCommand(CreateCategoryRequest CreateCategoryRequest) : IRequest<int>;
