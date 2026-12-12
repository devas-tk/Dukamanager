namespace DukaManager.Api.Domain.Catalog;

/// <summary>Controlled reference unit maintained by the application.</summary>
public sealed class UnitOfMeasure
{
    private UnitOfMeasure() { }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Dimension { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public static UnitOfMeasure Create(string code, string name, string dimension)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(dimension);
        if (code.Trim().Length > 24) throw new ArgumentOutOfRangeException(nameof(code));
        if (name.Trim().Length > 80) throw new ArgumentOutOfRangeException(nameof(name));
        if (dimension.Trim().Length > 32) throw new ArgumentOutOfRangeException(nameof(dimension));

        return new UnitOfMeasure
        {
            Id = Guid.NewGuid(), Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(), Dimension = dimension.Trim().ToLowerInvariant(), IsActive = true
        };
    }
}
