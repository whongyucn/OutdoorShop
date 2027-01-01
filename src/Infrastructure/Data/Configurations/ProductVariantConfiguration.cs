using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ridgeline.ApplicationCore.Entities;

namespace Ridgeline.Infrastructure.Data.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");
        builder.HasKey(pv => pv.Id);
        builder.Property(pv => pv.Color).HasMaxLength(50).IsRequired();
        builder.Property(pv => pv.Size).HasMaxLength(50).IsRequired();
        builder.Property(pv => pv.Stock).IsRequired();
        builder.HasOne(pv => pv.Product).WithMany().HasForeignKey(pv => pv.ProductId);
    }
}
