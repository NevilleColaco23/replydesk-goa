using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MongoDB.Driver;
using ReplyDesk.Api.Data;
using ReplyDesk.Api.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMongoClient>(services =>
{
    var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("MongoDb")
        ?? throw new InvalidOperationException("Set ConnectionStrings:MongoDb.");
    var settings = MongoClientSettings.FromConnectionString(connectionString);
    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
    return new MongoClient(settings);
});
builder.Services.AddSingleton(services => services.GetRequiredService<IMongoClient>()
    .GetDatabase(services.GetRequiredService<IConfiguration>()["Database:Name"] ?? "replydesk"));
builder.Services.AddSingleton<ReplyDeskStore>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("mongodb");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Kubernetes restarts the container if "live" fails, and stops sending it traffic if "ready" fails.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");

app.MapGet("/api/businesses/{businessId}", async (
    string businessId, ReplyDeskStore store, CancellationToken cancellationToken) =>
    await store.FindBusinessAsync(businessId, cancellationToken) is { } business
        ? Results.Ok(business)
        : Results.NotFound());
app.MapMessageEndpoints();

await app.Services.GetRequiredService<ReplyDeskStore>().InitialiseAsync(app.Lifetime.ApplicationStopping);
app.Run();

public partial class Program;
