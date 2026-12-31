using ReplyDesk.Domain;

namespace ReplyDesk.Application.Messages;

public interface IMessageRepository
{
    Task AddAsync(GuestMessage message, CancellationToken cancellationToken);
    Task<GuestMessage?> FindAsync(string businessId, Guid messageId, CancellationToken cancellationToken);

    /// <summary>Finds a message whose changes can be saved with <see cref="TrySaveAsync"/>.</summary>
    Task<GuestMessage?> FindForUpdateAsync(string businessId, Guid messageId, CancellationToken cancellationToken);

    /// <summary>Saves the changes. Returns false if someone else changed the message first.</summary>
    Task<bool> TrySaveAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<GuestMessage>> ListAsync(
        string businessId, MessageStatus? status, int limit, CancellationToken cancellationToken);
}
