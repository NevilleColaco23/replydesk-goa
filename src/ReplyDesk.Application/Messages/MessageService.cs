using ReplyDesk.Application.Businesses;
using ReplyDesk.Domain;

namespace ReplyDesk.Application.Messages;

/// <summary>What the app can do with guest messages. A null result means the business was not found.</summary>
public sealed class MessageService(
    IBusinessRepository businesses, IMessageRepository messages, TimeProvider clock)
{
    private const int DefaultLimit = 50;
    private const int MaxLimit = 100;

    public async Task<GuestMessage?> ReceiveAsync(
        string businessId, string guestName, string text, CancellationToken cancellationToken)
    {
        if (!await businesses.ExistsAsync(businessId, cancellationToken))
        {
            return null;
        }

        var message = new GuestMessage(businessId, guestName, text, clock.GetUtcNow());
        await messages.AddAsync(message, cancellationToken);
        return message;
    }

    public async Task<IReadOnlyList<GuestMessage>?> ListAsync(
        string businessId, MessageStatus? status, int? limit, CancellationToken cancellationToken) =>
        await businesses.ExistsAsync(businessId, cancellationToken)
            ? await messages.ListAsync(
                businessId, status, Math.Clamp(limit ?? DefaultLimit, 1, MaxLimit), cancellationToken)
            : null;

    public Task<GuestMessage?> FindAsync(
        string businessId, Guid messageId, CancellationToken cancellationToken) =>
        messages.FindAsync(businessId, messageId, cancellationToken);
}
