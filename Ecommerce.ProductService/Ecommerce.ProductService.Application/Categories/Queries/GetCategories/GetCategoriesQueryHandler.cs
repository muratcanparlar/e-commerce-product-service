using Ecommerce.ProductService.Admin.Rest.Contracts.Responses;
using Ecommerce.ProductService.Application.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Application.Categories.Queries.GetCategories;
public class GetCategoriesQueryHandler(IApplicationDbContext context) : IRequestHandler<GetCategoriesQuery, IQueryable<CategoryResponse>>
{
    public async Task<IQueryable<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await context.Categories.ToListAsync(cancellationToken);

        return categories
            .Select(x => new CategoryResponse
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug
            })
            .AsQueryable();
    }
}
