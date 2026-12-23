namespace OnlineStore.Api.Features.Categories;

/// <summary>
/// Збирає вкладене дерево з плоского списку. Без залежності від DbContext — зручно для unit-тестів.
/// </summary>
public static class CategoryTreeBuilder
{
    public static IReadOnlyList<CategoryTreeNode> Build(IReadOnlyCollection<CategoryTreeItem> categories)
    {
        var ids = categories.Select(category => category.Id).ToHashSet();
        var childrenByParent = categories.ToLookup(category => category.ParentId);

        CategoryTreeNode BuildNode(CategoryTreeItem category, HashSet<Guid> ancestors)
        {
            if (!ancestors.Add(category.Id))
            {
                return new CategoryTreeNode(category.Id, category.Name, category.Slug, []);
            }

            var children = childrenByParent[category.Id]
                .OrderBy(child => child.Name, StringComparer.Ordinal)
                .ThenBy(child => child.Id)
                .Select(child => BuildNode(child, ancestors))
                .ToArray();

            ancestors.Remove(category.Id);
            return new CategoryTreeNode(category.Id, category.Name, category.Slug, children);
        }

        return categories
            .Where(category => category.ParentId is null || !ids.Contains(category.ParentId.Value))
            .OrderBy(category => category.Name, StringComparer.Ordinal)
            .ThenBy(category => category.Id)
            .Select(category => BuildNode(category, []))
            .ToArray();
    }
}
