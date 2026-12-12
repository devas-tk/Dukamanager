using DukaManager.Api.Domain.Businesses;
using DukaManager.Api.Domain.Catalog;
using DukaManager.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DukaManager.Api.Tests;

public sealed class CatalogModelTests
{
    private static DukaManagerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DukaManagerDbContext>()
            .UseNpgsql("Host=localhost;Database=dukamanager_model_test;Username=unused;Password=unused")
            .Options;
        return new DukaManagerDbContext(options);
    }

    [Fact]
    public void Product_category_relationship_includes_business_scope_and_is_optional()
    {
        using var context = CreateContext();
        var product = context.Model.FindEntityType(typeof(Product));
        Assert.NotNull(product);

        var categoryForeignKey = Assert.Single(product!.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Category));

        Assert.Equal(
            new[] { nameof(Product.BusinessId), nameof(Product.CategoryId) },
            categoryForeignKey.Properties.Select(property => property.Name));
        Assert.False(categoryForeignKey.IsRequired);
    }

    [Fact]
    public void Category_parent_relationship_includes_business_scope()
    {
        using var context = CreateContext();
        var category = context.Model.FindEntityType(typeof(Category));
        Assert.NotNull(category);

        var parentForeignKey = Assert.Single(category!.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Category));

        Assert.Equal(
            new[] { nameof(Category.BusinessId), nameof(Category.ParentCategoryId) },
            parentForeignKey.Properties.Select(property => property.Name));
    }

    [Fact]
    public void Product_sku_and_barcode_indexes_are_business_scoped()
    {
        using var context = CreateContext();
        var product = context.Model.FindEntityType(typeof(Product));
        Assert.NotNull(product);

        Assert.Contains(product!.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(Product.BusinessId), nameof(Product.Sku) }));

        Assert.Contains(product.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(Product.BusinessId), nameof(Product.Barcode) }) &&
            index.GetFilter() is not null);
    }

    [Fact]
    public void Shop_location_has_business_scoped_alternate_key()
    {
        using var context = CreateContext();
        var location = context.Model.FindEntityType(typeof(ShopLocation));
        Assert.NotNull(location);

        Assert.Contains(location!.GetKeys(), key =>
            key.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(ShopLocation.BusinessId), nameof(ShopLocation.Id) }));
    }

    [Fact]
    public void Product_has_expiry_requires_batch_check_constraint()
    {
        using var context = CreateContext();
        var designModel = context.GetService<IDesignTimeModel>().Model;
        var product = designModel.FindEntityType(typeof(Product));
        Assert.NotNull(product);

        var constraints = product!.GetCheckConstraints();
        Assert.Contains(constraints, constraint =>
            constraint.Name == "ck_products_expiry_requires_batch");
    }
}
