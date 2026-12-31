using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ReplyDesk.Application.Messages;

namespace ReplyDesk.Api.Tests;

public sealed class ReplyTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private const string Messages = "/api/businesses/casa-mango/messages";
    private readonly HttpClient _client = api.CreateClient();

    [Fact]
    public async Task Owner_can_edit_a_draft_and_approve_it()
    {
        var message = await ReceiveAsync();
        await DraftAsync(message, "First draft");
        var drafted = await ReadAsync(await DraftAsync(message, "Better draft"));
        Assert.Equal("Drafted", drafted.GetProperty("status").GetString());

        await ReadAsync(await ApproveAsync(message, "Better draft, see you soon!"));

        var saved = await _client.GetFromJsonAsync<JsonElement>(message);
        Assert.Equal("Replied", saved.GetProperty("status").GetString());
        Assert.Equal("Better draft", saved.GetProperty("draftText").GetString());
        Assert.Equal("Better draft, see you soon!", saved.GetProperty("replyText").GetString());
        Assert.NotEqual(JsonValueKind.Null, saved.GetProperty("repliedAt").ValueKind);
    }

    [Fact]
    public async Task Rejected_draft_is_removed_and_cannot_be_approved()
    {
        var message = await ReceiveAsync();
        await DraftAsync(message, "Wrong answer");

        var rejected = await ReadAsync(await _client.DeleteAsync($"{message}/draft"));

        Assert.Equal("New", rejected.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, rejected.GetProperty("draftText").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(message, "Wrong answer")).StatusCode);
    }

    [Fact]
    public async Task Message_without_a_draft_cannot_be_approved_or_rejected()
    {
        var message = await ReceiveAsync();

        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(message, "Hello")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await _client.DeleteAsync($"{message}/draft")).StatusCode);
    }

    [Fact]
    public async Task Answered_message_cannot_be_changed()
    {
        var message = await ReceiveAsync();
        await DraftAsync(message, "Hello");
        await ApproveAsync(message, "Hello");

        Assert.Equal(HttpStatusCode.Conflict, (await DraftAsync(message, "New draft")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(message, "Again")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await _client.DeleteAsync($"{message}/draft")).StatusCode);
    }

    [Fact]
    public async Task Second_of_two_approvals_at_the_same_moment_is_refused()
    {
        var message = await ReceiveAsync();
        await DraftAsync(message, "Hello");
        var id = Guid.Parse(message.Split('/').Last());

        // Two people load the same draft before either of them saves.
        await using var firstScope = api.Services.CreateAsyncScope();
        await using var secondScope = api.Services.CreateAsyncScope();
        var first = firstScope.ServiceProvider.GetRequiredService<IMessageRepository>();
        var second = secondScope.ServiceProvider.GetRequiredService<IMessageRepository>();
        var firstCopy = await first.FindForUpdateAsync("casa-mango", id, default);
        var secondCopy = await second.FindForUpdateAsync("casa-mango", id, default);
        Assert.True(firstCopy!.ApproveReply("First reply", DateTimeOffset.UtcNow));
        Assert.True(secondCopy!.ApproveReply("Second reply", DateTimeOffset.UtcNow));

        Assert.True(await first.TrySaveAsync(default));
        Assert.False(await second.TrySaveAsync(default));

        var saved = await _client.GetFromJsonAsync<JsonElement>(message);
        Assert.Equal("First reply", saved.GetProperty("replyText").GetString());
    }

    [Fact]
    public async Task Empty_text_is_rejected()
    {
        var message = await ReceiveAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await DraftAsync(message, " ")).StatusCode);

        await DraftAsync(message, "Hello");
        Assert.Equal(HttpStatusCode.BadRequest, (await ApproveAsync(message, "")).StatusCode);
    }

    [Fact]
    public async Task Message_cannot_be_changed_through_another_business()
    {
        var message = await ReceiveAsync();
        var throughOther = message.Replace("casa-mango", "other-house");

        Assert.Equal(HttpStatusCode.NotFound, (await DraftAsync(throughOther, "Hello")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ApproveAsync(throughOther, "Hello")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"{throughOther}/draft")).StatusCode);
    }

    private async Task<string> ReceiveAsync()
    {
        var response = await _client.PostAsJsonAsync(Messages, new { guestName = "Priya", text = "Is a room free?" });
        return response.EnsureSuccessStatusCode().Headers.Location!.ToString();
    }

    private Task<HttpResponseMessage> DraftAsync(string message, string text) =>
        _client.PutAsJsonAsync($"{message}/draft", new { text });

    private Task<HttpResponseMessage> ApproveAsync(string message, string text) =>
        _client.PostAsJsonAsync($"{message}/reply", new { text });

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response) =>
        response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<JsonElement>();
}
