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

    /// <summary>The suggested reply. Kept after sending, so it can be compared with what the owner sent.</summary>
    public string? DraftText { get; private set; }

    /// <summary>The reply the owner approved.</summary>
    public string? ReplyText { get; private set; }
    public DateTimeOffset? RepliedAt { get; private set; }

    /// <summary>Adds a draft, or replaces the current one. Returns false if a reply was already sent.</summary>
    public bool SaveDraft(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (Status == MessageStatus.Replied)
        {
            return false;
        }

        DraftText = text.Trim();
        Status = MessageStatus.Drafted;
        return true;
    }

    /// <summary>Removes a draft the owner doesn't want. Returns false if no draft is waiting.</summary>
    public bool RejectDraft()
    {
        if (Status != MessageStatus.Drafted)
        {
            return false;
        }

        DraftText = null;
        Status = MessageStatus.New;
        return true;
    }

    /// <summary>
    /// Records the reply the owner approved, with any edits. Returns false if no draft is waiting,
    /// so a message can never be answered twice.
    /// </summary>
    public bool ApproveReply(string text, DateTimeOffset repliedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (Status != MessageStatus.Drafted)
        {
            return false;
        }

        ReplyText = text.Trim();
        RepliedAt = repliedAt;
        Status = MessageStatus.Replied;
        return true;
    }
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
