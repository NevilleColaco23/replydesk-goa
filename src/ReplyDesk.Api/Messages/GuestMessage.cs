namespace ReplyDesk.Api.Messages;

/// <param name="BusinessId">Every record belongs to one business, so more guesthouses can be added later.</param>
public sealed record GuestMessage(
    string Id,
    string BusinessId,
    string GuestName,
    string Text,
    MessageStatus Status,
    DateTime ReceivedAt);

public enum MessageStatus
{
    /// <summary>Received, no reply drafted yet.</summary>
    New,

    /// <summary>A draft is waiting for the owner.</summary>
    Drafted,

    /// <summary>The owner approved a reply and it was sent.</summary>
    Replied
}
