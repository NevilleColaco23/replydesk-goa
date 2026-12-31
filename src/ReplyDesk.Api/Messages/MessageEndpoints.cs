using System.ComponentModel.DataAnnotations;
using ReplyDesk.Api.Data;

namespace ReplyDesk.Api.Messages;

public sealed record SendMessageRequest(
    [property: Required, StringLength(100)] string GuestName,
    [property: Required, StringLength(2000)] string Text);

public static class MessageEndpoints
{
    private const int MaxPageSize = 100;

    public static void MapMessageEndpoints(this IEndpointRouteBuilder app)
    {
        var messages = app.MapGroup("/api/businesses/{businessId}/messages");

        messages.MapPost("/", async (
            string businessId,
            SendMessageRequest request,
            ReplyDeskStore store,
            TimeProvider clock,
            CancellationToken cancellationToken) =>
        {
            if (await store.FindBusinessAsync(businessId, cancellationToken) is null)
            {
                return Results.NotFound();
            }

            var message = new GuestMessage(
                Guid.CreateVersion7().ToString(),
                businessId,
                request.GuestName.Trim(),
                request.Text.Trim(),
                MessageStatus.New,
                clock.GetUtcNow().UtcDateTime);

            await store.AddMessageAsync(message, cancellationToken);
            return Results.Created($"/api/businesses/{businessId}/messages/{message.Id}", message);
        });

        messages.MapGet("/", async (
            string businessId,
            MessageStatus? status,
            int? limit,
            ReplyDeskStore store,
            CancellationToken cancellationToken) =>
        {
            if (await store.FindBusinessAsync(businessId, cancellationToken) is null)
            {
                return Results.NotFound();
            }

            var pageSize = Math.Clamp(limit ?? 50, 1, MaxPageSize);
            return Results.Ok(await store.ListMessagesAsync(businessId, status, pageSize, cancellationToken));
        });

        messages.MapGet("/{messageId}", async (
            string businessId,
            string messageId,
            ReplyDeskStore store,
            CancellationToken cancellationToken) =>
            await store.FindMessageAsync(businessId, messageId, cancellationToken) is { } message
                ? Results.Ok(message)
                : Results.NotFound());
    }
}
