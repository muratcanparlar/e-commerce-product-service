using Ecommerce.ProductService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; set; }
    DbSet<Category> Categories { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

