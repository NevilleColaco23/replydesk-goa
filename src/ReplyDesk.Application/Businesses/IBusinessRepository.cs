using ReplyDesk.Domain;

namespace ReplyDesk.Application.Businesses;

public interface IBusinessRepository
{
    Task<Business?> FindAsync(string id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);
}
