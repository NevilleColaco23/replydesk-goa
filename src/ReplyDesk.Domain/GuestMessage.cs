namespace ReplyDesk.Domain;

public sealed class GuestMessage
{
    private GuestMessage() { }

    public GuestMessage(string businessId, string guestName, string text, DateTimeOffset receivedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(businessId);
        ArgumentException.ThrowIfNullOrWhiteSpace(guestName);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        Id = Guid.CreateVersion7();
        BusinessId = businessId;
        GuestName = guestName.Trim();
        Text = text.Trim();
        Status = MessageStatus.New;
        ReceivedAt = receivedAt;
    }

    public Guid Id { get; private set; }

    /// <summary>Every message belongs to one business, so more guesthouses can be added later.</summary>
    public string BusinessId { get; private set; } = null!;
    public string GuestName { get; private set; } = null!;
    public string Text { get; private set; } = null!;
    public MessageStatus Status { get; private set; }
    public DateTimeOffset ReceivedAt { get; private set; }
}

public enum MessageStatus
{
    /// <summary>Received, no reply drafted yet.</summary>
    New,

    /// <summary>A draft is waiting for the owner.</summary>
    Drafted,

    /// <summary>The owner approved a reply and it was sent.</summary>
    Replied
}
