namespace OnlineStore.Api.Features.Categories;

/// <summary>
/// Плоский рядок категорії для збирання дерева в пам'яті.
/// </summary>
public sealed record CategoryTreeItem(Guid Id, Guid? ParentId, string Name, string Slug);
