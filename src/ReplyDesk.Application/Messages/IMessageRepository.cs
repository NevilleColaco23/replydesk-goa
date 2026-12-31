using ReplyDesk.Domain;

namespace ReplyDesk.Application.Messages;

public interface IMessageRepository
{
    Task AddAsync(GuestMessage message, CancellationToken cancellationToken);
    Task<GuestMessage?> FindAsync(string businessId, Guid messageId, CancellationToken cancellationToken);
    Task<IReadOnlyList<GuestMessage>> ListAsync(
        string businessId, MessageStatus? status, int limit, CancellationToken cancellationToken);
}
