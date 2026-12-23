using System.Net;
using System.Net.Http.Json;
using OnlineStore.Api.Features.Categories;
using OnlineStore.Api.Features.Products;
using OnlineStore.Api.Tests.Common;
using OnlineStore.Api.Tests.Infrastructure;

namespace OnlineStore.Api.Tests.Features.Categories;

public sealed class CategoriesTreeApiTests(ApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetTree_ReturnsNestedThreeLevelStructure()
    {
        var electronics = await CreateAsync("Electronics", "electronics");
        var phones = await CreateAsync("Phones", "phones", electronics.Id);
        var android = await CreateAsync("Android", "android", phones.Id);

        var response = await Client.GetAsync("/api/categories/tree");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tree = await response.Content.ReadFromJsonAsync<List<CategoryTreeNode>>();
        Assert.NotNull(tree);
        var root = Assert.Single(tree);
        Assert.Equal(electronics.Id, root.Id);
        var phonesNode = Assert.Single(root.Children);
        Assert.Equal(phones.Id, phonesNode.Id);
        var androidNode = Assert.Single(phonesNode.Children);
        Assert.Equal(android.Id, androidNode.Id);
        Assert.Empty(androidNode.Children);
    }

    [Fact]
    public async Task Post_WhenParentDoesNotExist_ReturnsValidationProblemForParentId()
    {
        var request = NewRequest("Orphan", "orphan") with { ParentId = Guid.NewGuid() };

        var response = await Client.PostAsJsonAsync("/api/categories", request);

        await ValidationProblemAssert.AssertHasFieldErrorAsync(response, "parentId");
    }

    [Fact]
    public async Task Put_WhenCategoryIsItsOwnParent_ReturnsValidationProblemForParentId()
    {
        var created = await CreateAsync("Self", "self");
        var request = new UpdateCategoryRequest
        {
            Name = created.Name,
            Slug = created.Slug,
            Description = created.Description,
            ParentId = created.Id
        };

        var response = await Client.PutAsJsonAsync($"/api/categories/{created.Id}", request);

        await ValidationProblemAssert.AssertHasFieldErrorAsync(response, "parentId");
    }

    [Fact]
    public async Task Put_WhenParentWouldCreateCycle_ReturnsValidationProblemForParentId()
    {
        var categoryA = await CreateAsync("A", "cat-a");
        var categoryB = await CreateAsync("B", "cat-b", categoryA.Id);
        var categoryC = await CreateAsync("C", "cat-c", categoryB.Id);

        var request = new UpdateCategoryRequest
        {
            Name = categoryA.Name,
            Slug = categoryA.Slug,
            Description = categoryA.Description,
            ParentId = categoryC.Id
        };

        var response = await Client.PutAsJsonAsync($"/api/categories/{categoryA.Id}", request);

        await ValidationProblemAssert.AssertHasFieldErrorAsync(response, "parentId");
    }

    [Fact]
    public async Task Delete_WhenCategoryHasChild_ReturnsConflict()
    {
        var parent = await CreateAsync("Parent", "parent");
        await CreateAsync("Child", "child", parent.Id);

        var response = await Client.DeleteAsync($"/api/categories/{parent.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenCategoryHasProduct_ReturnsConflict()
    {
        var category = await CreateAsync("With product", "with-product");
        await AddProductAsync(category.Id, isActive: true);

        var response = await Client.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenCategoryHasInactiveProduct_ReturnsConflict()
    {
        var category = await CreateAsync("With inactive", "with-inactive");
        await AddProductAsync(category.Id, isActive: false);

        var response = await Client.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Delete_LeafCategory_ReturnsNoContent()
    {
        var parent = await CreateAsync("Parent leaf", "parent-leaf");
        var leaf = await CreateAsync("Leaf", "leaf", parent.Id);

        var response = await Client.DeleteAsync($"/api/categories/{leaf.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var get = await Client.GetAsync($"/api/categories/{leaf.Id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    private async Task<CategoryResponse> CreateAsync(string name, string slug, Guid? parentId = null)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var response = await Client.PostAsJsonAsync(
            "/api/categories",
            NewRequest($"{name} {suffix}", $"{slug}-{suffix}") with { ParentId = parentId });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        Assert.NotNull(body);
        return body;
    }

    private async Task AddProductAsync(Guid categoryId, bool isActive)
    {
        await ExecuteDbContextAsync(async db =>
        {
            db.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = "Phone",
                Sku = $"SKU-{Guid.NewGuid():N}"[..12],
                Price = 10.00m,
                Description = "Test",
                IsActive = isActive,
                CategoryId = categoryId
            });
            await db.SaveChangesAsync();
        });
    }

    private static CreateCategoryRequest NewRequest(string name, string slug) =>
        new()
        {
            Name = name,
            Slug = slug,
            Description = "desc"
        };
}
