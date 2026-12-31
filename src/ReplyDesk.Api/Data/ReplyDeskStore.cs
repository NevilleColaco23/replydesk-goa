using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using ReplyDesk.Api.Businesses;
using ReplyDesk.Api.Messages;

namespace ReplyDesk.Api.Data;

/// <summary>All MongoDB access. Message queries always filter by business.</summary>
public sealed class ReplyDeskStore
{
    private readonly IMongoDatabase _database;
    private readonly IMongoCollection<Business> _businesses;
    private readonly IMongoCollection<GuestMessage> _messages;

    static ReplyDeskStore()
    {
        ConventionRegistry.Register(
            "ReplyDesk",
            new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new EnumRepresentationConvention(BsonType.String)
            },
            type => type.Namespace?.StartsWith("ReplyDesk", StringComparison.Ordinal) == true);
    }

    public ReplyDeskStore(IMongoDatabase database)
    {
        _database = database;
        _businesses = database.GetCollection<Business>("businesses");
        _messages = database.GetCollection<GuestMessage>("messages");
    }

    /// <summary>Creates the index and the demo guesthouse. Safe to run on every start.</summary>
    public async Task InitialiseAsync(CancellationToken cancellationToken)
    {
        await _messages.Indexes.CreateOneAsync(
            new CreateIndexModel<GuestMessage>(
                Builders<GuestMessage>.IndexKeys
                    .Ascending(m => m.BusinessId)
                    .Descending(m => m.ReceivedAt)),
            cancellationToken: cancellationToken);

        await _businesses.ReplaceOneAsync(
            b => b.Id == SampleGuesthouse.Id,
            SampleGuesthouse.Create(),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public Task PingAsync(CancellationToken cancellationToken) =>
        _database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken);

    public async Task<Business?> FindBusinessAsync(string id, CancellationToken cancellationToken) =>
        await _businesses.Find(b => b.Id == id).FirstOrDefaultAsync(cancellationToken);

    public Task AddMessageAsync(GuestMessage message, CancellationToken cancellationToken) =>
        _messages.InsertOneAsync(message, cancellationToken: cancellationToken);

    public async Task<GuestMessage?> FindMessageAsync(
        string businessId, string messageId, CancellationToken cancellationToken) =>
        await _messages
            .Find(m => m.BusinessId == businessId && m.Id == messageId)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<GuestMessage>> ListMessagesAsync(
        string businessId, MessageStatus? status, int limit, CancellationToken cancellationToken)
    {
        var filter = Builders<GuestMessage>.Filter.Eq(m => m.BusinessId, businessId);
        if (status is not null)
        {
            filter &= Builders<GuestMessage>.Filter.Eq(m => m.Status, status.Value);
        }

        return _messages.Find(filter)
            .SortByDescending(m => m.ReceivedAt)
            .Limit(limit)
            .ToListAsync(cancellationToken);
    }
}
