using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineStore.Api.Features.Categories;

namespace OnlineStore.Api.Features.Products;

/// <summary>
/// Конфігурація таблиці Products: довжини рядків, обов'язковість і точність ціни.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(product => product.Sku)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(product => product.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(product => product.Description)
            .HasMaxLength(4000);

        builder.Property(product => product.IsActive)
            .IsRequired();

        // Restrict: категорію з товарами не можна видалити (#43 / TZ §2.4 п. 9).
        // Поле поки nullable, доки #30 не зробить CategoryId обов'язковим у Product API.
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
