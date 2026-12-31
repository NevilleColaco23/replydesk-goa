namespace ReplyDesk.Domain;

public sealed class Business
{
    private readonly List<RoomType> _rooms = [];

    private Business() { }

    public Business(string id, string name, string village, string currency, IEnumerable<RoomType> rooms)
    {
        Id = id;
        Name = name;
        Village = village;
        Currency = currency;
        _rooms.AddRange(rooms);
    }

    /// <summary>A short readable id, such as "casa-mango".</summary>
    public string Id { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Village { get; private set; } = null!;
    public string Currency { get; private set; } = null!;
    public IReadOnlyList<RoomType> Rooms => _rooms;
}
