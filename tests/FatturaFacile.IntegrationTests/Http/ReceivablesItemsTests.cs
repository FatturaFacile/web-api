// <copyright file="ReceivablesItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesItemsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task List_SyncsTheInvoicesAndAppliesTheFilters()
    {
        var (client, world, acme) = await factory.SeedReceivablesAsync("RiList", invoices: 2);
        using var http = client;
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        _ = await factory.SeedDraftInvoiceAsync(world.Tenant, beta, approved: true);
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        var all = await http.ListItemsAsync();
        var ofAcme = await http.ListItemsAsync($"?customer_id={acme}");
        var overdue = await http.ListItemsAsync("?status=overdue");
        var open = await http.ListItemsAsync("?status=open");
        var openOnly = await http.ListItemsAsync("?open_only=1");
        var invoices = await http.ListItemsAsync("?document_type=invoice&currency=EUR");
        var debitNotes = await http.ListItemsAsync("?document_type=debit_note");
        var current = await http.ListItemsAsync("?bucket=current");
        var unknownBucket = await http.ListItemsAsync("?bucket=nope");
        var dueWindow = await http.ListItemsAsync("?due_from=2000-01-01&due_to=2099-01-01&issued_from=2000-01-01&issued_to=2099-01-01");
        var paged = await http.ListItemsAsync("?per_page=1");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(2, ofAcme.GetArrayLength());
        Assert.Equal(3, overdue.GetArrayLength());
        Assert.Equal(0, open.GetArrayLength());
        Assert.Equal(3, openOnly.GetArrayLength());
        Assert.Equal(3, invoices.GetArrayLength());
        Assert.Equal(0, debitNotes.GetArrayLength());
        Assert.Equal(0, current.GetArrayLength());
        Assert.Equal(0, unknownBucket.GetArrayLength());
        Assert.Equal(3, dueWindow.GetArrayLength());
        Assert.InRange(paged.GetArrayLength(), 1, 3);
        var first = all.EnumerateArray().First();
        Assert.Equal((122m, 122m, 0m), (first.GetProperty("original_amount").AsDecimal(), first.GetProperty("open_amount").AsDecimal(), first.GetProperty("settled_amount").AsDecimal()));
        Assert.Equal(("overdue", "open", "invoice"), (first.GetProperty("status").GetString(), first.GetProperty("stored_status").GetString(), first.GetProperty("document_type").GetString()));
        Assert.True(first.GetProperty("days_past_due").GetInt32() > 0);
    }

    [Fact]
    public async Task List_RejectsInvalidFilters()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiListBad");
        using var http = client;

        using var response = await http.GetAtAsync(Root + "/items?customer_id=" + Guid.NewGuid() + "&status=nope&document_type=x&currency=EU&open_only=maybe&due_from=bad&issued_from=2026-03-01&issued_to=2026-01-01");
        var body = await response.ReadJsonAsync();
        using var notUuid = await http.GetAtAsync(Root + "/items?customer_id=abc");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "customer_id", "status", "document_type", "currency", "open_only", "due_from", "issued_to" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notUuid.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheItemWithItsAllocationsAndAnswers404()
    {
        var (client, world, _) = await factory.SeedReceivablesAsync("RiShow");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        using var allocated = await http.AllocateAsync(id, 22m);
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        using var show = await http.GetAtAsync($"{Root}/items/{id}");
        var item = (await show.ReadJsonAsync()).GetProperty("data");
        using var missing = await http.GetAtAsync($"{Root}/items/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, allocated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(1, item.GetProperty("allocations").GetArrayLength());
        Assert.Equal(("partially_paid", 100m), (item.GetProperty("stored_status").GetString(), item.GetProperty("open_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Dispute_OpensAndClosesTheDispute()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiDispute");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        var path = $"{Root}/items/{id}/dispute";

        using var open = await http.PostAsJsonAsync(path, new { disputed = true, reason = "Wrong price" });
        var disputed = (await open.ReadJsonAsync()).GetProperty("data");
        using var close = await http.PostAsJsonAsync(path, new { disputed = false });
        var released = (await close.ReadJsonAsync()).GetProperty("data");
        using var noFlag = await http.PostAsJsonAsync(path, new { reason = "x" });
        using var noReason = await http.PostAsJsonAsync(path, new { disputed = true });
        using var longReason = await http.PostAsJsonAsync(path, new { disputed = true, reason = new string('x', 501) });
        using var wrongType = await http.PostAsJsonAsync(path, new { disputed = "yes" });
        using var missing = await http.PostAsJsonAsync($"{Root}/items/{Guid.NewGuid()}/dispute", new { disputed = true, reason = "x" });

        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        Assert.Equal(("disputed", "Wrong price"), (disputed.GetProperty("status").GetString(), disputed.GetProperty("dispute_reason").GetString()));
        Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        Assert.NotEqual("disputed", released.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, released.GetProperty("dispute_reason").ValueKind);
        Assert.True((await noFlag.ReadJsonAsync()).HasError("disputed"));
        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await longReason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Allocate_RecordsTheAllocationsAndReverseUndoesThem()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiAllocate");
        using var http = client;
        var id = await http.FirstItemIdAsync();

        using var allocate = await http.AllocateAsync(id, 22m);
        var result = (await allocate.ReadJsonAsync()).GetProperty("data");
        var allocation = result.GetProperty("allocations")[0];
        var allocationId = allocation.Id();
        using var reverse = await http.PostAsJsonAsync($"{Root}/allocations/{allocationId}/reverse", new { });
        var reversed = (await reverse.ReadJsonAsync()).GetProperty("data");
        using var again = await http.PostAsJsonAsync($"{Root}/allocations/{allocationId}/reverse", new { });
        using var missing = await http.PostAsJsonAsync($"{Root}/allocations/{Guid.NewGuid()}/reverse", new { });
        var after = await http.ListItemsAsync();

        Assert.Equal(HttpStatusCode.Created, allocate.StatusCode);
        Assert.Equal(1, result.GetProperty("items").GetArrayLength());
        Assert.Equal((22m, "payment", "BANK-1"), (allocation.GetProperty("amount").AsDecimal(), allocation.GetProperty("source_type").GetString(), allocation.GetProperty("source_reference").GetString()));
        Assert.Equal(100m, result.GetProperty("items")[0].GetProperty("open_amount").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, reverse.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, reversed.GetProperty("reversed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("allocation"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(122m, after.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task Allocate_RejectsInvalidBodiesWithoutRecordingAnything()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiAllocateBad");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        const string path = Root + "/allocations";

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var none = await http.PostAsJsonAsync(path, new { allocations = Array.Empty<object>() });
        using var lines = await http.PostAsJsonAsync(path, new
        {
            allocations = new object[]
            {
                new { receivable_item_id = Guid.NewGuid(), type = "gift", amount = 0, value_date = "2026-06-01" },
                new { receivable_item_id = id, type = "payment", amount = 1.234m },
                new { receivable_item_id = "nope", amount = "x", value_date = "bad" },
            },
        });
        using var tooMuch = await http.AllocateAsync(id, 100_000m);
        var after = await http.ListItemsAsync();

        Assert.True((await empty.ReadJsonAsync()).HasError("allocations"));
        Assert.True((await none.ReadJsonAsync()).HasError("allocations"));
        var errors = await lines.ReadJsonAsync();
        foreach (var field in new[] { "allocations.0.receivable_item_id", "allocations.0.type", "allocations.0.amount", "allocations.1.amount", "allocations.1.value_date", "allocations.2.receivable_item_id", "allocations.2.amount", "allocations.2.value_date" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(122m, after.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }
}
