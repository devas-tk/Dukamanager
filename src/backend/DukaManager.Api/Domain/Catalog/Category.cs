namespace DukaManager.Api.Domain.Catalog;

public sealed class Category
{
    private Category() { }

    public Guid Id { get; private set; }
    public Guid BusinessId { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Category Create(Guid businessId, string name, Guid? parentCategoryId = null)
    {
        if (businessId == Guid.Empty) throw new ArgumentException("Business ID is required.", nameof(businessId));
        if (parentCategoryId == Guid.Empty)
            throw new ArgumentException("Parent category ID cannot be an empty UUID.", nameof(parentCategoryId));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name.Trim().Length > 120) throw new ArgumentOutOfRangeException(nameof(name));

        var now = DateTimeOffset.UtcNow;
        return new Category
        {
            Id = Guid.NewGuid(), BusinessId = businessId, ParentCategoryId = parentCategoryId,
            Name = name.Trim(), IsActive = true, CreatedAt = now, UpdatedAt = now
        };
    }
}
