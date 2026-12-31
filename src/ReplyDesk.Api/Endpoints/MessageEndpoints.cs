using System.ComponentModel.DataAnnotations;
using ReplyDesk.Application.Messages;
using ReplyDesk.Domain;

namespace ReplyDesk.Api.Endpoints;

public sealed record SendMessageRequest(
    [property: Required, StringLength(100)] string GuestName,
    [property: Required, StringLength(2000)] string Text);

public sealed record ReplyTextRequest([property: Required, StringLength(2000)] string Text);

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

        group.MapPut("/{messageId:guid}/draft", async (
            string businessId,
            Guid messageId,
            ReplyTextRequest request,
            MessageService messages,
            CancellationToken cancellationToken) =>
            ToResult(await messages.SaveDraftAsync(businessId, messageId, request.Text, cancellationToken)));

        group.MapDelete("/{messageId:guid}/draft", async (
            string businessId,
            Guid messageId,
            MessageService messages,
            CancellationToken cancellationToken) =>
            ToResult(await messages.RejectDraftAsync(businessId, messageId, cancellationToken)));

        // The request carries the exact text the owner approved. If the draft changes while the
        // owner is reading it, the guest still gets the text the owner saw.
        group.MapPost("/{messageId:guid}/reply", async (
            string businessId,
            Guid messageId,
            ReplyTextRequest request,
            MessageService messages,
            CancellationToken cancellationToken) =>
            ToResult(await messages.ApproveReplyAsync(businessId, messageId, request.Text, cancellationToken)));
    }

    private static IResult ToResult(MessageUpdate update) => update.Result switch
    {
        MessageUpdateResult.Updated => Results.Ok(update.Message),
        MessageUpdateResult.NotFound => Results.NotFound(),
        _ => Results.Problem(
            "The message has changed or doesn't allow this step. Reload it and try again.",
            statusCode: StatusCodes.Status409Conflict)
    };
}
