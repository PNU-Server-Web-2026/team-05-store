using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Common;
using OnlineStore.Api.Data;

namespace OnlineStore.Api.Features.Categories;

public sealed class CategoryService(AppDbContext db) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(category => category.Id)
            .Select(category => new CategoryResponse(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.ParentId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryTreeNode>> GetTreeAsync(CancellationToken cancellationToken)
    {
        // Один запит: плоский список. Include(Children) дав би лише один рівень, lazy loading — N+1.
        var flat = await db.Categories
            .AsNoTracking()
            .Select(category => new CategoryTreeItem(
                category.Id,
                category.ParentId,
                category.Name,
                category.Slug))
            .ToListAsync(cancellationToken);

        return CategoryTreeBuilder.Build(flat);
    }

    public async Task<CategoryResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Categories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryResponse(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.ParentId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        await EnsureParentExistsAsync(request.ParentId, cancellationToken);

        var entity = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            ParentId = request.ParentId
        };

        db.Categories.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(entity);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Categories
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        await EnsureValidParentAsync(id, request.ParentId, cancellationToken);

        entity.Name = request.Name;
        entity.Slug = request.Slug;
        entity.Description = request.Description;
        entity.ParentId = request.ParentId;

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.Categories
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var hasChildren = await db.Categories
            .AnyAsync(category => category.ParentId == id, cancellationToken);
        if (hasChildren)
        {
            throw new ConflictException("Cannot delete a category that has child categories.");
        }

        // IgnoreQueryFilters: після #38 global filter сховає неактивні товари, але FK у БД їх бачить.
        var hasProducts = await db.Products
            .IgnoreQueryFilters()
            .AnyAsync(product => product.CategoryId == id, cancellationToken);
        if (hasProducts)
        {
            throw new ConflictException("Cannot delete a category that has products.");
        }

        db.Categories.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureValidParentAsync(Guid id, Guid? parentId, CancellationToken cancellationToken)
    {
        if (parentId is null)
        {
            return;
        }

        if (parentId == id)
        {
            throw new RequestValidationException("parentId", "Category cannot be its own parent.");
        }

        await EnsureParentExistsAsync(parentId, cancellationToken);
        await EnsureNoCycleAsync(id, parentId.Value, cancellationToken);
    }

    private async Task EnsureParentExistsAsync(Guid? parentId, CancellationToken cancellationToken)
    {
        if (parentId is null)
        {
            return;
        }

        var exists = await db.Categories
            .AnyAsync(category => category.Id == parentId, cancellationToken);
        if (!exists)
        {
            throw new RequestValidationException("parentId", "Parent category was not found.");
        }
    }

    private async Task EnsureNoCycleAsync(Guid id, Guid parentId, CancellationToken cancellationToken)
    {
        // Один запит: мапа Id → ParentId, далі підйом від нового батька до кореня.
        var parents = await db.Categories
            .AsNoTracking()
            .Select(category => new { category.Id, category.ParentId })
            .ToDictionaryAsync(category => category.Id, category => category.ParentId, cancellationToken);

        var current = (Guid?)parentId;
        var visited = new HashSet<Guid>();
        while (current is not null)
        {
            if (current == id)
            {
                throw new RequestValidationException(
                    "parentId",
                    "Category cannot become a descendant of itself.");
            }

            if (!visited.Add(current.Value))
            {
                break;
            }

            if (!parents.TryGetValue(current.Value, out current))
            {
                break;
            }
        }
    }

    private static CategoryResponse ToResponse(Category entity) =>
        new(entity.Id, entity.Name, entity.Slug, entity.Description, entity.ParentId);
}
