// <copyright file="IntercompanySettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Tests of the payment synchronisation, the netting, the reconciliation and the automatic mirroring.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntercompanySettlementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string AsOf = "2026-12-31";

    [Fact]
    public async Task PostingAndPaying_MirrorTheDocumentAndItsPayment()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcHook");
        using var owner = client;
        await owner.AddPartyLinksAsync(world);

        var invoice = await owner.CreateInvoiceAsync(world.Customer);
        var link = Assert.Single(await LinksAsync(world));
        _ = await owner.PayOkAsync(invoice.GetProperty("id").GetString()!, 122m);
        var paid = Assert.Single(await LinksAsync(world));
        var mirror = Assert.Single(await MirrorsAsync(world.Member));

        Assert.Equal("drafted", link.Status);
        Assert.Equal("paid", paid.PaymentStatus);
        Assert.Equal(122m, mirror.TotalPaid);
    }

    [Fact]
    public async Task SyncPayment_ClosesWithinTheTolerance_AndRefusesAMissingMirror()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcSync");
        using var owner = client;
        await owner.AddPartyLinksAsync(world);
        var invoice = await owner.CreateInvoiceAsync(world.Customer);
        var id = Assert.Single(await LinksAsync(world)).Id;
        _ = await owner.PayOkAsync(invoice.GetProperty("id").GetString()!, 121.5m);
        var path = $"{Root}/transactions/{id}/sync-payment";

        using var stale = await owner.PostAsJsonAsync(path, new { expected_version = 99 });
        var synced = await owner.PostIcAsync(path, new { });
        var unchanged = await owner.PostIcAsync(path, new { });
        _ = await owner.PostIcAsync($"{Root}/transactions/{id}/reverse", new { reason = "Not wanted any more" });
        using var gone = await owner.PostAsJsonAsync(path, new { });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/transactions/{Guid.NewGuid()}/sync-payment", new { });

        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal("paid", synced.GetProperty("payment_status").GetString());
        Assert.Equal("121.5000", synced.GetProperty("synced_paid_amount").GetString());
        Assert.Equal("0.5000", synced.GetProperty("paid_variance").GetString());
        Assert.Equal(synced.GetProperty("version").GetInt32(), unchanged.GetProperty("version").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, gone.StatusCode);
        Assert.Equal("mirror_not_available", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Netting_IsProposedAppliedAndCancelled()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcNet");
        using var owner = client;
        await owner.AddPartyLinksAsync(world);
        await AddReverseDirectionAsync(owner, world);
        _ = await factory.AddPostedInvoiceAsync(world, "IC-N1");
        _ = await AddMemberInvoiceAsync(world, "IC-N2");
        _ = await owner.PostIcAsync($"{Root}/groups/{world.Group}/transactions/scan", new { });
        var path = $"{Root}/groups/{world.Group}/netting";
        var body = new { entity_a_tenant_id = world.Parent, entity_b_tenant_id = world.Member, as_of_date = AsOf };

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var same = await owner.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Parent, entity_b_tenant_id = world.Parent, as_of_date = AsOf });
        var first = await owner.PostIcAsync(path, body, HttpStatusCode.Created);
        var second = await owner.PostIcAsync(path, body, HttpStatusCode.Created);
        var confirmed = await owner.PostIcAsync($"{Root}/netting/{first.GetProperty("id").GetString()}/confirm", new { });
        using var again = await owner.PostAsJsonAsync($"{Root}/netting/{first.GetProperty("id").GetString()}/confirm", new { });
        using var stale = await owner.PostAsJsonAsync($"{Root}/netting/{second.GetProperty("id").GetString()}/confirm", new { });
        var cancelled = await owner.PostIcAsync($"{Root}/netting/{second.GetProperty("id").GetString()}/cancel", new { reason = "Outdated proposal" });
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/netting/{first.GetProperty("id").GetString()}"));
        var drafts = await DataAsync(await owner.GetAtAsync(path + "?status=cancelled"));

        Assert.True((await empty.ReadJsonAsync()).HasError("entity_a_tenant_id"));
        Assert.Equal("same_entity", (await same.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("122.0000", first.GetProperty("receivable_total").GetString());
        Assert.Equal("61.0000", first.GetProperty("payable_total").GetString());
        Assert.Equal("61.0000", first.GetProperty("net_amount").GetString());
        Assert.Equal("b_pays_a", first.GetProperty("net_direction").GetString());
        Assert.Equal("confirmed", confirmed.GetProperty("status").GetString());
        Assert.Equal("netting_not_draft", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("stale_version", (await stale.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(2, shown.GetProperty("items").GetArrayLength());
        Assert.Equal(1, drafts.GetArrayLength());
        Assert.Equal(61m, Assert.Single(await MirrorsAsync(world.Member)).TotalPaid);
    }

    [Fact]
    public async Task Netting_IsRefusedWhenTheGroupHasItOff()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcNetOff");
        using var owner = client;
        using var saved = await owner.PutJsonAsync($"{Root}/groups/{world.Group}/settings", new { mirror_mode = "draft", auto_mirror = false, sync_payments = false, netting_enabled = false, amount_tolerance = "1", date_tolerance_days = 5, default_standard = "ifrs10" });

        using var refused = await owner.PostAsJsonAsync($"{Root}/groups/{world.Group}/netting", new { entity_a_tenant_id = world.Parent, entity_b_tenant_id = world.Member, as_of_date = AsOf });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("netting_disabled", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Reconciliation_FindsAnomalies_AndTakesManualActions()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcRec");
        using var owner = client;
        await owner.AddPartyLinksAsync(world);
        _ = await factory.AddPostedInvoiceAsync(world, "IC-R1");
        _ = await owner.PostIcAsync($"{Root}/groups/{world.Group}/transactions/scan", new { });
        _ = await factory.AddPostedInvoiceAsync(world, "IC-R2");
        var orphan = (await factory.AddPassiveInvoiceAsync(world.Member, world.Supplier, new PassiveInvoiceSeed { Number = "ORPHAN-1", Net = 40m })).Id;
        var path = $"{Root}/groups/{world.Group}/reconciliation/batches";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        var run = await owner.PostIcAsync(path, new { as_of_date = AsOf }, HttpStatusCode.Created);
        var batch = $"{Root}/reconciliation/batches/{run.GetProperty("id").GetString()}";
        var shown = await DataAsync(await owner.GetAtAsync(batch));
        var filtered = await DataAsync(await owner.GetAtAsync(batch + "?anomaly_type=timing&status=unmatched"));
        var items = shown.GetProperty("items").EnumerateArray().ToList();
        var draft = items.Single(i => string.Equals(Number(i), "IC-R1", StringComparison.Ordinal));
        var missing = items.Single(i => string.Equals(Number(i), "IC-R2", StringComparison.Ordinal));
        var alone = items.Single(i => i.GetProperty("a_document_number").ValueKind == JsonValueKind.Null);
        static string On(JsonElement row, string action) => $"{Root}/reconciliation/items/{row.GetProperty("id").GetString()}/{action}";

        using var noCounterpart = await owner.PostAsJsonAsync(On(missing, "match"), new { counterpart_document_id = Guid.NewGuid() });
        using var taken = await owner.PostAsJsonAsync(On(missing, "match"), new { counterpart_document_id = draft.GetProperty("b_document_id").GetGuid() });
        using var noSource = await owner.PostAsJsonAsync(On(alone, "match"), new { counterpart_document_id = orphan });
        var matched = await owner.PostIcAsync(On(missing, "match"), new { counterpart_document_id = orphan });
        var unmatched = await owner.PostIcAsync(On(missing, "unmatch"), new { });
        var disputed = await owner.PostIcAsync(On(missing, "dispute"), new { reason = "Not received" });
        var adjusted = await owner.PostIcAsync(On(draft, "adjust"), new { reason = "Rounded off", adjustment_amount = "1.25" });
        using var closed = await owner.PostAsJsonAsync(On(draft, "write-off"), new { reason = "Too late now" });
        var writtenOff = await owner.PostIcAsync(On(missing, "write-off"), new { reason = "Given up" });
        using var reopen = await owner.PostAsJsonAsync(On(missing, "unmatch"), new { });
        var listed = await DataAsync(await owner.GetAtAsync(path));
        var matrix = await DataAsync(await owner.GetAtAsync($"{Root}/groups/{world.Group}/reconciliation/matrix?as_of_date={AsOf}"));

        Assert.True((await empty.ReadJsonAsync()).HasError("as_of_date"));
        Assert.Equal(3, run.GetProperty("totals").GetProperty("items").GetInt32());
        Assert.Equal("mirror_draft", draft.GetProperty("anomaly_reason").GetString());
        Assert.Equal("missing_in_counterparty", missing.GetProperty("anomaly_reason").GetString());
        Assert.Equal("missing_in_issuer", alone.GetProperty("anomaly_reason").GetString());
        Assert.Equal(1, filtered.GetProperty("items").GetArrayLength());
        Assert.Equal("counterpart_missing", (await noCounterpart.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("counterpart_taken", (await taken.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("item_without_source", (await noSource.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("manual", matched.GetProperty("match_kind").GetString());
        Assert.Equal("unmatched_by_user", unmatched.GetProperty("anomaly_reason").GetString());
        Assert.Equal("disputed", disputed.GetProperty("status").GetString());
        Assert.Equal("1.2500", adjusted.GetProperty("adjustment_amount").GetString());
        Assert.Equal("item_closed", (await closed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("written_off", writtenOff.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, reopen.StatusCode);
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("EUR", matrix.GetProperty("currency").GetString());
        Assert.Equal("244.0000", matrix.GetProperty("cells")[0].GetProperty("receivable_a").GetString());
        Assert.Equal("difference", matrix.GetProperty("cells")[0].GetProperty("status").GetString());
    }

    private static string? Number(JsonElement item) => item.GetProperty("a_document_number").GetString();

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private Task<List<PassiveInvoice>> MirrorsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<PassiveInvoice>().IgnoreQueryFilters().Where(p => p.TenantId == tenant).ToListAsync());

    private Task<List<IntercompanyTransactionLink>> LinksAsync(IntercompanyWorld world) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<IntercompanyTransactionLink>().IgnoreQueryFilters().Where(l => l.GroupId == Guid.Parse(world.Group)).ToListAsync());

    private async Task AddReverseDirectionAsync(HttpClient owner, IntercompanyWorld world)
    {
        var customer = await factory.AddPartyContactAsync(world.Member, Domain.Crm.ContactTypes.Customer, "Parent as customer");
        var supplier = await factory.AddPartyContactAsync(world.Parent, Domain.Crm.ContactTypes.Supplier, "Member as supplier");
        _ = await owner.PostIcAsync($"{Root}/groups/{world.Group}/party-links", PartyLink(world.Member, world.Parent, customer, "customer"), HttpStatusCode.Created);
        _ = await owner.PostIcAsync($"{Root}/groups/{world.Group}/party-links", PartyLink(world.Parent, world.Member, supplier, "supplier"), HttpStatusCode.Created);
    }

    private Task<Guid> AddMemberInvoiceAsync(IntercompanyWorld world, string number) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var customer = await ctx.Set<IntercompanyPartyLink>().IgnoreQueryFilters()
                .Where(p => p.GroupId == Guid.Parse(world.Group) && p.EntityTenantId == world.Member && p.Role == "customer")
                .Select(p => p.ContactId)
                .SingleAsync();
            var invoice = new Invoice(customer, number, InvoiceTypes.Standard, new DateOnly(2026, 3, 10), "EUR");
            invoice.AssignTenant(world.Member);
            invoice.SetTotals(50m, 0m, 50m, 11m, 61m);
            invoice.Approve();
            invoice.Issue(DateTime.UtcNow, null);
            _ = ctx.Invoices.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
}
