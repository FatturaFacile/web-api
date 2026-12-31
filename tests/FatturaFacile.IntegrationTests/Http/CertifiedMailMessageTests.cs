// <copyright file="CertifiedMailMessageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the certified inbox, its deadlines and the command center.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class CertifiedMailMessageTests(CertifiedMailFactory factory) : IClassFixture<CertifiedMailFactory>
{
    private const string Root = "/api/v1/certified-mail";

    /// <summary>A read message is stored once with its proof, deadline and attachment, then taken in charge and resolved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbox_IngestsAnActAndFollowsItsDeadline()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailInboxA");
        var other = await factory.SeedInvoicingWorldAsync("MailInboxB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var accountId = await CreateAccountAsync(client, "inbox");
        var raw = CertifiedMailSamples.PaymentOrder("inbox", DateOnly.FromDateTime(DateTime.UtcNow));
        factory.Connector.Fetches["inbox"] = new MailboxFetch([new FetchedMessage(raw, 7, [])], 7, 1, Watermark: null);

        using var first = await client.PostJsonAsync($"{Root}/accounts/{accountId}/sync", new { });
        using var second = await client.PostJsonAsync($"{Root}/accounts/{accountId}/sync", new { });
        Assert.Equal(1, (await first.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("new_messages").GetInt32());
        Assert.Equal(0, (await second.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("new_messages").GetInt32());

        using var listed = await client.GetAtAsync($"{Root}/messages?q=zafferano&sort=amount&act_category=debt_enforcement_precetto");
        var rows = (await listed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, rows.GetArrayLength());
        var id = rows[0].Id();
        Assert.True(rows[0].GetProperty("has_attachments").GetBoolean());

        using var shown = await client.GetAtAsync($"{Root}/messages/{id}");
        var detail = (await shown.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("studio@pec.studio.it", detail.GetProperty("from_address").GetString());
        Assert.Equal("invalid", detail.GetProperty("signature_status").GetString());
        Assert.Equal("avvenuta_consegna", detail.GetProperty("receipts")[0].GetProperty("receipt_type").GetString());
        Assert.Equal(1, detail.GetProperty("deadlines").GetArrayLength());
        Assert.Equal(64, detail.GetProperty("hashes").GetProperty("eml").GetString()!.Length);

        using var foreignShow = await otherClient.GetAtAsync($"{Root}/messages/{id}");
        using var foreignAck = await otherClient.PostJsonAsync($"{Root}/messages/{id}/acknowledge", new { });
        using var foreignList = await otherClient.GetAtAsync($"{Root}/messages");
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAck.StatusCode);
        Assert.Equal(0, (await foreignList.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var acknowledged = await client.PostJsonAsync($"{Root}/messages/{id}/acknowledge", new { });
        var taken = (await acknowledged.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("in_progress", taken.GetProperty("triage_status").GetString());

        using var deadlines = await client.GetAtAsync($"{Root}/deadlines?status=open&message_id={id}");
        var deadline = (await deadlines.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0];
        Assert.Equal("Atto di precetto", deadline.GetProperty("message_subject").GetString());

        using var foreignResolve = await otherClient.PostJsonAsync($"{Root}/deadlines/{deadline.Id()}/resolve", new { });
        using var tooLong = await client.PostJsonAsync($"{Root}/deadlines/{deadline.Id()}/resolve", new { resolution_note = new string('x', 2001) });
        using var resolved = await client.PostJsonAsync($"{Root}/deadlines/{deadline.Id()}/resolve", new { resolution_note = "Paid" });
        Assert.Equal(HttpStatusCode.NotFound, foreignResolve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal("resolved", (await resolved.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());

        using var dashboard = await client.GetAtAsync($"{Root}/dashboard-stats");
        var figures = (await dashboard.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, figures.GetProperty("unverified_signatures").GetInt32());
        Assert.Equal(0, figures.GetProperty("overdue_deadlines").GetInt32());
        Assert.Equal(1, figures.GetProperty("accounts").GetArrayLength());
    }

    /// <summary>A receipt is attached to the sent message it refers to.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Receipts_AreAttachedToTheSentMessage()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailReceipt");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accountId = await CreateAccountAsync(client, "receipts");
        var sent = new CertifiedMessage
        {
            AccountId = Guid.Parse(accountId),
            MessageId = "sent-1@example.it",
            Direction = CertifiedMailVocabulary.Outbound,
            ProviderType = CertifiedMailVocabulary.PecIt,
        };
        sent.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            _ = context.Set<CertifiedMessage>().Add(sent);
            return await context.SaveChangesAsync();
        });
        factory.Connector.Fetches["receipts"] = new MailboxFetch(
            [new FetchedMessage(CertifiedMailSamples.DeliveryReceipt("sent-1@example.it"), 1, []), new FetchedMessage(CertifiedMailSamples.DeliveryReceipt("unknown@example.it"), 2, [])],
            2,
            1,
            Watermark: null);

        using var synced = await client.PostJsonAsync($"{Root}/accounts/{accountId}/sync", new { });
        using var shown = await client.GetAtAsync($"{Root}/messages/{sent.Id}");

        Assert.Equal(1, (await synced.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("receipts").GetInt32());
        Assert.Equal("avvenuta_consegna", (await shown.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("receipt_status").GetString());
    }

    /// <summary>The entity picker refuses unknown types and finds nothing for legal cases.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EntityLookup_ValidatesTheType()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailLookup");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.GetAtAsync($"{Root}/entity-lookup?type=nothing");
        using var cases = await client.GetAtAsync($"{Root}/entity-lookup?type=legal_case&q=a");
        using var customers = await client.GetAtAsync($"{Root}/entity-lookup?type=customer");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(0, (await cases.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, customers.StatusCode);
    }

    private static async Task<string> CreateAccountAsync(HttpClient client, string login)
    {
        using var created = await client.PostJsonAsync($"{Root}/accounts", new { name = login, preset = "aruba", address = $"{login}@pec.example.it", username = login });
        return (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetString()!;
    }
}
