namespace ReplyDesk.Domain;

public sealed class RoomType
{
    private readonly List<SeasonRate> _rates = [];

    private RoomType() { }

    public RoomType(string code, string name, int maxGuests, IEnumerable<SeasonRate> rates)
    {
        Code = code;
        Name = name;
        MaxGuests = maxGuests;
        _rates.AddRange(rates);
    }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int MaxGuests { get; private set; }

    /// <summary>One price per night for each season. Prices always come from here, never from the AI.</summary>
    public IReadOnlyList<SeasonRate> Rates => _rates;
}

public sealed record SeasonRate(Season Season, decimal PricePerNight);

public enum Season
{
    Regular,
    Peak,
    Monsoon
}
