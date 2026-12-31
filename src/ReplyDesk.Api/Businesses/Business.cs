namespace ReplyDesk.Api.Businesses;

public sealed record Business(
    string Id,
    string Name,
    string Village,
    string Currency,
    IReadOnlyList<RoomType> Rooms);

/// <param name="Rates">One price per night for each season. Prices always come from here, never from the AI.</param>
public sealed record RoomType(string Code, string Name, int MaxGuests, IReadOnlyList<SeasonRate> Rates);

public sealed record SeasonRate(Season Season, decimal PricePerNight);

public enum Season
{
    Regular,
    Peak,
    Monsoon
}
