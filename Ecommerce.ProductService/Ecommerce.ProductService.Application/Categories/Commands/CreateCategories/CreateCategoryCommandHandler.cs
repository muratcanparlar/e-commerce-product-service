using Ecommerce.ProductService.Application.Abstractions.Persistence;
using MediatR;

namespace Ecommerce.ProductService.Application.Categories.Commands.CreateCategories;
public class CreateCategoryCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateCategoryCommand, int>
{
    public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Domain.Entities.Category
        {
            Name = request.CreateCategoryRequest.Name,
            Slug = request.CreateCategoryRequest.Slug
        };
        await context.Categories.AddAsync(category, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return category.Id;
    }
}

