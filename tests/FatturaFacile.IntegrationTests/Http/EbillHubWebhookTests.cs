// <copyright file="EbillHubWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public webhook the eBill networks call, over HTTP: who may call it, and what the notifications do to a transmission.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EbillHubWebhookTests(ApiFactory factory) : IClassFixture<ApiFactory>, IDisposable
{
    private const string Webhooks = "/api/v1/webhooks/ebill-hub/";
    private const string Transmissions = EbillHubTestSupport.Root + "/transmissions";
    private const string Secret = "ebill-hub-webhook-secret";

    private readonly List<HttpClient> _clients = [];
    private readonly HttpClient _anonymous = factory.CreateHttpsClient(handleCookies: false);

    /// <inheritdoc/>
    public void Dispose()
    {
        _anonymous.Dispose();
        foreach (var client in _clients)
        {
            client.Dispose();
        }
    }

    /// <summary>Notifications move the transmission along, a replay is acknowledged and applied once, and a late notification is ignored.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_AppliesTheNotificationsOnce()
    {
        var setup = await ConfigureAsync("HubWebhook");
        var delivered = Event("E-1", "delivered", setup.Transaction);

        using var first = await PostAsync(setup.Slug, delivered);
        using var replay = await PostAsync(setup.Slug, delivered);
        using var approved = await PostAsync(setup.Slug, Event("E-2", "approved", setup.Transaction));
        using var late = await PostAsync(setup.Slug, Event("E-3", "delivered", setup.Transaction));
        using var shown = await setup.Client.GetAtAsync($"{Transmissions}/{setup.Transmission}");

        Assert.Equal("applied", Outcome(await first.DataAsync(), "E-1"));
        Assert.Equal("duplicate", Outcome(await replay.DataAsync(), "E-1"));
        Assert.Equal("applied", Outcome(await approved.DataAsync(), "E-2"));
        Assert.Equal("ignored_out_of_order", Outcome(await late.DataAsync(), "E-3"));
        var data = await shown.HubDataAsync();
        Assert.Equal("approved_by_debtor", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
    }

    /// <summary>A batch carries several notifications, and "viewed" records that the debtor opened the invoice without moving the transmission.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RecordsThatTheDebtorOpenedTheInvoice()
    {
        var setup = await ConfigureAsync("HubWebhookViewed");
        var batch = JsonSerializer.Serialize(new
        {
            events = new object[]
            {
                new { event_id = "V-1", type = "viewed", transaction_id = setup.Transaction, occurred_at = "2026-05-04T10:00:00Z" },
                new { event_id = "V-2", type = "opened", transaction_id = setup.Transaction },
                new { event_id = "V-3", type = "received", transaction_id = setup.Transaction },
            },
        });

        using var response = await PostAsync(setup.Slug, batch);
        using var shown = await setup.Client.GetAtAsync($"{Transmissions}/{setup.Transmission}");

        var result = await response.DataAsync();
        Assert.Equal("applied", Outcome(result, "V-1"));
        Assert.Equal("duplicate_state", Outcome(result, "V-2"));
        Assert.Equal("applied", Outcome(result, "V-3"));
        var data = await shown.HubDataAsync();
        Assert.Equal("delivered_to_ebanking", data.GetProperty("status").GetString());
        var viewed = Assert.Single(data.GetProperty("events").EnumerateArray(), e => string.Equals(e.GetProperty("event_type").GetString(), "viewed", StringComparison.Ordinal));
        Assert.NotEqual(JsonValueKind.Null, viewed.GetProperty("created_at").ValueKind);
        var row = await factory.ReadRowAsync<EbillTransmission>(Guid.Parse(setup.Transmission));
        Assert.Equal(new DateTime(2026, 5, 4, 10, 0, 0, DateTimeKind.Utc), row.ViewedAt);
    }

    /// <summary>A notification the lifecycle cannot take, and one about a transmission the biller does not have, are refused.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RefusesWhatCannotBeApplied()
    {
        var setup = await ConfigureAsync("HubWebhookConflict");

        using var failed = await PostAsync(setup.Slug, Event("C-1", "failed", setup.Transaction));
        using var impossible = await PostAsync(setup.Slug, Event("C-2", "approved", setup.Transaction));
        using var unknownTransaction = await PostAsync(setup.Slug, Event("C-3", "delivered", "NO-SUCH-TRANSACTION"));
        using var unknownViewed = await PostAsync(setup.Slug, Event("C-4", "viewed", "NO-SUCH-TRANSACTION"));

        Assert.Equal("applied", Outcome(await failed.DataAsync(), "C-1"));
        Assert.Equal(HttpStatusCode.Conflict, impossible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTransaction.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownViewed.StatusCode);
    }

    /// <summary>A body that is not an event, or carries none or too many, or lacks what identifies it, is refused.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RefusesAnUnreadableBody()
    {
        var setup = await ConfigureAsync("HubWebhookBody");

        using var notJson = await PostAsync(setup.Slug, "not json");
        using var scalar = await PostAsync(setup.Slug, "42");
        using var noEvents = await PostAsync(setup.Slug, /*lang=json,strict*/ """{"events":[]}""");
        using var tooMany = await PostAsync(setup.Slug, JsonSerializer.Serialize(new { events = Enumerable.Range(0, 201).Select(i => new { event_id = "T-" + i.ToString(CultureInfo.InvariantCulture), type = "delivered", transaction_id = setup.Transaction }) }));
        using var notAnEvent = await PostAsync(setup.Slug, /*lang=json,strict*/ """{"events":[1]}""");
        using var unknownType = await PostAsync(setup.Slug, Event("U-1", "exploded", setup.Transaction));
        using var noTransaction = await PostAsync(setup.Slug, /*lang=json,strict*/ """{"event_id":"U-2","type":"viewed"}""");
        using var longEvent = await PostAsync(setup.Slug, Event(new string('e', 121), "viewed", setup.Transaction));

        foreach (var response in new[] { notJson, scalar, noEvents, tooMany, notAnEvent, unknownType, noTransaction, longEvent })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("payload_unreadable", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    /// <summary>A call without a valid signature is refused, and the signature of the timestamp is checked when the sender signs it.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RefusesACallThatIsNotSigned()
    {
        var setup = await ConfigureAsync("HubWebhookSignature");
        var body = Event("S-1", "delivered", setup.Transaction);
        var stamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);

        using var unsigned = await PostAsync(setup.Slug, body, signature: null);
        using var wrong = await PostAsync(setup.Slug, body, Sign("another-secret", body));
        using var stale = await PostAsync(setup.Slug, body, Sign(Secret, "1." + body), "1");
        using var tampered = await PostAsync(setup.Slug, body, Sign(Secret, stamp + "." + body + " "), stamp);
        using var timed = await PostAsync(setup.Slug, body, "sha256=" + Sign(Secret, stamp + "." + body), stamp);
        using var shown = await setup.Client.GetAtAsync($"{Transmissions}/{setup.Transmission}");

        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, stale.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, tampered.StatusCode);
        Assert.Equal("invalid_signature", (await wrong.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("applied", Outcome(await timed.DataAsync(), "S-1"));
        Assert.Equal("delivered_to_ebanking", (await shown.HubDataAsync()).GetProperty("status").GetString());
    }

    /// <summary>An address nobody owns, or that belongs to a biller that is switched off, is the same 404; a transmission of another biller is not reached.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_HidesWhatDoesNotExist()
    {
        var setup = await ConfigureAsync("HubWebhookUnknown");
        var otherBiller = await setup.Client.CreateBillerAsync(body => body["webhook_secret"] = Secret);
        var otherSlug = (await factory.ReadBillerRowsAsync(setup.Tenant)).Single(b => b.Id == Guid.Parse(otherBiller)).WebhookSlug;
        var body = Event("N-1", "delivered", setup.Transaction);

        using var unknown = await PostAsync(new string('b', 32), body);
        using var tooShort = await PostAsync("short", body);
        using var foreignTransaction = await PostAsync(otherSlug, body);
        using var switchedOff = await setup.Client.PutJsonAsync($"{EbillHubTestSupport.Root}/billers/{setup.Biller}", new { active = false });
        _ = await switchedOff.HubDataAsync();
        using var inactive = await PostAsync(setup.Slug, body);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, tooShort.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTransaction.StatusCode);
        Assert.Equal("unknown_transaction", (await foreignTransaction.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Equal("unknown_webhook", (await inactive.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private static string Event(string id, string type, string transaction) =>
        JsonSerializer.Serialize(new { event_id = id, type, transaction_id = transaction });

    private static string Outcome(JsonElement result, string eventId) =>
        result.GetProperty("events").EnumerateArray().Single(e => string.Equals(e.GetProperty("event_id").GetString(), eventId, StringComparison.Ordinal)).GetProperty("outcome").GetString()!;

    private static string Sign(string secret, string payload) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload)));

    private async Task<HttpResponseMessage> PostAsync(string slug, string body) => await PostAsync(slug, body, Sign(Secret, body));

    private async Task<HttpResponseMessage> PostAsync(string slug, string body, string? signature, string? timestamp = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(Webhooks + slug, UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        if (signature is not null)
        {
            _ = request.Headers.TryAddWithoutValidation("X-Ebill-Signature", signature);
        }

        if (timestamp is not null)
        {
            _ = request.Headers.TryAddWithoutValidation("X-Ebill-Timestamp", timestamp);
        }

        return await _anonymous.SendAsync(request);
    }

    private async Task<Setup> ConfigureAsync(string label)
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync(label);
        _clients.Add(owner);
        var biller = await owner.CreateBillerAsync(body => body["webhook_secret"] = Secret);
        var slug = (await factory.ReadBillerRowsAsync(world.Tenant)).Single().WebhookSlug;
        var invoice = await factory.AddIssuedEbillInvoiceAsync(owner, customer);
        var transaction = "TX-" + Guid.NewGuid().ToString("N");
        var transmission = await factory.AddOpenTransmissionAsync(world.Tenant, invoice, Guid.Parse(biller), transaction);
        return new(owner, world.Tenant, biller, slug, transmission.ToString(), transaction);
    }

    private sealed record Setup(HttpClient Client, Guid Tenant, string Biller, string Slug, string Transmission, string Transaction);
}
