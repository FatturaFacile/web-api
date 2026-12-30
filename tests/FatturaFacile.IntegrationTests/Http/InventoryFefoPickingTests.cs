// <copyright file="InventoryFefoPickingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryFefoPickingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Picking = "/api/v1/warehouse/picking";
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Confirm_ALaterLotWhileAnEarlierOneIsFree_IsRefusedWithAConfirmation_ThenOverriddenAndLogged()
    {
        var world = await factory.SeedInventoryWorldAsync("FefoWarn");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.MakeFefoAsync(stock.ItemA);
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "EARLY", 10m, Today.AddDays(30));
        var late = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "LATE", 10m, Today.AddDays(200));
        var pick = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, late.Lot, 4m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refused = await owner.PostAsJsonAsync($"{Picking}/{pick.List}/lines/{pick.Line}/confirm", new { quantity = 4 });
        using var badOverride = await owner.PostAsJsonAsync($"{Picking}/{pick.List}/lines/{pick.Line}/confirm", new { quantity = 4, @override = new { reason_code = "nope", justification_notes = "x" } });
        using var overridden = await owner.PostAsJsonAsync($"{Picking}/{pick.List}/lines/{pick.Line}/confirm", new { quantity = 4, @override = new { reason_code = "manager_exception", justification_notes = "Customer asked for the later lot" } });
        var logs = await owner.GetAtAsync(InventoryTestSupport.Root + "/shelf-life/override-logs");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badOverride.StatusCode);
        Assert.Equal(HttpStatusCode.OK, overridden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, logs.StatusCode);
        Assert.Contains("manager_exception", await logs.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(6m, await factory.BinLotQuantityAsync(stock.Bin, late.Lot));
    }

    [Fact]
    public async Task Confirm_AStrictItem_IsAHardBlock_AndTheSequenceIsHonouredWhenTheEarliestLotIsPicked()
    {
        var world = await factory.SeedInventoryWorldAsync("FefoStrict");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.MakeFefoStrictAsync(stock.ItemA);
        var early = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "EARLY", 10m, Today.AddDays(30));
        var late = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "LATE", 10m, Today.AddDays(200));
        var wrong = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, late.Lot, 2m);
        var right = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, early.Lot, 2m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var blocked = await owner.PostAsJsonAsync($"{Picking}/{wrong.List}/lines/{wrong.Line}/confirm", new { quantity = 2 });
        using var allowed = await owner.PostAsJsonAsync($"{Picking}/{right.List}/lines/{right.Line}/confirm", new { quantity = 2 });
        using var unknown = await owner.PostAsJsonAsync($"{Picking}/{right.List}/lines/{Guid.NewGuid()}/confirm", new { quantity = 2 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Contains("inventory_shelf_life_hard_block", await blocked.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task AllocateFefo_PlansTheEarliestLotsFirst_ForItems_AndExecutesAPickList()
    {
        var world = await factory.SeedInventoryWorldAsync("FefoAlloc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.MakeFefoAsync(stock.ItemA);
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "EARLY", 5m, Today.AddDays(30));
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "LATE", 5m, Today.AddDays(200));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var items = new[] { new { stock_item_id = stock.ItemA, quantity = 7 } };

        using var simulated = await owner.PostAsJsonAsync($"{Picking}/allocate-fefo", new { warehouse_id = stock.Warehouse, items });
        using var shortage = await owner.PostAsJsonAsync($"{Picking}/allocate-fefo", new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 500 } } });
        using var executed = await owner.PostAsJsonAsync($"{Picking}/allocate-fefo", new { warehouse_id = stock.Warehouse, mode = "execute", items });
        using var invalid = await owner.PostAsJsonAsync($"{Picking}/allocate-fefo", new { warehouse_id = stock.Warehouse, mode = "bogus" });
        using var empty = await owner.PostAsync($"{Picking}/allocate-fefo", content: null);

        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        var plan = (await ReadAsync(simulated)).GetProperty("data");
        Assert.Contains("EARLY", plan.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, shortage.StatusCode);
        Assert.Contains("short", await shortage.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, executed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.False(empty.IsSuccessStatusCode);
    }

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.Clone();
    }
}
