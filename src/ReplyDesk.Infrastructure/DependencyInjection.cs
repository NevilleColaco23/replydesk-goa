using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReplyDesk.Application.Businesses;
using ReplyDesk.Application.Messages;
using ReplyDesk.Infrastructure.Persistence;

namespace ReplyDesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ReplyDeskDbContext>((provider, options) => options.UseSqlServer(
            provider.GetRequiredService<IConfiguration>().GetConnectionString("SqlServer")
                ?? throw new InvalidOperationException("Set ConnectionStrings:SqlServer."),
            sql => sql.EnableRetryOnFailure()));
        services.AddScoped<IBusinessRepository, BusinessRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        return services;
    }

    /// <summary>Updates the tables and adds the demo guesthouse. For local use and tests.</summary>
    public static async Task MigrateAndSeedAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ReplyDeskDbContext>();
        await db.Database.MigrateAsync(cancellationToken);

        if (!await db.Businesses.AnyAsync(b => b.Id == DemoData.GuesthouseId, cancellationToken))
        {
            db.Businesses.Add(DemoData.CreateGuesthouse());
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
