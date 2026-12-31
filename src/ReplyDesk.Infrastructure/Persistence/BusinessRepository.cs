using Microsoft.EntityFrameworkCore;
using ReplyDesk.Application.Businesses;
using ReplyDesk.Domain;

namespace ReplyDesk.Infrastructure.Persistence;

internal sealed class BusinessRepository(ReplyDeskDbContext db) : IBusinessRepository
{
    public Task<Business?> FindAsync(string id, CancellationToken cancellationToken) =>
        db.Businesses.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        db.Businesses.AnyAsync(b => b.Id == id, cancellationToken);
}
