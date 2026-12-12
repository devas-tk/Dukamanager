using DukaManager.Api.Domain.Businesses;
using DukaManager.Api.Domain.Catalog;
using DukaManager.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DukaManager.Api.Tests;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DUKAMANAGER_TEST_POSTGRES")))
            Skip = "Set DUKAMANAGER_TEST_POSTGRES to run disposable PostgreSQL integration tests.";
    }
}

public sealed class CatalogPostgreSqlIntegrationTests
{
    [PostgreSqlFact]
    public async Task Catalog_schema_enforces_business_scope_and_unique_root_categories()
    {
        var connectionString = Environment.GetEnvironmentVariable("DUKAMANAGER_TEST_POSTGRES")
            ?? throw new InvalidOperationException("The PostgreSQL test connection string is required.");

        var connection = new NpgsqlConnectionStringBuilder(connectionString);
        Assert.Equal("dukamanager_test", connection.Database);

        var options = new DbContextOptionsBuilder<DukaManagerDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var context = new DukaManagerDbContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        var businessA = Business.Create("Business A Ltd", "Business A", "Africa/Nairobi");
        var businessB = Business.Create("Business B Ltd", "Business B", "Africa/Nairobi");
        var unit = UnitOfMeasure.Create("EA", "Each", "count");
        var categoryA = Category.Create(businessA.Id, "Beverages");

        context.AddRange(businessA, businessB, unit, categoryA);
        await context.SaveChangesAsync();

        var crossBusinessProduct = Product.Create(
            businessB.Id, "SKU-B1", "Foreign category product", unit.Id, categoryId: categoryA.Id);
        context.Products.Add(crossBusinessProduct);

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.ChangeTracker.Clear();

        context.Categories.Add(Category.Create(businessA.Id, "Beverages"));
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.ChangeTracker.Clear();

        var validProduct = Product.Create(
            businessA.Id, "SKU-A1", "Green tea", unit.Id, categoryId: categoryA.Id);
        context.Products.Add(validProduct);
        await context.SaveChangesAsync();

        Assert.Equal(1, await context.Products.CountAsync(product => product.BusinessId == businessA.Id));
        Assert.Equal(0, await context.Products.CountAsync(product => product.BusinessId == businessB.Id));
    }
}
