using OnlineStore.Api.Features.Categories;

namespace OnlineStore.Api.Tests.Features.Categories;

public sealed class CategoryTreeBuilderTests
{
    [Fact]
    public void Build_EmptyList_ReturnsEmpty()
    {
        var tree = CategoryTreeBuilder.Build([]);

        Assert.Empty(tree);
    }

    [Fact]
    public void Build_MultipleRoots_ReturnsEachRoot()
    {
        var electronics = Item("Electronics");
        var books = Item("Books");

        var tree = CategoryTreeBuilder.Build([electronics, books]);

        Assert.Equal(2, tree.Count);
        Assert.Equal(["Books", "Electronics"], tree.Select(node => node.Name));
        Assert.All(tree, node => Assert.Empty(node.Children));
    }

    [Fact]
    public void Build_ThreeLevels_ReturnsNestedChildren()
    {
        var electronics = Item("Electronics");
        var phones = Item("Phones", electronics.Id);
        var android = Item("Android", phones.Id);

        var tree = CategoryTreeBuilder.Build([android, electronics, phones]);

        var root = Assert.Single(tree);
        Assert.Equal(electronics.Id, root.Id);
        var phonesNode = Assert.Single(root.Children);
        Assert.Equal(phones.Id, phonesNode.Id);
        var androidNode = Assert.Single(phonesNode.Children);
        Assert.Equal(android.Id, androidNode.Id);
        Assert.Empty(androidNode.Children);
    }

    [Fact]
    public void Build_SortsChildrenByName()
    {
        var root = Item("Root");
        var zeta = Item("Zeta", root.Id);
        var alpha = Item("Alpha", root.Id);
        var mu = Item("Mu", root.Id);

        var tree = CategoryTreeBuilder.Build([root, zeta, alpha, mu]);

        var children = Assert.Single(tree).Children;
        Assert.Equal(["Alpha", "Mu", "Zeta"], children.Select(node => node.Name));
    }

    private static CategoryTreeItem Item(string name, Guid? parentId = null) =>
        new(Guid.NewGuid(), parentId, name, name.ToLowerInvariant());
}
