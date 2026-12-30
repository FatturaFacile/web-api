// <copyright file="PayablesItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PayablesItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task List_SyncsTheInvoicesAndAppliesTheFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.AddContactAsync(world.Tenant, "Other supplier", ContactTypes.Supplier);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, other, new PassiveInvoiceSeed { Number = "OTHER-1", Net = 50m });

        var all = await http.ListPayablesAsync();
        var ofSupplier = await http.ListPayablesAsync($"?supplier_id={other}");
        var open = await http.ListPayablesAsync("?status=open");
        var blocked = await http.ListPayablesAsync("?status=blocked");
        var xml = await http.ListPayablesAsync("?document_type=xml_invoice&currency=EUR");
        var qr = await http.ListPayablesAsync("?document_type=qr_bill");
        var creditNotes = await http.ListPayablesAsync("?document_type=credit_note");
        var searched = await http.ListPayablesAsync("?search=other-1");
        var openOnly = await http.ListPayablesAsync("?open_only=true&skonto_only=false");
        var window = await http.ListPayablesAsync("?due_from=2000-01-01&due_to=2099-01-01");
        var narrow = await http.ListPayablesAsync("?due_from=2026-04-05&due_to=2026-04-05");
        var sorted = await http.ListPayablesAsync("?sort_by=due_date");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(1, ofSupplier.GetArrayLength());
        Assert.Equal(3, open.GetArrayLength());
        Assert.Equal(0, blocked.GetArrayLength());
        Assert.Equal(3, xml.GetArrayLength());
        Assert.Equal(0, qr.GetArrayLength());
        Assert.Equal(0, creditNotes.GetArrayLength());
        Assert.Equal(1, searched.GetArrayLength());
        Assert.Equal(3, openOnly.GetArrayLength());
        Assert.Equal(3, window.GetArrayLength());
        Assert.Equal(3, narrow.GetArrayLength());
        Assert.Equal(3, sorted.GetArrayLength());
        var first = ofSupplier.EnumerateArray().First();
        Assert.Equal(("OTHER-1", "open", "xml_invoice", "EUR"), (first.GetProperty("document_number").GetString(), first.GetProperty("status").GetString(), first.GetProperty("document_type").GetString(), first.GetProperty("currency").GetString()));
        Assert.Equal((61m, 61m), (first.GetProperty("original_amount").AsDecimal(), first.GetProperty("open_amount").AsDecimal()));
        Assert.Equal(other.ToString(), first.GetProperty("supplier_id").GetString());
    }

    [Fact]
    public async Task List_PagesTheResultWithTheGridQuery()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiPage", invoices: 3);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Root + "/items?per_page=2&page=2");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, body.GetProperty("data").GetArrayLength());
        Assert.Equal(JsonValueKind.Object, body.GetProperty("meta").ValueKind);
    }

    [Fact]
    public async Task List_RejectsInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiListBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Root + "/items?supplier_id=abc&status=nope&document_type=x&currency=EU&skonto_only=maybe&open_only=maybe&due_from=bad&per_page=0&page=0&search=" + new string('x', 101));
        var body = await response.ReadJsonAsync();
        using var order = await http.GetAtAsync(Root + "/items?due_from=2026-03-01&due_to=2026-01-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "supplier_id", "status", "document_type", "currency", "skonto_only", "open_only", "due_from", "per_page", "page", "search" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, order.StatusCode);
    }

    [Fact]
    public async Task Summary_TotalsTheOpenInvoices()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiSummary");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.FirstPayableIdAsync();
        using var blocked = await http.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "dispute", reason = "Wrong price" });

        var summary = await ReadDataAsync(http, Root + "/items/summary?currency=eur");
        var inChf = await ReadDataAsync(http, Root + "/items/summary");

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal(("EUR", 1), (summary.GetProperty("currency").GetString(), summary.GetProperty("blocked_count").GetInt32()));
        Assert.Equal(366m, summary.GetProperty("total_open").AsDecimal());
        Assert.Equal(366m, summary.GetProperty("total_overdue").AsDecimal());
        Assert.Equal(0m, summary.GetProperty("skonto_savings").AsDecimal());
        Assert.Equal(("CHF", 0m), (inChf.GetProperty("currency").GetString(), inChf.GetProperty("total_open").AsDecimal()));
    }

    [Fact]
    public async Task Show_ReturnsTheItemWithItsHistoryAndAnswers404()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.FirstPayableIdAsync();
        using var blocked = await http.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "block", reason = "Awaiting credit note" });

        var item = await ReadDataAsync(http, $"{Root}/items/{id}");
        using var missing = await http.GetAtAsync($"{Root}/items/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal("blocked", item.GetProperty("status").GetString());
        Assert.Equal("Awaiting credit note", item.GetProperty("block_reason").GetString());
        var history = Assert.Single(item.GetProperty("block_history").EnumerateArray());
        Assert.Equal(("block", "Awaiting credit note"), (history.GetProperty("kind").GetString(), history.GetProperty("reason").GetString()));
        Assert.Equal(world.Supplier.ToString(), item.GetProperty("supplier_id").GetString());
        Assert.Equal("CH9300762011623852957", item.GetProperty("supplier_iban").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Block_PutsTheItemOnHoldAndRejectsBadRequests()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiBlock");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.FirstPayableIdAsync();
        var path = $"{Root}/items/{id}/block";

        using var disputed = await http.PostAsJsonAsync(path, new { kind = "dispute", reason = "Wrong price" });
        var item = (await disputed.ReadJsonAsync()).GetProperty("data");
        using var again = await http.PostAsJsonAsync(path, new { kind = "block", reason = "Again" });
        using var noKind = await http.PostAsJsonAsync(path, new { reason = "Why" });
        using var badKind = await http.PostAsJsonAsync(path, new { kind = "pause", reason = "Why" });
        using var noReason = await http.PostAsJsonAsync(path, new { kind = "block" });
        using var shortReason = await http.PostAsJsonAsync(path, new { kind = "block", reason = "ab" });
        using var longReason = await http.PostAsJsonAsync(path, new { kind = "block", reason = new string('x', 1001) });
        using var wrongType = await http.PostAsJsonAsync(path, new { kind = 1, reason = true });
        using var missing = await http.PostAsJsonAsync($"{Root}/items/{Guid.NewGuid()}/block", new { kind = "block", reason = "Check" });

        Assert.Equal(HttpStatusCode.OK, disputed.StatusCode);
        Assert.Equal("disputed", item.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        foreach (var response in new[] { noKind, badKind, noReason, shortReason, longReason, wrongType })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Block_OfASettledItem_IsRefused()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiSettled", invoices: 0);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "PAID-1", Net = 100m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.FirstPayableIdAsync();

        // Only what was still to be paid gets an item, so the invoice is settled after the item exists
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.PassiveInvoices.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(p => p.Id == invoice.Id);
            stored.ApplyPaid(122m);
            return await ctx.SaveChangesAsync();
        });

        using var response = await http.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "block", reason = "Too late" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Release_LiftsTheHold()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiRelease");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.FirstPayableIdAsync();
        using var notHeld = await http.PostAsJsonAsync($"{Root}/items/{id}/release", new { reason = "Nothing to lift" });
        using var blocked = await http.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "dispute", reason = "Wrong price" });

        using var noReason = await http.PostAsJsonAsync($"{Root}/items/{id}/release", new { });
        using var released = await http.PostAsJsonAsync($"{Root}/items/{id}/release", new { reason = "Credit note received" });
        var item = (await released.ReadJsonAsync()).GetProperty("data");
        using var missing = await http.PostAsJsonAsync($"{Root}/items/{Guid.NewGuid()}/release", new { reason = "Check" });

        Assert.Equal(HttpStatusCode.Conflict, notHeld.StatusCode);
        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal("open", item.GetProperty("status").GetString());
        Assert.Equal(2, item.GetProperty("block_history").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Release_OfAnItemReservedByARun_GoesBackToTheBatch()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiReleaseRun");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var batch = await http.CreateBatchIdAsync();
        var id = await http.FirstPayableIdAsync();
        using var blocked = await http.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "block", reason = "Check" });

        using var released = await http.PostAsJsonAsync($"{Root}/items/{id}/release", new { reason = "Checked" });
        var item = (await released.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal("in_batch", item.GetProperty("status").GetString());
        Assert.Equal(batch, item.GetProperty("batch_id").GetString());
    }
}
