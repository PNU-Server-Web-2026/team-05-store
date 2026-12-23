namespace OnlineStore.Api.Features.Products;

/// <summary>
/// Сутність товару в PostgreSQL.
/// Унікальний Sku і check Price більше 0 — задача #29; SupplierId — #31.
/// CategoryId потрібен уже в #43, щоб не видалити категорію з товарами.
/// Повний API-зв'язок Category → Product — задача #30.
/// </summary>
public class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public Guid? CategoryId { get; set; }
}
