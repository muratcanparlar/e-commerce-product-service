using Ecommerce.ProductService.Application.Abstractions.Persistence;
using Ecommerce.ProductService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.ProductService.Infrastructure;

public class ProductServiceDbContext(DbContextOptions<ProductServiceDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<Product> Products { get; set; }

    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductServiceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}

