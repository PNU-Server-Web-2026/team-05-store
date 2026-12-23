namespace OnlineStore.Api.Features.Categories;

/// <summary>
/// Вузол дерева категорій для GET /api/categories/tree.
/// </summary>
public sealed record CategoryTreeNode(
    Guid Id,
    string Name,
    string Slug,
    IReadOnlyList<CategoryTreeNode> Children);
