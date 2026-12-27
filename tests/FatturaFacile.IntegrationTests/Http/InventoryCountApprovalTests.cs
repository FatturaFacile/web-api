// <copyright file="InventoryCountApprovalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCountApprovalTests(ApiFactory factory) : IClassFixture<ApiFactory>, IDisposable
{
    private const string Root = InventoryCountScenario.Root;
    private const string PolicyPath = InventoryTestSupport.Root + "/count-policy";
    private const string Adjustments = InventoryTestSupport.Root + "/adjustments";

    private readonly List<HttpClient> _clients = [];

    [Fact]
    public async Task TwoLevels_NeedTwoDifferentApprovers_InOrder()
    {
        var setup = await SubmitAsync(level1: 100, level2: 500);
        using var variance = await setup.Owner.GetAtAsync($"{Root}/{setup.Id}/variance");

        var summary = (await variance.ReadJsonAsync()).GetProperty("data");
        var approvals = summary.GetProperty("approvals").EnumerateArray().ToList();
        Assert.Equal(2, summary.GetProperty("summary").GetProperty("suggested_approval_level").GetInt32());
        Assert.False(summary.GetProperty("summary").GetProperty("within_tolerance").GetBoolean());
        Assert.Equal(["warehouse_manager", "finance"], approvals.Select(a => a.GetProperty("required_role").GetString()));
        Assert.All(approvals, a => Assert.Equal("pending", a.GetProperty("status").GetString()));
        Assert.Equal("pending_approval", await InventoryCountScenario.StatusAsync(setup.Owner, setup.Id));

        using var outOfOrder = await setup.Accountant.PostAsJsonAsync(LevelPath(setup.Id, 2, "approve"), new { });
        using var submitter = await setup.Admin.PostAsJsonAsync(LevelPath(setup.Id, 1, "approve"), new { });
        using var notManager = await setup.Accountant.PostAsJsonAsync(LevelPath(setup.Id, 1, "approve"), new { });
        using var firstLevel = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "approve"), new { notes = "Checked on site" });
        using var decidedTwice = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "approve"), new { });
        using var sameApprover = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 2, "approve"), new { });
        using var directly = await setup.Owner.PostAsJsonAsync($"{Adjustments}/{setup.AdjustmentId}/approve", new { });
        using var counterLevel = await setup.Counter.PostAsJsonAsync(LevelPath(setup.Id, 2, "approve"), new { });
        using var unneeded = await setup.Accountant.PostAsJsonAsync(LevelPath(setup.Id, 3, "approve"), new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, outOfOrder.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submitter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notManager.StatusCode);
        Assert.Equal(HttpStatusCode.OK, firstLevel.StatusCode);
        Assert.Equal("pending_approval", (await firstLevel.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, decidedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameApprover.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, directly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, counterLevel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unneeded.StatusCode);

        using var lastLevel = await setup.Accountant.PostAsJsonAsync(LevelPath(setup.Id, 2, "approve"), new { });
        using var after = await setup.Owner.GetAtAsync($"{Root}/{setup.Id}/variance");

        Assert.Equal(HttpStatusCode.OK, lastLevel.StatusCode);
        Assert.Equal("reconciled", (await lastLevel.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var trail = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.All(trail.GetProperty("approvals").EnumerateArray(), a => Assert.Equal("approved", a.GetProperty("status").GetString()));
        Assert.Equal("approved", trail.GetProperty("adjustment").GetProperty("status").GetString());
        Assert.Equal(0m, await OnHandAsync(setup.Stock));
        var events = await InventoryCountScenario.EventsAsync(setup.Owner, setup.Id);
        Assert.Equal(2, events.Count(e => string.Equals(e, "level_approved", StringComparison.Ordinal)));
        Assert.Contains("differences_posted", events);
    }

    [Fact]
    public async Task OneLevel_IsEnoughWhenTheVariancesStayBelowTheSecondThreshold()
    {
        var setup = await SubmitAsync(level1: 100, level2: 5000);

        using var firstLevel = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "approve"), new { });

        Assert.Equal(HttpStatusCode.OK, firstLevel.StatusCode);
        Assert.Equal("reconciled", (await firstLevel.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Rejecting_NeedsAReason_AndReopensTheCount()
    {
        var setup = await SubmitAsync(level1: 100, level2: 500);

        using var noReason = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "reject"), new { });
        using var tooLong = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "reject"), new { reason = new string('r', 1001) });
        using var unknownAssignee = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "reject"), new { reason = "Miscount", assigned_to = Guid.NewGuid() });
        using var rejected = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "reject"), new { reason = "Miscount", notes = "Recount aisle 3" });
        using var again = await setup.Owner.PostAsJsonAsync(LevelPath(setup.Id, 1, "reject"), new { reason = "Miscount" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAssignee.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("in_progress", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
        using var events = await setup.Owner.GetAtAsync($"{Root}/{setup.Id}/events");
        var rejection = (await events.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(e => string.Equals(e.GetProperty("event").GetString(), "level_rejected", StringComparison.Ordinal));
        Assert.Equal("Miscount", rejection.GetProperty("payload").GetProperty("reason").GetString());
        Assert.Equal(500m, await OnHandAsync(setup.Stock));
        using var resubmitted = await setup.Admin.PostAsync($"{Root}/{setup.Id}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.OK, resubmitted.StatusCode);
    }

    [Fact]
    public async Task Freeze_Unfreeze_Assign_AndCancel_AreManagerDecisions()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwa");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var byCounter = await counter.PostAsJsonAsync($"{Root}/{id}/freeze", new { });
        using var byReader = await reader.PostAsJsonAsync($"{Root}/{id}/freeze", new { });
        using var frozen = await owner.PostAsJsonAsync($"{Root}/{id}/freeze", new { notes = "Closing the aisle" });
        using var noReason = await owner.PostAsJsonAsync($"{Root}/{id}/unfreeze", new { });
        using var released = await owner.PostAsJsonAsync($"{Root}/{id}/unfreeze", new { reason = "Urgent shipment" });
        using var assigned = await owner.PostAsJsonAsync($"{Root}/{id}/assign", new { assigned_to = actors.CounterId });
        using var mine = await counter.GetAtAsync($"{Root}/assigned?assigned_to=me");
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{id}/assign", new { assigned_to = Guid.NewGuid() });
        using var badType = await owner.PostAsJsonAsync($"{Root}/{id}/assign", new { assigned_to = 12 });
        using var cleared = await owner.PostAsJsonAsync($"{Root}/{id}/assign", new { assigned_to = (Guid?)null });
        using var noBody = await owner.PostAsync($"{Root}/{id}/assign", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, byCounter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.OK, frozen.StatusCode);
        Assert.True((await frozen.ReadJsonAsync()).GetProperty("data").GetProperty("freezes_stock").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.False((await released.ReadJsonAsync()).GetProperty("data").GetProperty("freezes_stock").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        Assert.Equal(actors.CounterId.ToString(), (await assigned.ReadJsonAsync()).GetProperty("data").GetProperty("assigned_to").GetString());
        Assert.Contains((await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("assigned_to").ValueKind);
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);

        using var cancelledByCounter = await counter.PostAsync($"{Root}/{id}/cancel", content: null);
        using var cancelled = await owner.PostAsync($"{Root}/{id}/cancel", content: null);
        using var cancelledAgain = await owner.PostAsync($"{Root}/{id}/cancel", content: null);
        using var freezeClosed = await owner.PostAsJsonAsync($"{Root}/{id}/freeze", new { });
        using var countClosed = await InventoryCountScenario.RecordAsync(owner, id, lineId, 1m);
        using var batchClosed = await owner.PostAsJsonAsync($"{Root}/{id}/record-counts", new { entries = new[] { new { client_entry_id = Guid.NewGuid(), session_line_id = lineId, counted_quantity = 1 } } });
        using var recountClosed = await owner.PostAsJsonAsync($"{Root}/{id}/recount", new { line_ids = new[] { lineId } });
        using var missing = await owner.PostAsync($"{Root}/{Guid.CreateVersion7()}/cancel", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, cancelledByCounter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, freezeClosed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, countClosed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, batchClosed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, recountClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var events = await InventoryCountScenario.EventsAsync(owner, id);
        Assert.Equal(["session_opened", "stock_frozen", "stock_unfrozen", "assigned", "assigned", "assigned", "session_cancelled"], events);
    }

    [Fact]
    public async Task Events_CarryThePayloadOfTheAssignment()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwa");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(actors.AccountantEmail);
        var (id, _) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        using var assigned = await owner.PostAsJsonAsync($"{Root}/{id}/assign", new { assigned_to = actors.CounterId });

        using var events = await accountant.GetAtAsync($"{Root}/{id}/events");
        using var missing = await accountant.GetAtAsync($"{Root}/{Guid.CreateVersion7()}/events");

        var rows = (await events.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, events.StatusCode);
        Assert.Equal(actors.CounterId.ToString(), rows[1].GetProperty("payload").GetProperty("assigned_to").GetString());
        Assert.Equal(JsonValueKind.Object, rows[0].GetProperty("payload").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task AdjustmentDecisions_StoreTheReasonNotesAndDelegate()
    {
        var world = await factory.SeedInventoryWorldAsync("Cwa");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        var approvedId = await CreateLargeAdjustmentAsync(owner, stock);
        var rejectedId = await CreateLargeAdjustmentAsync(owner, stock);

        using var tooLong = await admin.PostAsJsonAsync($"{Adjustments}/{approvedId}/approve", new { reason = new string('r', 1001) });
        using var badDelegate = await admin.PostAsJsonAsync($"{Adjustments}/{approvedId}/approve", new { delegate_to_user_id = "nope" });
        using var approved = await admin.PostAsJsonAsync($"{Adjustments}/{approvedId}/approve", new { reason = "Recounted twice", notes = "See sheet 4", delegate_to_user_id = actors.CounterId });
        using var rejected = await admin.PostAsJsonAsync($"{Adjustments}/{rejectedId}/reject", new { reason = "Damaged goods", notes = "Photos attached", delegate_to_user_id = actors.CounterId });
        using var shown = await admin.GetAtAsync($"{Adjustments}/{approvedId}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDelegate.StatusCode);
        var accepted = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", accepted.GetProperty("status").GetString());
        Assert.Equal("Recounted twice", accepted.GetProperty("decision_reason").GetString());
        Assert.Equal("See sheet 4", accepted.GetProperty("decision_notes").GetString());
        Assert.Equal(actors.CounterId.ToString(), accepted.GetProperty("delegated_to_user_id").GetString());
        var refused = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", refused.GetProperty("status").GetString());
        Assert.Equal("Damaged goods", refused.GetProperty("decision_reason").GetString());
        Assert.Equal("Photos attached", refused.GetProperty("decision_notes").GetString());
        Assert.Equal(actors.CounterId.ToString(), refused.GetProperty("delegated_to_user_id").GetString());
        var stored = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Recounted twice", stored.GetProperty("decision_reason").GetString());
        Assert.Equal(JsonValueKind.Null, (await CreateAndShowAsync(owner, stock)).GetProperty("decision_reason").ValueKind);
    }

    public void Dispose()
    {
        foreach (var client in _clients)
        {
            client.Dispose();
        }
    }

    private static string LevelPath(string session, int number, string action) => $"{Root}/{session}/approvals/{number.ToString(CultureInfo.InvariantCulture)}/{action}";

    private static async Task<string> CreateLargeAdjustmentAsync(HttpClient client, InventoryStockWorld stock)
    {
        using var created = await client.PostAsJsonAsync(Adjustments, new
        {
            warehouse_id = stock.Warehouse,
            reason = "found_stock",
            lines = new[] { new { stock_item_id = stock.ItemA, warehouse_bin_id = stock.Bin, quantity_delta = 400m, unit_cost = 2m, lot_id = stock.Lot } },
        });
        return (await created.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<JsonElement> CreateAndShowAsync(HttpClient client, InventoryStockWorld stock)
    {
        var id = await CreateLargeAdjustmentAsync(client, stock);
        using var shown = await client.GetAtAsync($"{Adjustments}/{id}");
        return (await shown.ReadJsonAsync()).GetProperty("data");
    }

    private async Task<Submitted> SubmitAsync(decimal level1, decimal level2)
    {
        var world = await factory.SeedInventoryWorldAsync("Cwa");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        var accountant = await factory.CreateBearerClientAsync(actors.AccountantEmail);
        var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);
        using var policy = await owner.PutAsJsonAsync(PolicyPath, new { approval_mode = "multi_level", level1_threshold_value = level1, level2_threshold_value = level2 });
        var (id, lineId) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        await InventoryCountScenario.CountAsync(owner, id, lineId, 0m);
        using var submitted = await admin.PostAsync($"{Root}/{id}/reconcile", content: null);
        var adjustmentId = (await submitted.ReadJsonAsync()).GetProperty("data").Id();
        _clients.AddRange([owner, admin, accountant, counter]);
        return new Submitted(stock, id, adjustmentId, owner, admin, accountant, counter);
    }

    private async Task<decimal> OnHandAsync(InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
            (await ctx.StockQuants.IgnoreQueryFilters().AsNoTracking().Where(q => q.WarehouseBinId == stock.Bin && q.StockItemId == stock.ItemA).ToListAsync()).Sum(q => q.QuantityOnHand));

    private sealed record Submitted(InventoryStockWorld Stock, string Id, string AdjustmentId, HttpClient Owner, HttpClient Admin, HttpClient Accountant, HttpClient Counter);
}
