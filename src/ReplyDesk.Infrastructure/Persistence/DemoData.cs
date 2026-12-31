using ReplyDesk.Domain;

namespace ReplyDesk.Infrastructure.Persistence;

/// <summary>A made-up guesthouse used by the demo. It is not a real business.</summary>
public static class DemoData
{
    public const string GuesthouseId = "casa-mango";

    public static Business CreateGuesthouse() => new(
        GuesthouseId,
        "Casa Mango Guesthouse (demo)",
        "Assagao",
        "INR",
        [
            new RoomType("double", "Double room", 2,
            [
                new SeasonRate(Season.Regular, 2800m),
                new SeasonRate(Season.Peak, 5200m),
                new SeasonRate(Season.Monsoon, 1800m)
            ]),
            new RoomType("family", "Family room", 4,
            [
                new SeasonRate(Season.Regular, 4200m),
                new SeasonRate(Season.Peak, 7500m),
                new SeasonRate(Season.Monsoon, 2900m)
            ])
        ]);
}
