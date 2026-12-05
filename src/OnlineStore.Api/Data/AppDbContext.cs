using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Features.Categories;
using OnlineStore.Api.Features.Customers;
using OnlineStore.Api.Features.Products;
using OnlineStore.Api.Features.Warehouses;

namespace OnlineStore.Api.Data;

/// <summary>
/// Контекст бази даних застосунку.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Test-infra table for Respawn reset checks (issue #6).</summary>
    public DbSet<IntegrationResetProbe> IntegrationResetProbes => Set<IntegrationResetProbe>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Підхоплює всі класи IEntityTypeConfiguration<T> з цієї збірки.
        // Конфігурацію сутності тримайте поруч із фічею: Features/<Name>/<Entity>Configuration.cs
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}