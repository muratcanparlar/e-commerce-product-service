using Ecommerce.ProductService.Admin.Rest.Contracts.Requests.Product;
using Ecommerce.ProductService.Application.Abstractions.Persistence;
using MediatR;

namespace Ecommerce.ProductService.Application.Products.Commands.CreateProduct;
public class CreateProductCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = ProductMapping.ToDomainEntity(request.CreateProductRequest);
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}
