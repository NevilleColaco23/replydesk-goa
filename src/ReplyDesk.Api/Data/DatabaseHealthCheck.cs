using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ReplyDesk.Api.Data;

public sealed class DatabaseHealthCheck(ReplyDeskStore store) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await store.PingAsync(cancellationToken);
        return HealthCheckResult.Healthy();
    }
}
