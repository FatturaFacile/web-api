// <copyright file="InventoryCountWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCountWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryCountScenario.Root;
    private const string PolicyPath = InventoryTestSupport.Root + "/count-policy";

    [Fact]
    public async Task Show_ReturnsTheBlindCount_AndHidesItFromOtherTenants()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var other = await factory.SeedInventoryWorldAsync("Cwf");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (id, _) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var shown = await owner.GetAtAsync($"{Root}/{id}");
        using var missing = await owner.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var foreign = await stranger.GetAtAsync($"{Root}/{id}");
        using var forbidden = await denied.GetAtAsync($"{Root}/{id}");
        using var none = await anonymous.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, data.Id());
        Assert.Equal("in_progress", data.GetProperty("status").GetString());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse").GetProperty("id").GetString());
        var line = data.GetProperty("lines")[0];
        Assert.False(line.HasProperty("system_quantity"));
        Assert.False(line.HasProperty("unit_cost"));
        Assert.False(line.GetProperty("is_counted").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, none.StatusCode);
    }

    [Fact]
    public async Task Show_RevealsTheTheoreticalFigures_WhenTheCountIsNotBlind()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = InventoryCountScenario.Today, count_type = "spot_check", is_blind = false });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var shown = await owner.GetAtAsync($"{Root}/{id}");

        var line = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.Equal(500m, line.GetProperty("system_quantity").AsDecimal());
        Assert.Equal(2m, line.GetProperty("unit_cost").AsDecimal());
    }

    [Fact]
    public async Task RecordCount_StoresTheCount_AndTheSheetStaysBlind()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var client = Guid.NewGuid();

        using var recorded = await InventoryCountScenario.RecordAsync(owner, id, lineId, 495m, client);
        using var resent = await InventoryCountScenario.RecordAsync(owner, id, lineId, 100m, client);
        using var sheet = await owner.GetAtAsync($"{Root}/{id}/sheet");
        using var pending = await owner.GetAtAsync($"{Root}/{id}/sheet?pending=1");

        Assert.Equal(HttpStatusCode.OK, recorded.StatusCode);
        var outcome = (await recorded.ReadJsonAsync()).GetProperty("data");
        Assert.False(outcome.GetProperty("recount_required").GetBoolean());
        Assert.Equal(0, outcome.GetProperty("recount_round").GetInt32());
        Assert.False(outcome.HasProperty("system_quantity"));
        Assert.Equal(HttpStatusCode.OK, resent.StatusCode);
        var rows = (await sheet.ReadJsonAsync()).GetProperty("data");
        var counted = rows.GetProperty("lines")[0];
        Assert.Equal(id, rows.GetProperty("session").Id());
        Assert.Equal(495m, counted.GetProperty("counted_quantity").AsDecimal());
        Assert.True(counted.GetProperty("is_counted").GetBoolean());
        Assert.False(counted.HasProperty("system_quantity"));
        Assert.Empty((await pending.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray());
    }

    [Fact]
    public async Task RecordCount_ValidatesTheBody_AndTheLine()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var (_, otherLine) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var empty = await owner.PostAsJsonAsync($"{Root}/{id}/record-count", new { });
        using var negative = await InventoryCountScenario.RecordAsync(owner, id, lineId, -1m);
        using var unknown = await InventoryCountScenario.RecordAsync(owner, id, Guid.NewGuid().ToString(), 1m);
        using var foreign = await InventoryCountScenario.RecordAsync(owner, id, otherLine, 1m);
        using var notes = await owner.PostAsJsonAsync($"{Root}/{id}/record-count", new { session_line_id = lineId, counted_quantity = 1, notes = new string('n', 1001), device_id = new string('d', 101) });
        using var missingSession = await InventoryCountScenario.RecordAsync(owner, Guid.CreateVersion7().ToString(), lineId, 1m);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notes.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSession.StatusCode);
    }

    [Fact]
    public async Task RecordCounts_ReportsEveryEntry_AndRejectsTheForeignOnes()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var (_, otherLine) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        using var batch = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new
        {
            device_id = "scanner-7",
            entries = new object[]
            {
                new { client_entry_id = first, session_line_id = lineId, counted_quantity = 498, notes = "shelf" },
                new { client_entry_id = second, session_line_id = otherLine, counted_quantity = 1 },
            },
        });
        using var resent = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { entries = new object[] { new { client_entry_id = first, session_line_id = lineId, counted_quantity = 1 } } });

        Assert.Equal(HttpStatusCode.OK, batch.StatusCode);
        var results = (await batch.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal("recorded", results[0].GetProperty("status").GetString());
        Assert.Equal(first.ToString(), results[0].GetProperty("client_entry_id").GetString());
        Assert.Equal("rejected", results[1].GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(results[1].GetProperty("message").GetString()));
        Assert.False(results[1].HasProperty("recount_round"));
        Assert.Equal(HttpStatusCode.OK, resent.StatusCode);
        using var sheet = await owner.GetAtAsync($"{Root}/{id}/sheet");
        Assert.Equal(498m, (await sheet.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0].GetProperty("counted_quantity").AsDecimal());
    }

    [Fact]
    public async Task RecordCounts_ValidatesTheEntries()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var none = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { });
        using var emptyList = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { entries = Array.Empty<object>() });
        using var incomplete = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { entries = new object[] { new { } } });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new
        {
            device_id = new string('d', 101),
            entries = new object[]
            {
                new { client_entry_id = Guid.NewGuid(), session_line_id = Guid.NewGuid(), counted_quantity = -5, notes = new string('n', 1001) },
                new { client_entry_id = Guid.NewGuid(), session_line_id = lineId, counted_quantity = "many" },
            },
        });
        using var tooMany = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { entries = Enumerable.Range(0, 501).Select(_ => new { client_entry_id = Guid.NewGuid(), session_line_id = lineId, counted_quantity = 1 }).ToArray() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyList.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
    }

    [Fact]
    public async Task Recount_IsRequestedByThePolicyAndBySupervisors()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var policy = await owner.PutAsJsonAsync(PolicyPath, new { recount_threshold_percent = 5, max_recount_rounds = 2 });
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var wide = await InventoryCountScenario.RecordAsync(owner, id, lineId, 400m);
        using var pending = await owner.GetAtAsync($"{Root}/{id}/sheet?pending=true");
        using var early = await owner.PostAsync($"{Root}/{id}/reconcile", content: null);
        using var close = await InventoryCountScenario.RecordAsync(owner, id, lineId, 499m);
        using var supervised = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { lineId } });
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { lineId } });

        Assert.Equal(HttpStatusCode.OK, wide.StatusCode);
        var outcome = (await wide.ReadJsonAsync()).GetProperty("data");
        Assert.True(outcome.GetProperty("recount_required").GetBoolean());
        Assert.Equal(1, outcome.GetProperty("recount_round").GetInt32());
        var waiting = (await pending.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.True(waiting.GetProperty("recount_required").GetBoolean());
        Assert.False(waiting.HasProperty("first_counted_quantity"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.False((await close.ReadJsonAsync()).GetProperty("data").GetProperty("recount_required").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, supervised.StatusCode);
        Assert.Equal(1, (await supervised.ReadJsonAsync()).GetProperty("data").GetProperty("recount_lines").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Contains("recount_requested", await InventoryCountScenario.EventsAsync(owner, id));
    }

    [Fact]
    public async Task Recount_RejectsInvalidLines()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var (_, otherLine) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var none = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { });
        using var empty = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = Array.Empty<string>() });
        using var notUuid = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { "nope" } });
        using var duplicate = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { lineId, lineId } });
        using var foreign = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { otherLine } });
        using var uncounted = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { lineId } });
        using var tooMany = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = Enumerable.Range(0, 1001).Select(_ => Guid.NewGuid().ToString()).ToArray() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notUuid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, uncounted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
    }

    [Fact]
    public async Task Reconcile_WithinTheThreshold_PostsAtOnce_AndShowsTheVariance()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        await InventoryCountScenario.CountAsync(owner, id, lineId, 495m);

        using var variance = await owner.GetAtAsync($"{Root}/{id}/variance");
        using var counterVariance = await counter.GetAtAsync($"{Root}/{id}/variance");
        using var counterEvents = await counter.GetAtAsync($"{Root}/{id}/events");
        using var counterReconcile = await counter.PostAsync($"{Root}/{id}/reconcile", content: null);
        using var reconciled = await owner.PostAsync($"{Root}/{id}/reconcile", content: null);
        using var again = await owner.PostAsync($"{Root}/{id}/reconcile", content: null);
        using var count = await owner.GetAtAsync($"{Root}/{id}");
        using var afterVariance = await owner.GetAtAsync($"{Root}/{id}/variance");

        var summary = (await variance.ReadJsonAsync()).GetProperty("data").GetProperty("summary");
        Assert.Equal(1, summary.GetProperty("differing_lines").GetInt32());
        Assert.Equal("-10.00", summary.GetProperty("net_variance_value").GetString());
        Assert.Equal("10.00", summary.GetProperty("gross_variance_value").GetString());
        Assert.Equal("workflow", summary.GetProperty("approval_mode").GetString());
        Assert.Equal(JsonValueKind.Null, summary.GetProperty("suggested_approval_level").ValueKind);
        Assert.True(summary.GetProperty("within_tolerance").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, counterVariance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, counterEvents.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, counterReconcile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        var adjustment = (await reconciled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", adjustment.GetProperty("status").GetString());
        Assert.Equal(-10m, adjustment.GetProperty("net_valuation_change").AsDecimal());
        Assert.StartsWith("ADJ-", adjustment.GetProperty("adjustment_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
        var data = (await count.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("reconciled", data.GetProperty("status").GetString());
        Assert.Equal(adjustment.Id(), data.GetProperty("inventory_adjustment_id").GetString());
        var linked = (await afterVariance.ReadJsonAsync()).GetProperty("data").GetProperty("adjustment");
        Assert.Equal(adjustment.Id(), linked.GetProperty("id").GetString());
        Assert.Equal("-10.00", linked.GetProperty("net_valuation_change").GetString());
        Assert.Equal(["session_opened", "differences_submitted"], await InventoryCountScenario.EventsAsync(owner, id));
        Assert.Equal(495m, await OnHandAsync(stock));
    }

    [Fact]
    public async Task Reconcile_WithoutCounts_IsRefused()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, _) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var nothing = await owner.PostAsync($"{Root}/{id}/reconcile", content: null);
        using var missing = await owner.PostAsync($"{Root}/{Guid.CreateVersion7()}/reconcile", content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Reconcile_AboveTheThreshold_WaitsForTheAdjustmentDecision()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        await InventoryCountScenario.CountAsync(owner, id, lineId, 0m);

        using var submitted = await admin.PostAsync($"{Root}/{id}/reconcile", content: null);
        var adjustmentId = (await submitted.ReadJsonAsync()).GetProperty("data").Id();
        var pendingStatus = await InventoryCountScenario.StatusAsync(owner, id);
        using var own = await admin.PostAsJsonAsync($"{InventoryTestSupport.Root}/adjustments/{adjustmentId}/approve", new { });
        using var approved = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/adjustments/{adjustmentId}/approve", new { reason = "Counted twice" });

        Assert.Equal("pending_approval", pendingStatus);
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("reconciled", await InventoryCountScenario.StatusAsync(owner, id));
        Assert.Equal(0m, await OnHandAsync(stock));
        Assert.Contains("differences_posted", await InventoryCountScenario.EventsAsync(owner, id));
    }

    [Fact]
    public async Task Reconcile_Rejected_PutsTheCountBackInProgress()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        await InventoryCountScenario.CountAsync(owner, id, lineId, 0m);
        using var submitted = await admin.PostAsync($"{Root}/{id}/reconcile", content: null);
        var adjustmentId = (await submitted.ReadJsonAsync()).GetProperty("data").Id();

        using var rejected = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/adjustments/{adjustmentId}/reject", new { reason = "Miscount" });

        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("in_progress", await InventoryCountScenario.StatusAsync(owner, id));
        using var again = await InventoryCountScenario.RecordAsync(owner, id, lineId, 499m);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(500m, await OnHandAsync(stock));
    }

    private async Task<decimal> OnHandAsync(InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
            (await ctx.StockQuants.IgnoreQueryFilters().AsNoTracking().Where(q => q.WarehouseBinId == stock.Bin && q.StockItemId == stock.ItemA).ToListAsync()).Sum(q => q.QuantityOnHand));
}
