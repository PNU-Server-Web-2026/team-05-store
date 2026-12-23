namespace OnlineStore.Api.Features.Categories;

/// <summary>
/// Сутність категорії товарів у PostgreSQL.
/// Унікальний індекс Slug — задача #29. Дерево через ParentId — задача #43.
/// </summary>
public class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid? ParentId { get; set; }

    public Category? Parent { get; set; }

    public List<Category> Children { get; set; } = [];
}
