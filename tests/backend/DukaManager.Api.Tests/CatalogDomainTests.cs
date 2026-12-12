using DukaManager.Api.Domain.Businesses;
using DukaManager.Api.Domain.Catalog;

namespace DukaManager.Api.Tests;

public sealed class CatalogDomainTests
{
    [Fact]
    public void Business_creation_normalizes_currency_and_names()
    {
        var business = Business.Create("  Devas Retail Ltd ", " Main Shop ", "Africa/Nairobi", "kes");
        Assert.Equal("Devas Retail Ltd", business.LegalName);
        Assert.Equal("Main Shop", business.DisplayName);
        Assert.Equal("KES", business.CurrencyCode);
        Assert.Equal("active", business.Status);
    }

    [Fact]
    public void Shop_location_requires_business_scope()
    {
        Assert.Throws<ArgumentException>(() => ShopLocation.Create(Guid.Empty, "Main"));
    }

    [Fact]
    public void Category_requires_nonempty_name()
    {
        Assert.Throws<ArgumentException>(() => Category.Create(Guid.NewGuid(), "  "));
    }

    [Fact]
    public void Product_requires_business_and_base_unit()
    {
        Assert.Throws<ArgumentException>(() => Product.Create(Guid.Empty, "SKU-1", "Tea", Guid.NewGuid()));
        Assert.Throws<ArgumentException>(() => Product.Create(Guid.NewGuid(), "SKU-1", "Tea", Guid.Empty));
    }

    [Fact]
    public void Product_rejects_expiry_tracking_without_batch_tracking()
    {
        Assert.Throws<ArgumentException>(() =>
            Product.Create(Guid.NewGuid(), "SKU-1", "Tea", Guid.NewGuid(), trackExpiry: true));
    }

    [Fact]
    public void Product_accepts_batch_and_expiry_tracking_together()
    {
        var product = Product.Create(
            Guid.NewGuid(), "SKU-1", "Tea", Guid.NewGuid(), trackBatch: true, trackExpiry: true);
        Assert.True(product.TrackBatch);
        Assert.True(product.TrackExpiry);
    }

    [Fact]
    public void Product_rejects_negative_reorder_level()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Product.Create(Guid.NewGuid(), "SKU-1", "Tea", Guid.NewGuid(), reorderLevel: -1));
    }

    [Fact]
    public void Unit_code_is_normalized()
    {
        var unit = UnitOfMeasure.Create(" ea ", "Each", "COUNT");
        Assert.Equal("EA", unit.Code);
        Assert.Equal("count", unit.Dimension);
    }
}
