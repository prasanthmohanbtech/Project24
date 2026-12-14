
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductEntity = Project24.Product.Domain.Entities.Product;

namespace Project24.Product.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration
    : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(
        EntityTypeBuilder<ProductEntity> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .ValueGeneratedNever();

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(ProductEntity.MaxNameLength);

        builder.Property(product => product.Description)
            .IsRequired()
            .HasMaxLength(ProductEntity.MaxDescriptionLength);

        builder.Property(product => product.Sku)
            .IsRequired()
            .HasMaxLength(ProductEntity.MaxSkuLength);

        builder.HasIndex(product => product.Sku)
            .IsUnique();

        builder.HasIndex(product => product.Name);

        builder.Property(product => product.IsActive)
            .IsRequired();

        builder.Property(product => product.CreatedAtUtc)
            .IsRequired();

        builder.Property(product => product.UpdatedAtUtc)
            .IsRequired(false);

        builder.OwnsOne(product => product.Price, money =>
        {
            money.Property(price => price.Amount)
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(price => price.Currency)
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Navigation(product => product.Price)
            .IsRequired();
    }
}
