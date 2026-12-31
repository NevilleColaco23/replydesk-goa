using Microsoft.EntityFrameworkCore;
using ReplyDesk.Application.Messages;
using ReplyDesk.Domain;

namespace ReplyDesk.Infrastructure.Persistence;

/// <summary>Every query filters by business, so one guesthouse can never read another's messages.</summary>
internal sealed class MessageRepository(ReplyDeskDbContext db) : IMessageRepository
{
    public async Task AddAsync(GuestMessage message, CancellationToken cancellationToken)
    {
        db.Messages.Add(message);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<GuestMessage?> FindAsync(string businessId, Guid messageId, CancellationToken cancellationToken) =>
        db.Messages.AsNoTracking()
            .FirstOrDefaultAsync(m => m.BusinessId == businessId && m.Id == messageId, cancellationToken);

    public Task<GuestMessage?> FindForUpdateAsync(
        string businessId, Guid messageId, CancellationToken cancellationToken) =>
        db.Messages.FirstOrDefaultAsync(m => m.BusinessId == businessId && m.Id == messageId, cancellationToken);

    public async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<GuestMessage>> ListAsync(
        string businessId, MessageStatus? status, int limit, CancellationToken cancellationToken)
    {
        var query = db.Messages.AsNoTracking().Where(m => m.BusinessId == businessId);
        if (status is not null)
        {
            query = query.Where(m => m.Status == status);
        }

        return await query.OrderByDescending(m => m.ReceivedAt).Take(limit).ToListAsync(cancellationToken);
    }
}
