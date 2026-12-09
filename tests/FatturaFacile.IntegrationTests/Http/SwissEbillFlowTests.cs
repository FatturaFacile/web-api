// <copyright file="SwissEbillFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The customer, invoice, transmission, dashboard and webhook endpoints of Swiss eBill.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class SwissEbillFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SwissEbillTestSupport.Root;

    [Fact]
    public async Task Customers_AreVerifiedAndLinked()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("EbillCustomers");
        using var client = owner;

        using var synced = await PostAsync(client, $"{Root}/customers/{customer}/ebill/sync?force_refresh=1");
        var data = await DataAsync(synced);
        var participant = data.GetProperty("customer").GetProperty("ebill_recipient_id").GetString();
        using var linked = await client.PostAsJsonAsync($"{Root}/customers/{customer}/ebill/link", new { participant_id = participant });
        using var missing = await client.PostAsJsonAsync($"{Root}/customers/{customer}/ebill/link", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/customers/{customer}/ebill/link", new { participant_id = "123" });
        using var nobody = await PostAsync(client, $"{Root}/customers/{Guid.CreateVersion7()}/ebill/sync");
        using var all = await PostAsync(client, $"{Root}/customers/ebill/bulk-verify");
        using var named = await client.PostAsJsonAsync($"{Root}/customers/ebill/bulk-verify", new { customer_ids = new[] { customer }, force_refresh = true });
        using var invalid = await client.PostAsJsonAsync($"{Root}/customers/ebill/bulk-verify", new { customer_ids = new[] { Guid.NewGuid().ToString(), "x" } });
        using var typed = await client.PostAsJsonAsync($"{Root}/customers/ebill/bulk-verify", new { customer_ids = 5 });

        Assert.Equal(HttpStatusCode.OK, synced.StatusCode);
        Assert.Equal("enrolled", data.GetProperty("customer").GetProperty("ebill_status").GetString());
        Assert.Equal("b2b_enterprise", data.GetProperty("participant").GetProperty("channel_type").GetString());
        Assert.Equal(HttpStatusCode.OK, linked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("participant_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("participant_not_found", await CodeAsync(unknown));
        Assert.Equal(HttpStatusCode.NotFound, nobody.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, all.StatusCode);
        Assert.True((await DataAsync(all)).GetProperty("all_customers").GetBoolean());
        Assert.Equal(HttpStatusCode.Accepted, named.StatusCode);
        Assert.Equal(1, (await DataAsync(named)).GetProperty("queued_customers").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("customer_ids.0") && errors.HasError("customer_ids.1"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    [Fact]
    public async Task Invoice_IsSentListedDownloadedAndRecalled()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("EbillSend");
        using var client = owner;
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);

        using var incomplete = await PostAsync(client, $"{Root}/invoices/{invoice}/send");
        using var synced = await PostAsync(client, $"{Root}/customers/{customer}/ebill/sync");
        using var ready = await client.GetAtAsync($"{Root}/invoices/{invoice}");
        using var sent = await SendWithKeyAsync(client, invoice, "send-1");
        using var replayed = await SendWithKeyAsync(client, invoice, "send-1");
        using var again = await PostAsync(client, $"{Root}/invoices/{invoice}/send");
        using var issuer = await client.PostAsJsonAsync($"{Root}/invoices/{invoice}/send", new { issuer_id = Guid.NewGuid() });
        using var typed = await client.PostAsJsonAsync($"{Root}/invoices/{invoice}/send", new { issuer_id = "x" });
        using var nothing = await PostAsync(client, $"{Root}/invoices/{Guid.CreateVersion7()}/send");
        var id = (await DataAsync(sent)).Id();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        var problem = await incomplete.ReadJsonAsync();
        Assert.Equal("payload_invalid", problem.GetProperty("code").GetString());
        Assert.NotEmpty(problem.GetProperty("violations").EnumerateArray());
        Assert.True((await DataAsync(ready)).GetProperty("can_send").GetBoolean());
        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);
        Assert.Equal("transmitted", (await DataAsync(sent)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Accepted, replayed.StatusCode);
        Assert.Equal(id, (await DataAsync(replayed)).Id());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("already_transmitted", await CodeAsync(again));
        Assert.True((await issuer.ReadJsonAsync()).HasError("issuer_id"));
        Assert.True((await typed.ReadJsonAsync()).HasError("issuer_id"));
        Assert.Equal(HttpStatusCode.NotFound, nothing.StatusCode);

        using var list = await client.GetAtAsync(
            $"{Root}/transmissions?ebill_status=transmitted&channel_type=b2b_enterprise&customer_id={customer}&invoice_id={invoice}&search=inv&from=2020-01-01&to=2099-01-01&sort=created_at&per_page=10");
        using var none = await client.GetAtAsync($"{Root}/transmissions?search=zzzzzzzz");
        using var badList = await client.GetAtAsync($"{Root}/transmissions?ebill_status=x&per_page=500&from=x");
        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        using var badDashboard = await client.GetAtAsync($"{Root}/dashboard?from=2026-02-02&to=2026-01-01");
        using var shown = await client.GetAtAsync($"{Root}/transmissions/{id}");
        using var payload = await client.GetAtAsync($"{Root}/transmissions/{id}/payload");
        using var revise = await PostAsync(client, $"{Root}/transmissions/{id}/revise");
        using var retry = await PostAsync(client, $"{Root}/transmissions/{id}/retry");

        var row = Assert.Single((await DataAsync(list)).EnumerateArray());
        Assert.Equal("Debtor AG", row.GetProperty("customer_name").GetString());
        Assert.Empty((await DataAsync(none)).EnumerateArray());
        var errors = await badList.ReadJsonAsync();
        Assert.True(errors.HasError("ebill_status") && errors.HasError("per_page") && errors.HasError("from"));
        var total = (await DataAsync(dashboard)).GetProperty("total_transmitted");
        Assert.Equal(1, total.GetProperty("count").GetInt32());
        Assert.Equal(108.1m, total.GetProperty("amounts").GetProperty("CHF").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDashboard.StatusCode);
        Assert.Equal(3, (await DataAsync(shown)).GetProperty("events").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, payload.StatusCode);
        Assert.Equal("application/xml", payload.Content.Headers.ContentType!.MediaType);
        Assert.Equal($"ebill-{id}.xml", payload.Content.Headers.ContentDisposition!.FileName);
        var xml = await payload.Content.ReadAsStringAsync();
        Assert.Empty(EbillPayloadValidator.Violations(xml));
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))), Assert.Single(payload.Headers.GetValues("X-Payload-Sha256")));
        Assert.Equal(HttpStatusCode.Conflict, revise.StatusCode);
        Assert.Equal("cannot_retry", await CodeAsync(retry));

        using var cancelled = await PostAsync(client, $"{Root}/transmissions/{id}/cancel");
        using var twice = await PostAsync(client, $"{Root}/transmissions/{id}/cancel");
        using var revised = await PostAsync(client, $"{Root}/transmissions/{id}/revise");

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await DataAsync(cancelled)).GetProperty("status").GetString());
        Assert.Equal("cannot_cancel", await CodeAsync(twice));
        Assert.Equal(HttpStatusCode.Accepted, revised.StatusCode);
        Assert.Equal(id, (await DataAsync(revised)).GetProperty("supersedes_id").GetString());
    }

    [Fact]
    public async Task UnreachableGateway_LeavesARetryableFailure()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("EbillDown");
        using var client = owner;
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var synced = await PostAsync(client, $"{Root}/customers/{customer}/ebill/sync");
        using var issuer = await client.PostAsJsonAsync(
            Root + "/issuers",
            new { issuer_name = "Real", ebill_enabled = true, biller_id = SwissEbillTestSupport.BillerId, provider = "six_paynet_direct", api_base_url = "https://127.0.0.1" });

        using var sent = await client.PostAsJsonAsync($"{Root}/invoices/{invoice}/send", new { issuer_id = (await DataAsync(issuer)).Id() });
        var failed = await DataAsync(sent);
        using var retried = await PostAsync(client, $"{Root}/transmissions/{failed.Id()}/retry");

        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);
        Assert.Equal("failed_technical", failed.GetProperty("status").GetString());
        Assert.Equal("network_error", failed.GetProperty("error_code").GetString());
        Assert.Equal(HttpStatusCode.Accepted, retried.StatusCode);
        Assert.Equal("failed_technical", (await DataAsync(retried)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Webhook_AppliesSignedNotificationsOnce()
    {
        var (world, owner, customer, path, secret) = await factory.SeedEbillWorldAsync("EbillHook");
        using var client = owner;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var synced = await PostAsync(client, $"{Root}/customers/{customer}/ebill/sync");
        using var sent = await PostAsync(client, $"{Root}/invoices/{invoice}/send");
        var data = await DataAsync(sent);
        var transaction = data.GetProperty("six_transaction_id").GetString();
        var failed = $$"""{"event_id":"e1","type":"failed","six_transaction_id":"{{transaction}}","error_code":"schema"}""";

        using var forged = await anonymous.PostEbillWebhookAsync(path, "wrong", failed);
        using var elsewhere = await anonymous.PostEbillWebhookAsync("/api/v1/webhooks/swiss-ebill/" + new string('a', 40), secret, failed);
        using var shortSlug = await anonymous.PostEbillWebhookAsync("/api/v1/webhooks/swiss-ebill/abc", secret, failed);
        using var unreadable = await anonymous.PostEbillWebhookAsync(path, secret, "nope");
        using var unknown = await anonymous.PostEbillWebhookAsync(path, secret, /*lang=json,strict*/ """{"event_id":"e0","type":"delivered","six_transaction_id":"none"}""");
        using var applied = await anonymous.PostEbillWebhookAsync(path, secret, failed);
        using var duplicate = await anonymous.PostEbillWebhookAsync(path, secret, failed);
        using var impossible = await anonymous.PostEbillWebhookAsync(path, secret, $$"""{"event_id":"e2","type":"delivered","six_transaction_id":"{{transaction}}"}""");

        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal("invalid_signature", await CodeAsync(forged));
        Assert.Equal("unknown_webhook", await CodeAsync(elsewhere));
        Assert.Equal(HttpStatusCode.NotFound, shortSlug.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);
        Assert.Equal("unknown_transaction", await CodeAsync(unknown));
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        Assert.Equal("applied", Outcome(await DataAsync(applied)));
        Assert.Equal("duplicate", Outcome(await DataAsync(duplicate)));
        Assert.Equal(HttpStatusCode.Conflict, impossible.StatusCode);
        Assert.Equal("invalid_transition", await CodeAsync(impossible));
        var stored = await factory.InGlobalScopeAsync(context => context.EbillWebhookEvents.IgnoreQueryFilters().AsNoTracking().SingleAsync(e => e.TenantId == world.Tenant));
        Assert.Equal("e1", stored.WebhookEventId);
        var summary = await factory.InGlobalScopeAsync(context => context.Invoices.IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.Id == invoice));
        Assert.Equal("failed_technical", summary.EbillStatus);
    }

    [Fact]
    public async Task Access_FollowsTheModuleRulesAndTheTenant()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("EbillGuard");
        using var client = owner;
        var other = await factory.SeedInvoicingWorldAsync("EbillGuardOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var synced = await PostAsync(client, $"{Root}/customers/{customer}/ebill/sync");
        using var sent = await PostAsync(client, $"{Root}/invoices/{invoice}/send");
        var id = (await DataAsync(sent)).Id();

        using var foreignShow = await stranger.GetAtAsync($"{Root}/transmissions/{id}");
        using var foreignPayload = await stranger.GetAtAsync($"{Root}/transmissions/{id}/payload");
        using var foreignCancel = await PostAsync(stranger, $"{Root}/transmissions/{id}/cancel");
        using var foreignInvoice = await stranger.GetAtAsync($"{Root}/invoices/{invoice}");
        using var foreignCustomer = await PostAsync(stranger, $"{Root}/customers/{customer}/ebill/sync");
        using var foreignList = await stranger.GetAtAsync($"{Root}/transmissions");
        using var read = await reader.GetAtAsync($"{Root}/dashboard");
        using var write = await PostAsync(reader, $"{Root}/transmissions/{id}/cancel");
        using var refused = await denied.GetAtAsync($"{Root}/transmissions");
        using var unsigned = await anonymous.GetAtAsync($"{Root}/dashboard");

        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPayload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCancel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCustomer.StatusCode);
        Assert.Empty((await DataAsync(foreignList)).EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string path) =>
        client.PostAsync(new Uri(path, UriKind.Relative), null);

    private static async Task<HttpResponseMessage> SendWithKeyAsync(HttpClient client, Guid invoice, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{Root}/invoices/{invoice}/send", UriKind.Relative));
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string?> CodeAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString();

    private static string? Outcome(JsonElement data) => data.GetProperty("events")[0].GetProperty("outcome").GetString();
}
