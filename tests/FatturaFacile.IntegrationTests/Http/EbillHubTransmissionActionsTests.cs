// <copyright file="EbillHubTransmissionActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Showing, sending through the fallback channel and redispatching a transmission of the eBill hub, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EbillHubTransmissionActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Transmissions = EbillHubTestSupport.Root + "/transmissions";
    private const string Recipients = EbillHubTestSupport.Root + "/recipients";

    /// <summary>A transmission is shown with its trail, and one that is not the hub's, or does not exist, is not found.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Show_ReturnsTheTransmissionWithItsTrail()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubShow");
        using var client = owner;
        var biller = await client.CreateBillerAsync();
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var dispatched = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        var sent = await dispatched.HubDataAsync(HttpStatusCode.Created);
        var swiss = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), billerProfile: null, EbillTransmissionStatuses.Queued);

        using var shown = await client.GetAtAsync($"{Transmissions}/{sent.Id()}");
        using var unknown = await client.GetAtAsync($"{Transmissions}/{Guid.NewGuid()}");
        using var notTheHubs = await client.GetAtAsync($"{Transmissions}/{swiss}");

        var data = await shown.HubDataAsync();
        Assert.Equal(sent.Id(), data.Id());
        Assert.Equal(biller, data.GetProperty("biller_profile_id").GetString());
        Assert.Equal("Swiss Biller AG", data.GetProperty("biller_name").GetString());
        Assert.Equal("fallback_triggered", data.GetProperty("status").GetString());
        Assert.Contains("fallback_triggered", EventTypes(data));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notTheHubs.StatusCode);
    }

    /// <summary>An open transmission goes through the fallback channel of its biller, once.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Fallback_SendsAnOpenTransmissionThroughTheFallbackChannel()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubFallbackAction");
        using var client = owner;
        var biller = await client.CreateBillerAsync(body => body["fallback_channel"] = "postal_mod190");
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        using var dispatched = await client.PostJsonAsync(Transmissions + "/dispatch", new { invoice_id = invoice });
        var sent = await dispatched.HubDataAsync(HttpStatusCode.Created);

        using var fallback = await client.PostJsonAsync($"{Transmissions}/{sent.Id()}/fallback", new { });
        using var again = await client.PostJsonAsync($"{Transmissions}/{sent.Id()}/fallback", new { });

        var data = await fallback.HubDataAsync();
        Assert.Equal("submitted", sent.GetProperty("status").GetString());
        Assert.Equal("fallback_triggered", data.GetProperty("status").GetString());
        Assert.Equal("postal_mod190", data.GetProperty("fallback_method").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("fallback_executed_at").ValueKind);
        var entry = data.GetProperty("events").EnumerateArray().Single(e => string.Equals(e.GetProperty("event_type").GetString(), "fallback_triggered", StringComparison.Ordinal));
        Assert.Equal("requested", entry.GetProperty("payload").GetProperty("reason").GetString());
        Assert.StartsWith("FB-", entry.GetProperty("payload").GetProperty("reference").GetString(), StringComparison.Ordinal);
        var repeated = await again.HubDataAsync();
        Assert.Equal(data.GetProperty("fallback_executed_at").GetString(), repeated.GetProperty("fallback_executed_at").GetString());
        Assert.Equal(EventTypes(data).Length, EventTypes(repeated).Length);
    }

    /// <summary>A transmission the debtor approved or paid is not sent through the fallback channel, and one without a biller profile cannot be.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Fallback_IsRefusedWhenItCannotHappen()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubFallbackRefused");
        using var client = owner;
        var biller = Guid.Parse(await client.CreateBillerAsync());
        var approved = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted, EbillTransmissionStatuses.ApprovedByDebtor);
        var paid = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted, EbillTransmissionStatuses.PaidReconciled);
        var orphan = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), Guid.NewGuid(), EbillTransmissionStatuses.Queued);

        using var approvedResponse = await client.PostJsonAsync($"{Transmissions}/{approved}/fallback", new { });
        using var paidResponse = await client.PostJsonAsync($"{Transmissions}/{paid}/fallback", new { });
        using var orphanResponse = await client.PostJsonAsync($"{Transmissions}/{orphan}/fallback", new { });
        using var unknown = await client.PostJsonAsync($"{Transmissions}/{Guid.NewGuid()}/fallback", new { });

        Assert.Equal(HttpStatusCode.Conflict, approvedResponse.StatusCode);
        Assert.Equal("ebill_hub_fallback_not_allowed", (await approvedResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, paidResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, orphanResponse.StatusCode);
        Assert.Equal("ebill_hub_biller_not_found", (await orphanResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A rejected, failed or cancelled transmission is sent again as a new one, which goes through the fallback channel or the network like any dispatch.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Redispatch_SendsTheInvoiceAgain()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubRedispatch");
        using var client = owner;
        var biller = Guid.Parse(await client.CreateBillerAsync());
        var rejectedInvoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        var failedInvoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        var cancelledInvoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);
        var rejected = await factory.AddTransmissionAsync(world.Tenant, rejectedInvoice, biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted, EbillTransmissionStatuses.RejectedByDebtor);
        var failed = await factory.AddTransmissionAsync(world.Tenant, failedInvoice, biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.FailedTechnical);
        var cancelled = await factory.AddTransmissionAsync(world.Tenant, cancelledInvoice, biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Cancelled);

        using var fromRejected = await client.PostJsonAsync($"{Transmissions}/{rejected}/redispatch", new { });
        using var fromRejectedAgain = await client.PostJsonAsync($"{Transmissions}/{rejected}/redispatch", new { });
        using var lookup = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        _ = await lookup.HubDataAsync();
        using var fromFailed = await client.PostJsonAsync($"{Transmissions}/{failed}/redispatch", new { });
        using var fromCancelled = await client.PostJsonAsync($"{Transmissions}/{cancelled}/redispatch", new { });

        var viaFallback = await fromRejected.HubDataAsync();
        Assert.NotEqual(rejected.ToString(), viaFallback.Id());
        Assert.Equal(rejectedInvoice.ToString(), viaFallback.GetProperty("invoice_id").GetString());
        Assert.Equal(biller.ToString(), viaFallback.GetProperty("biller_profile_id").GetString());
        Assert.Equal("fallback_triggered", viaFallback.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, fromRejectedAgain.StatusCode);
        Assert.Equal("already_transmitted", (await fromRejectedAgain.ReadJsonAsync()).GetProperty("code").GetString());
        var viaNetwork = await fromFailed.HubDataAsync();
        Assert.Equal("submitted", viaNetwork.GetProperty("status").GetString());
        Assert.NotEqual(failed.ToString(), viaNetwork.Id());
        Assert.Contains("transmitted", EventTypes(viaNetwork));
        Assert.Equal("submitted", (await fromCancelled.HubDataAsync()).GetProperty("status").GetString());
    }

    /// <summary>A transmission that is still running cannot be sent again, and a biller that cannot send refuses the new one.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Redispatch_IsRefusedWhenItCannotHappen()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubRedispatchRefused");
        using var client = owner;
        var biller = Guid.Parse(await client.CreateBillerAsync());
        var inactive = Guid.Parse(await client.CreateBillerAsync(body => body["active"] = false));
        var running = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.Transmitted);
        var stopped = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(client, customer), inactive, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.FailedTechnical);

        using var runningResponse = await client.PostJsonAsync($"{Transmissions}/{running}/redispatch", new { });
        using var stoppedResponse = await client.PostJsonAsync($"{Transmissions}/{stopped}/redispatch", new { });
        using var unknown = await client.PostJsonAsync($"{Transmissions}/{Guid.NewGuid()}/redispatch", new { });

        Assert.Equal(HttpStatusCode.Conflict, runningResponse.StatusCode);
        Assert.Equal("ebill_hub_redispatch_not_allowed", (await runningResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ebill_hub_biller_inactive", (await stoppedResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The routes need a session and the module, the writes need write access, and another company's transmissions are not found.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Actions_AreProtected()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubActionsAccess");
        using var ownerClient = owner;
        var biller = Guid.Parse(await ownerClient.CreateBillerAsync());
        var transmission = await factory.AddTransmissionAsync(world.Tenant, await factory.AddIssuedEbillInvoiceAsync(ownerClient, customer), biller, EbillTransmissionStatuses.Queued, EbillTransmissionStatuses.FailedTechnical);
        var deniedEmail = await factory.AddHubDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var other = await factory.SeedInvoicingWorldAsync("HubActionsOther");
        using var outsider = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync($"{Transmissions}/{transmission}");
        using var forbidden = await denied.GetAtAsync($"{Transmissions}/{transmission}");
        using var forbiddenFallback = await denied.PostJsonAsync($"{Transmissions}/{transmission}/fallback", new { });
        using var forbiddenRedispatch = await denied.PostJsonAsync($"{Transmissions}/{transmission}/redispatch", new { });
        using var readOnlyFallback = await reader.PostJsonAsync($"{Transmissions}/{transmission}/fallback", new { });
        using var readOnlyRedispatch = await reader.PostJsonAsync($"{Transmissions}/{transmission}/redispatch", new { });
        using var read = await reader.GetAtAsync($"{Transmissions}/{transmission}");
        using var foreignShow = await outsider.GetAtAsync($"{Transmissions}/{transmission}");
        using var foreignFallback = await outsider.PostJsonAsync($"{Transmissions}/{transmission}/fallback", new { });
        using var foreignRedispatch = await outsider.PostJsonAsync($"{Transmissions}/{transmission}/redispatch", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenFallback.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRedispatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyFallback.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyRedispatch.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFallback.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRedispatch.StatusCode);
    }

    private static string[] EventTypes(JsonElement transmission) =>
        [.. transmission.GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()!)];
}
