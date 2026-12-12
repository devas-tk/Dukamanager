namespace DukaManager.Api.Domain.Businesses;

public sealed class ShopLocation
{
    private ShopLocation() { }

    public Guid Id { get; private set; }
    public Guid BusinessId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? AddressText { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ShopLocation Create(Guid businessId, string name, string? addressText = null, string? phone = null)
    {
        if (businessId == Guid.Empty) throw new ArgumentException("Business ID is required.", nameof(businessId));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name.Trim().Length > 160) throw new ArgumentOutOfRangeException(nameof(name));
        if (addressText?.Length > 500) throw new ArgumentOutOfRangeException(nameof(addressText));
        if (phone?.Length > 32) throw new ArgumentOutOfRangeException(nameof(phone));

        var now = DateTimeOffset.UtcNow;
        return new ShopLocation
        {
            Id = Guid.NewGuid(), BusinessId = businessId, Name = name.Trim(),
            AddressText = string.IsNullOrWhiteSpace(addressText) ? null : addressText.Trim(),
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            IsActive = true, CreatedAt = now, UpdatedAt = now
        };
    }
}
