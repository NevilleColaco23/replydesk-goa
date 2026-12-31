using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using ReplyDesk.Api.Endpoints;
using ReplyDesk.Application.Messages;
using ReplyDesk.Infrastructure;
using ReplyDesk.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();
builder.Services.AddScoped<MessageService>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHealthChecks().AddDbContextCheck<ReplyDeskDbContext>("sql-server");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Kubernetes restarts the container if "live" fails, and stops sending it traffic if "ready" fails.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");

app.MapBusinessEndpoints();
app.MapMessageEndpoints();

// Off by default: several copies of the API must not update the tables at the same time.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.MigrateAndSeedAsync(app.Lifetime.ApplicationStopping);
}

app.Run();

public partial class Program;
