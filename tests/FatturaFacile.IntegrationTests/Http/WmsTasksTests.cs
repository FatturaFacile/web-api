// <copyright file="WmsTasksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the WMS task queue ("/api/v1/wms/tasks").
/// </summary>
/// <param name="factory">The application.</param>
public sealed class WmsTasksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tasks = "/api/v1/wms/tasks";

    [Fact]
    public async Task Crud_CreatesListsShowsChangesAndDeletesATask()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        var id = await CreateAsync(client, new { warehouse_id = floor.Warehouse, task_type = "move", source_bin_id = floor.Storage, destination_bin_id = floor.PickNear, stock_item_id = floor.Fast, planned_quantity = 4, reference = "REF-9", priority = 70 });
        using var list = await client.GetAtAsync($"{Tasks}?warehouse_id={floor.Warehouse}&task_type=move&status=open&search=ref-9");
        using var show = await client.GetAtAsync($"{Tasks}/{id}");
        using var update = await client.PutAsJsonAsync($"{Tasks}/{id}", new { priority = 80, planned_quantity = 3, notes = "Fragile", due_at = "2030-01-01T10:00:00Z" });
        using var delete = await client.DeleteAsync(new Uri($"{Tasks}/{id}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Tasks}/{id}");

        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var shown = await show.ReportDataAsync();
        Assert.Equal(("open", "S1", "P1"), (shown.GetProperty("status").GetString(), shown.GetProperty("source_bin").GetProperty("code").GetString(), shown.GetProperty("destination_bin").GetProperty("code").GetString()));
        var changed = await update.ReportDataAsync();
        Assert.Equal((80, 3m, "Fragile", "REF-9"), (changed.GetProperty("priority").GetInt32(), Number(changed, "planned_quantity"), changed.GetProperty("notes").GetString(), changed.GetProperty("reference").GetString()));
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Create_RejectsInvalidShapesAndRoutes()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        await AssertInvalidAsync(client, new { }, "warehouse_id", "task_type", "planned_quantity");
        await AssertInvalidAsync(client, new { warehouse_id = Guid.NewGuid(), task_type = "walk", planned_quantity = 0, priority = 101, stock_item_id = Guid.NewGuid(), source_bin_id = Guid.NewGuid(), destination_bin_id = Guid.NewGuid() }, "warehouse_id", "task_type", "planned_quantity", "priority", "stock_item_id", "source_bin_id", "destination_bin_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "pick", planned_quantity = 1, stock_item_id = floor.Fast }, "source_bin_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "putaway", planned_quantity = 1, stock_item_id = floor.Fast }, "destination_bin_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "pick", planned_quantity = 1, source_bin_id = floor.Storage }, "stock_item_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "move", planned_quantity = 1, stock_item_id = floor.Fast, source_bin_id = floor.Storage, destination_bin_id = floor.Storage }, "destination_bin_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "move", planned_quantity = 1, stock_item_id = floor.Fast, source_bin_id = floor.Storage, destination_bin_id = floor.PickLocked }, "destination_bin_id");
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, task_type = "count", planned_quantity = 1, source_bin_id = floor.Storage, assigned_to = Guid.NewGuid() }, "assigned_to");
    }

    [Fact]
    public async Task ClaimAndConfirm_PostsTheStockMovementOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkConfirm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var low = await CreateAsync(client, Move(floor, 2, 10));
        var urgent = await CreateAsync(client, Move(floor, 4, 90));

        using var claim = await client.PostAsJsonAsync($"{Tasks}/claim-next", new { warehouse_id = floor.Warehouse });
        using var again = await client.PostAsJsonAsync($"{Tasks}/claim-next", new { });
        using var tooMuch = await client.PostAsJsonAsync($"{Tasks}/{urgent}/confirm", new { quantity = 5 });
        using var tooLittle = await client.PostAsJsonAsync($"{Tasks}/{urgent}/confirm", new { quantity = 1 });
        using var confirm = await client.PostAsJsonAsync($"{Tasks}/{urgent}/confirm", new { });
        using var twice = await client.PostAsJsonAsync($"{Tasks}/{urgent}/confirm", new { });
        using var next = await client.PostAsJsonAsync($"{Tasks}/claim-next", new { });

        var claimed = await claim.ReportDataAsync();
        Assert.Equal((urgent, "in_progress"), (Guid.Parse(claimed.GetProperty("id").GetString()!), claimed.GetProperty("status").GetString()));
        Assert.Equal(urgent.ToString(), (await again.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLittle.StatusCode);
        var done = await confirm.ReportDataAsync();
        Assert.Equal(("completed", 4m, 0m), (done.GetProperty("status").GetString(), Number(done, "confirmed_quantity"), Number(done, "remaining_quantity")));
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(low.ToString(), (await next.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal((6m, 4m), (await OnHandAsync(floor.Storage, floor.Fast), await OnHandAsync(floor.PickNear, floor.Fast)));
    }

    [Fact]
    public async Task Short_PostsWhatWasMovedAndRejectsMissingStock()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkShort");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var id = await CreateAsync(client, Move(floor, 4, 50));
        var missing = await CreateAsync(client, Move(floor, 500, 40));
        using var started = await client.PostAsJsonAsync($"{Tasks}/{id}/start", new { });

        using var equal = await client.PostAsJsonAsync($"{Tasks}/{id}/short", new { quantity = 4, reason = "Damaged" });
        using var invalid = await client.PostAsJsonAsync($"{Tasks}/{id}/short", new { });
        using var shorted = await client.PostAsJsonAsync($"{Tasks}/{id}/short", new { quantity = 1, reason = "Damaged" });
        using var startMissing = await client.PostAsJsonAsync($"{Tasks}/{missing}/start", new { });
        using var rejected = await client.PostAsJsonAsync($"{Tasks}/{missing}/confirm", new { });
        using var still = await client.GetAtAsync($"{Tasks}/{missing}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, equal.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("quantity", "reason");
        var data = await shorted.ReportDataAsync();
        Assert.Equal(("short_completed", 3m), (data.GetProperty("status").GetString(), Number(data, "remaining_quantity")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal("in_progress", (await still.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal((9m, 1m), (await OnHandAsync(floor.Storage, floor.Fast), await OnHandAsync(floor.PickNear, floor.Fast)));
    }

    [Fact]
    public async Task SkipAssignAndCancel_FollowTheStateMachine()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkSkip");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var id = await CreateAsync(client, Move(floor, 1, 25));
        var foreign = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("OTHER", Status: WmsTaskStatuses.Assigned, AssignedTo: Guid.NewGuid()));
        using var claim = await client.PostAsJsonAsync($"{Tasks}/claim-next", new { });
        var me = (await claim.ReportDataAsync()).GetProperty("assigned_to").GetString();

        using var assignRunning = await client.PostAsJsonAsync($"{Tasks}/{id}/assign", new { user_id = me });
        using var first = await client.PostAsJsonAsync($"{Tasks}/{id}/skip", new { reason = "Blocked aisle" });
        using var assigned = await client.PostAsJsonAsync($"{Tasks}/{id}/assign", new { user_id = me });
        using var second = await client.PostAsJsonAsync($"{Tasks}/{id}/skip", new { reason = "Blocked aisle" });
        using var third = await client.PostAsJsonAsync($"{Tasks}/{id}/skip", new { reason = "Blocked aisle" });
        using var parked = await client.PostAsJsonAsync($"{Tasks}/{id}/cancel", new { });
        using var parkedDelete = await client.DeleteAsync(new Uri($"{Tasks}/{id}", UriKind.Relative));
        using var parkedUpdate = await client.PutAsJsonAsync($"{Tasks}/{id}", new { priority = 1 });
        using var otherStart = await client.PostAsJsonAsync($"{Tasks}/{foreign}/start", new { });
        using var cancelled = await client.PostAsJsonAsync($"{Tasks}/{foreign}/cancel", new { });
        using var empty = await client.PostAsync(new Uri($"{Tasks}/claim-next", UriKind.Relative), null);
        using var unknown = await client.PostAsJsonAsync($"{Tasks}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, assignRunning.StatusCode);
        var back = await first.ReportDataAsync();
        Assert.Equal(("open", 15, 1), (back.GetProperty("status").GetString(), back.GetProperty("priority").GetInt32(), back.GetProperty("skip_count").GetInt32()));
        Assert.Equal("assigned", (await assigned.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal("open", (await second.ReportDataAsync()).GetProperty("status").GetString());
        var last = await third.ReportDataAsync();
        Assert.Equal(("skipped", 0), (last.GetProperty("status").GetString(), last.GetProperty("priority").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, parked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, parkedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, parkedUpdate.StatusCode);
        (await otherStart.ReadJsonAsync()).AssertErrors("assigned_to");
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Create_ReplaysAnIdempotentRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("TkIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        client.DefaultRequestHeaders.Add("Idempotency-Key", Guid.NewGuid().ToString());
        var body = Move(floor, 1, 50);

        var first = await CreateAsync(client, body);
        var second = await CreateAsync(client, body);

        Assert.Equal(first, second);
    }

    private static object Move(WmsFloorWorld floor, decimal quantity, int priority) => new
    {
        warehouse_id = floor.Warehouse,
        task_type = "move",
        source_bin_id = floor.Storage,
        destination_bin_id = floor.PickNear,
        stock_item_id = floor.Fast,
        planned_quantity = quantity,
        priority,
    };

    private static decimal Number(JsonElement element, string name) => decimal.Parse(element.GetProperty(name).ToString(), CultureInfo.InvariantCulture);

    private static async Task<Guid> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Tasks, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task AssertInvalidAsync(HttpClient client, object body, params string[] fields)
    {
        using var response = await client.PostAsJsonAsync(Tasks, body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        (await response.ReadJsonAsync()).AssertErrors(fields);
    }

    private Task<decimal> OnHandAsync(Guid bin, Guid item) => factory.InGlobalScopeAsync(async ctx =>
        (await ctx.Set<StockQuant>().IgnoreQueryFilters().Where(q => q.WarehouseBinId == bin && q.StockItemId == item).ToListAsync()).Sum(q => q.QuantityOnHand));
}
