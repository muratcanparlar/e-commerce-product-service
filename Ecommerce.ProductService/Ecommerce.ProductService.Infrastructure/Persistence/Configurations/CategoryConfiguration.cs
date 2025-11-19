using Ecommerce.ProductService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.ProductService.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>

{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(c => c.Slug)
            .IsUnique()
            .HasDatabaseName("Category_slug_key");

        // Map FK from Products.CategorySlug -> Categories.Slug
        // Products table uses categorySlug text NOT NULL with FK referencing Categories(slug)
        builder.HasMany<Product>()
               .WithOne()
               .HasForeignKey(p => p.CategorySlug)
               .HasPrincipalKey(c => c.Slug)
               .OnDelete(DeleteBehavior.Restrict);

    }
}

