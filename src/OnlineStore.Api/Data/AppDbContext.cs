using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Features.Auth;
using OnlineStore.Api.Features.Categories;
using OnlineStore.Api.Features.Products;
using OnlineStore.Api.Features.Warehouses;

namespace OnlineStore.Api.Data;

/// <summary>
/// Контекст бази даних застосунку.
/// Identity-таблиці живуть у тому самому контексті, що й каталог.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    /// <summary>Test-infra table for Respawn reset checks (issue #6).</summary>
    public DbSet<IntegrationResetProbe> IntegrationResetProbes => Set<IntegrationResetProbe>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Підхоплює всі класи IEntityTypeConfiguration<T> з цієї збірки.
        // Конфігурацію сутності тримайте поруч із фічею: Features/<Name>/<Entity>Configuration.cs
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
