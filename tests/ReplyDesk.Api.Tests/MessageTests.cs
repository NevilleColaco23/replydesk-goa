using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ReplyDesk.Domain;
using ReplyDesk.Infrastructure.Persistence;

namespace ReplyDesk.Api.Tests;

public sealed class MessageTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private const string Messages = "/api/businesses/casa-mango/messages";
    private readonly HttpClient _client = api.CreateClient();

    [Fact]
    public async Task Saved_message_can_be_opened_and_is_listed_first()
    {
        await SendAsync("Asha", "Older message");
        var created = await SendAsync("Priya", "  Is a double room free 12 to 15 February?  ");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var opened = await _client.GetFromJsonAsync<JsonElement>(created.Headers.Location);
        Assert.Equal("Is a double room free 12 to 15 February?", opened.GetProperty("text").GetString());
        Assert.Equal("New", opened.GetProperty("status").GetString());

        var list = await _client.GetFromJsonAsync<JsonElement[]>(Messages);
        Assert.Equal(opened.GetProperty("id").GetString(), list![0].GetProperty("id").GetString());
    }

    [Fact]
    public async Task List_can_be_filtered_by_status_and_limited()
    {
        await SendAsync("Asha", "One");
        await SendAsync("Asha", "Two");

        Assert.Single((await _client.GetFromJsonAsync<JsonElement[]>($"{Messages}?status=New&limit=1"))!);
        Assert.Empty((await _client.GetFromJsonAsync<JsonElement[]>($"{Messages}?status=Replied"))!);
    }

    [Theory]
    [InlineData("", "Hello")]
    [InlineData("Asha", "")]
    [InlineData("Asha", "   ")]
    public async Task Empty_name_or_text_is_rejected(string guestName, string text) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await SendAsync(guestName, text)).StatusCode);

    [Fact]
    public async Task Too_long_text_is_rejected() =>
        Assert.Equal(HttpStatusCode.BadRequest, (await SendAsync("Asha", new string('a', 2001))).StatusCode);

    [Fact]
    public async Task Unknown_business_returns_not_found()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/businesses/unknown/messages", new { guestName = "Asha", text = "Hello" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/businesses/unknown/messages")).StatusCode);
    }

    [Fact]
    public async Task Message_is_not_visible_through_another_business()
    {
        await using (var scope = api.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ReplyDeskDbContext>();
            db.Businesses.Add(new Business("other-house", "Other house", "Panjim", "INR", []));
            await db.SaveChangesAsync();
        }

        var created = await SendAsync("Priya", "Private question");
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.GetAsync($"/api/businesses/other-house/messages/{id}")).StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<JsonElement[]>("/api/businesses/other-house/messages"))!);
    }

    [Fact]
    public async Task Demo_guesthouse_has_seasonal_rates_in_rupees()
    {
        var business = await _client.GetFromJsonAsync<JsonElement>("/api/businesses/casa-mango");

        Assert.Equal("INR", business.GetProperty("currency").GetString());
        var room = business.GetProperty("rooms").EnumerateArray()
            .Single(r => r.GetProperty("code").GetString() == "double");
        var peak = room.GetProperty("rates").EnumerateArray()
            .Single(r => r.GetProperty("season").GetString() == "Peak");
        Assert.Equal(5200m, peak.GetProperty("pricePerNight").GetDecimal());
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Health_checks_pass(string path) =>
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(path)).StatusCode);

    private Task<HttpResponseMessage> SendAsync(string guestName, string text) =>
        _client.PostAsJsonAsync(Messages, new { guestName, text });
}
