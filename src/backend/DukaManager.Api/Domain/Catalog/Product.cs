namespace DukaManager.Api.Domain.Catalog;

public sealed class Product
{
    private Product() { }

    public Guid Id { get; private set; }
    public Guid BusinessId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string? Barcode { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid BaseUnitId { get; private set; }
    public decimal ReorderLevel { get; private set; }
    public bool TrackBatch { get; private set; }
    public bool TrackExpiry { get; private set; }
    public bool IsActive { get; private set; }
    public long RowVersion { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Product Create(
        Guid businessId, string sku, string name, Guid baseUnitId, decimal reorderLevel = 0,
        Guid? categoryId = null, string? barcode = null, string? description = null,
        bool trackBatch = false, bool trackExpiry = false)
    {
        if (businessId == Guid.Empty) throw new ArgumentException("Business ID is required.", nameof(businessId));
        if (categoryId == Guid.Empty) throw new ArgumentException("Category ID cannot be empty.", nameof(categoryId));
        if (baseUnitId == Guid.Empty) throw new ArgumentException("Base unit ID is required.", nameof(baseUnitId));
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedSku = sku.Trim();
        var normalizedName = name.Trim();
        var normalizedBarcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
        if (normalizedSku.Length > 80) throw new ArgumentOutOfRangeException(nameof(sku));
        if (normalizedName.Length > 200) throw new ArgumentOutOfRangeException(nameof(name));
        if (normalizedBarcode?.Length > 128) throw new ArgumentOutOfRangeException(nameof(barcode));
        if (description?.Length > 4000) throw new ArgumentOutOfRangeException(nameof(description));
        if (reorderLevel < 0) throw new ArgumentOutOfRangeException(nameof(reorderLevel));
        if (trackExpiry && !trackBatch)
            throw new ArgumentException("Expiry tracking requires batch tracking.", nameof(trackExpiry));

        var now = DateTimeOffset.UtcNow;
        return new Product
        {
            Id = Guid.NewGuid(), BusinessId = businessId, CategoryId = categoryId,
            Sku = normalizedSku, Barcode = normalizedBarcode, Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            BaseUnitId = baseUnitId, ReorderLevel = reorderLevel, TrackBatch = trackBatch,
            TrackExpiry = trackExpiry, IsActive = true, RowVersion = 1, CreatedAt = now, UpdatedAt = now
        };
    }
}
