using System.ComponentModel.DataAnnotations;
using ReplyDesk.Application.Messages;
using ReplyDesk.Domain;

namespace ReplyDesk.Api.Endpoints;

public sealed record SendMessageRequest(
    [property: Required, StringLength(100)] string GuestName,
    [property: Required, StringLength(2000)] string Text);

public static class MessageEndpoints
{
    public static void MapMessageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/businesses/{businessId}/messages");

        group.MapPost("/", async (
            string businessId,
            SendMessageRequest request,
            MessageService messages,
            CancellationToken cancellationToken) =>
            await messages.ReceiveAsync(businessId, request.GuestName, request.Text, cancellationToken) is { } message
                ? Results.Created($"/api/businesses/{businessId}/messages/{message.Id}", message)
                : Results.NotFound());

        group.MapGet("/", async (
            string businessId,
            MessageStatus? status,
            int? limit,
            MessageService messages,
            CancellationToken cancellationToken) =>
            await messages.ListAsync(businessId, status, limit, cancellationToken) is { } list
                ? Results.Ok(list)
                : Results.NotFound());

        group.MapGet("/{messageId:guid}", async (
            string businessId,
            Guid messageId,
            MessageService messages,
            CancellationToken cancellationToken) =>
            await messages.FindAsync(businessId, messageId, cancellationToken) is { } message
                ? Results.Ok(message)
                : Results.NotFound());
    }
}
