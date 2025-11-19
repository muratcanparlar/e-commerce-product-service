using Ecommerce.ProductService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.ProductService.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.ShortDescription)
          .HasMaxLength(300);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Sizes stored as comma-separated values, e.g. "XL,L,M"
        builder.Property(p => p.Sizes)
            .HasMaxLength(200)
            .IsUnicode(false)
            .HasComment("Comma-separated sizes, e.g. \"XL,L,M\"");

        // Colors stored as comma-separated values, e.g. "Red,Blue,Black"
        builder.Property(p => p.Colors)
            .HasMaxLength(200)
            .IsUnicode(false)
            .HasComment("Comma-separated colors, e.g. \"Red,Blue,Black\"");

        //Images as JSONB NOT NULL
        builder.Property(p => p.Images)
            .IsRequired()
            .HasColumnType("jsonb")
            .HasComment("JSON array/object of image references, e.g. [\"img1.jpg\",\"img2.jpg\"]");

        // categorySlug TEXT NOT NULL
        builder.Property(p => p.CategorySlug)
            .IsRequired()
            .HasColumnType("text")
            .HasComment("Category slug");
    }
}
