namespace DukaManager.Api.Domain.Businesses;

public sealed class Business
{
    private Business() { }

    public Guid Id { get; private set; }
    public string LegalName { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string CurrencyCode { get; private set; } = "KES";
    public string TimeZone { get; private set; } = string.Empty;
    public string Status { get; private set; } = "active";
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Business Create(string legalName, string displayName, string timeZone, string currencyCode = "KES")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(timeZone);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (legalName.Trim().Length > 200) throw new ArgumentOutOfRangeException(nameof(legalName));
        if (displayName.Trim().Length > 200) throw new ArgumentOutOfRangeException(nameof(displayName));
        if (timeZone.Trim().Length > 64) throw new ArgumentOutOfRangeException(nameof(timeZone));
        if (currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain exactly three characters.", nameof(currencyCode));

        var now = DateTimeOffset.UtcNow;
        return new Business
        {
            Id = Guid.NewGuid(), LegalName = legalName.Trim(), DisplayName = displayName.Trim(),
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(), TimeZone = timeZone.Trim(),
            Status = "active", CreatedAt = now, UpdatedAt = now
        };
    }
}
