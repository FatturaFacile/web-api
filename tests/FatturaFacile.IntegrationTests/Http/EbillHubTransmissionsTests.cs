// <copyright file="EbillHubTransmissionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.SwissEbill;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The invoices sent through the eBill hub, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EbillHubTransmissionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Transmissions = EbillHubTestSupport.Root + "/transmissions";
    private const string Recipients = EbillHubTestSupport.Root + "/recipients";

    /// <summary>A subscribed customer receives the invoice through the network, and the trail records every step.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_SendsASubscribedCustomerThroughTheNetwork()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubDispatch");
        using var client = owner;
        var biller = await client.CreateBillerAsync();
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);

        using var dispatched = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice, biller_profile_id = biller });
        using var again = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        using var listed = await client.GetAtAsync(Transmissions);
        using var byInvoice = await client.GetAtAsync($"{Transmissions}/by-invoice/{invoice}");

        var sent = await dispatched.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("submitted", sent.GetProperty("status").GetString());
        Assert.StartsWith("SBX-", sent.GetProperty("transaction_id").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("41", sent.GetProperty("ebill_account_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(biller, sent.GetProperty("biller_profile_id").GetString());
        Assert.Equal("Swiss Biller AG", sent.GetProperty("biller_name").GetString());
        Assert.Equal(invoice.ToString(), sent.GetProperty("invoice_id").GetString());
        Assert.False(string.IsNullOrEmpty(sent.GetProperty("invoice_number").GetString()));
        Assert.Equal(customer.ToString(), sent.GetProperty("customer_id").GetString());
        Assert.Equal("Debtor AG", sent.GetProperty("customer_name").GetString());
        Assert.Equal(JsonValueKind.Null, sent.GetProperty("fallback_method").ValueKind);
        var types = sent.GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()).ToArray();
        Assert.Contains("prepared", types);
        Assert.Contains("queued", types);
        Assert.Contains("transmitted", types);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("already_transmitted", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        var row = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal(sent.Id(), row.Id());
        Assert.Equal("submitted", row.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("events").ValueKind);
        var forInvoice = (await byInvoice.HubDataAsync()).EnumerateArray().Single();
        Assert.Equal(sent.Id(), forInvoice.Id());
        Assert.True(forInvoice.GetProperty("events").GetArrayLength() >= 3);
    }

    /// <summary>A customer who is not subscribed, or an invoice sent with force_fallback, goes through the fallback channel of the biller.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_UsesTheFallbackChannelWhenTheCustomerIsNotSubscribedOrItIsForced()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubFallback");
        using var client = owner;
        var biller = await client.CreateBillerAsync(body => body["fallback_channel"] = "postal_mod190");
        var first = await factory.AddIssuedEbillInvoiceAsync(client, customer);

        using var notSubscribed = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = first });
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        var second = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var forced = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = second, force_fallback = true });
        using var repeated = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = second });

        var unsubscribed = await notSubscribed.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("fallback_triggered", unsubscribed.GetProperty("status").GetString());
        Assert.Equal("postal_mod190", unsubscribed.GetProperty("fallback_method").GetString());
        Assert.NotEqual(JsonValueKind.Null, unsubscribed.GetProperty("fallback_executed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, unsubscribed.GetProperty("ebill_account_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, unsubscribed.GetProperty("transaction_id").ValueKind);
        var fallback = unsubscribed.GetProperty("events").EnumerateArray().Single(e => string.Equals(e.GetProperty("event_type").GetString(), "fallback_triggered", StringComparison.Ordinal));
        Assert.Equal("not_subscribed", fallback.GetProperty("payload").GetProperty("reason").GetString());
        Assert.StartsWith("FB-", fallback.GetProperty("payload").GetProperty("reference").GetString(), StringComparison.Ordinal);
        var forcedData = await forced.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("fallback_triggered", forcedData.GetProperty("status").GetString());
        Assert.Equal(
            "forced",
            forcedData.GetProperty("events").EnumerateArray().Single(e => string.Equals(e.GetProperty("event_type").GetString(), "fallback_triggered", StringComparison.Ordinal)).GetProperty("payload").GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
    }

    /// <summary>An invoice that is not issued is refused on both routes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_RefusesAnInvoiceThatIsNotIssued()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubDraft");
        using var client = owner;
        var biller = await client.CreateBillerAsync();
        // Every other invoice is posted as soon as it is created; a proforma is never issued
        var draft = Guid.Parse((await client.CreateInvoiceAsync(customer, "proforma")).Id());

        using var fallback = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = draft });
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        using var network = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = draft });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, fallback.StatusCode);
        Assert.Equal("ebill_hub_invoice_not_issued", (await fallback.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, network.StatusCode);
    }

    /// <summary>The request and the biller profile are checked before anything is sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_ValidatesTheRequestAndTheBiller()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubDispatchInvalid");
        using var client = owner;
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);

        using var noBiller = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        var inactive = await client.CreateBillerAsync(body => body["active"] = false);
        using var inactiveDefault = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        using var inactiveChosen = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice, biller_profile_id = inactive });
        var malformed = await client.CreateBillerAsync(body => body["biller_id"] = "123");
        using var malformedBiller = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice, biller_profile_id = malformed });
        using var empty = await client.PostJsonAsync(Transmissions + "/dispatch", new { });
        using var typed = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = "x", force_fallback = "maybe" });
        var valid = await client.CreateBillerAsync();
        using var unknownInvoice = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = Guid.NewGuid(), biller_profile_id = valid });
        using var unknownBiller = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice, biller_profile_id = Guid.NewGuid() });

        Assert.Equal("ebill_hub_no_biller", (await noBiller.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ebill_hub_no_biller", (await inactiveDefault.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ebill_hub_biller_inactive", (await inactiveChosen.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ebill_hub_biller_id_invalid", (await malformedBiller.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await empty.ReadJsonAsync()).HasError("invoice_id"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("invoice_id") && typedBody.HasError("force_fallback"));
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.True((await unknownBiller.ReadJsonAsync()).HasError("biller_profile_id"));
    }

    /// <summary>The synchronization applies what the network reports, counts what it cannot read, and leaves settled transmissions alone.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_AppliesWhatTheNetworkReports()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubSync");
        using var client = owner;
        var biller = await client.CreateBillerAsync();
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var dispatched = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        var sent = await dispatched.HubDataAsync(HttpStatusCode.Created);

        using var quiet = await client.PostJsonAsync(Transmissions + "/sync", new { });
        var target = new EbillGatewayTarget(Guid.NewGuid(), "rest_json_xml", ApiBaseUrl: null, ClientId: null, ClientSecret: string.Empty);
        await factory.Services.GetRequiredService<SandboxEbillGateway>().RecallAsync(target, sent.GetProperty("transaction_id").GetString()!, CancellationToken.None);
        using var recalled = await client.PostJsonAsync(Transmissions + "/sync", new { });
        using var settled = await client.PostJsonAsync(Transmissions + "/sync", new { });
        var row = await factory.ReadRowAsync<EbillTransmission>(Guid.Parse(sent.Id()));

        var idle = await quiet.HubDataAsync();
        Assert.Equal(1, idle.GetProperty("checked").GetInt32());
        Assert.Equal(0, idle.GetProperty("updated").GetInt32());
        Assert.Equal(0, idle.GetProperty("failed").GetInt32());
        var applied = await recalled.HubDataAsync();
        Assert.Equal(1, applied.GetProperty("checked").GetInt32());
        Assert.Equal(1, applied.GetProperty("updated").GetInt32());
        Assert.Equal(EbillTransmissionStatuses.Cancelled, row.Status);
        Assert.Equal(0, (await settled.HubDataAsync()).GetProperty("checked").GetInt32());
    }

    /// <summary>A transmission whose biller profile is gone, or whose transaction the network does not know, is counted as failed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_CountsWhatItCannotRead()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubSyncFailed");
        using var client = owner;
        var biller = await factory.AddBillerRowAsync(world.Tenant);
        _ = await factory.AddOpenTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), Guid.NewGuid(), "SBX-ORPHAN");
        _ = await factory.AddOpenTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), biller, "SBX-UNKNOWN");

        using var response = await client.PostJsonAsync(Transmissions + "/sync", new { });

        var data = await response.HubDataAsync();
        Assert.Equal(2, data.GetProperty("checked").GetInt32());
        Assert.Equal(0, data.GetProperty("updated").GetInt32());
        Assert.Equal(2, data.GetProperty("failed").GetInt32());
    }

    /// <summary>An invoice that does not exist has no transmissions to list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ByInvoice_IsNotFoundForAMissingInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubByInvoice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Transmissions}/by-invoice/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>The routes need a session and the module, the writes need write access, and another company's transmissions are not listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmissions_AreProtected()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubTransmissionsAccess");
        using var ownerClient = owner;
        var deniedEmail = await factory.AddHubDeniedMemberAsync(world.Tenant);
        var invoice = await factory.AddIssuedEbillInvoiceAsync(ownerClient, customer);
        _ = await ownerClient.CreateBillerAsync();
        using var sent = await ownerClient.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        _ = await sent.HubDataAsync(HttpStatusCode.Created);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var other = await factory.SeedInvoicingWorldAsync("HubTransmissionsOther");
        using var outsider = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Transmissions);
        using var forbidden = await denied.GetAtAsync(Transmissions);
        using var forbiddenByInvoice = await denied.GetAtAsync($"{Transmissions}/by-invoice/{invoice}");
        using var forbiddenDispatch = await denied.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        using var readOnlyDispatch = await reader.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        using var readOnlySync = await reader.PostJsonAsync(Transmissions + "/sync", new { });
        using var read = await reader.GetAtAsync(Transmissions);
        using var otherList = await outsider.GetAtAsync(Transmissions);
        using var otherInvoice = await outsider.GetAtAsync($"{Transmissions}/by-invoice/{invoice}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenByInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDispatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDispatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlySync.StatusCode);
        Assert.Equal(1, (await read.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await otherList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, otherInvoice.StatusCode);
    }
}
