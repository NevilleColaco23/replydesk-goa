using ReplyDesk.Domain;

namespace ReplyDesk.Application.Messages;

/// <param name="Message">The changed message, or null if nothing was changed.</param>
public sealed record MessageUpdate(MessageUpdateResult Result, GuestMessage? Message = null);

public enum MessageUpdateResult
{
    Updated,
    NotFound,

    /// <summary>The message's status doesn't allow the change, or someone else changed it first.</summary>
    Conflict
}
