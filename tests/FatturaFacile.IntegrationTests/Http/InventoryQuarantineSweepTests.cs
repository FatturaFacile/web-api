// <copyright file="InventoryQuarantineSweepTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryQuarantineSweepTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sweep = InventoryTestSupport.Root + "/shelf-life/run-quarantine-check";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Sweep_MovesTheExpiredStockToTheScrapArea_AndReleasesTheHolds()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var expired = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-OLD", 50m, Today.AddDays(3));
        var fresh = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-NEW", 40m, Today.AddDays(90));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reserved = await owner.PostAsJsonAsync(InventoryTestSupport.Root + "/reservations", new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, quantity = 20, lot_id = expired.Lot, source_type = "sales_orders", source_id = Guid.NewGuid() });
        var pick = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, expired.Lot, 10m);
        Assert.Equal(HttpStatusCode.Created, reserved.StatusCode);
        Assert.Equal(30m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));

        // The lot expires while it is reserved and waiting to be picked
        await factory.ExpireLotAsync(expired.Lot, Today.AddDays(-3));

        using var response = await owner.PostAsJsonAsync(Sweep, new { });
        using var again = await owner.PostAsJsonAsync(Sweep, new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1, 50m, 1, 1), (data.GetProperty("lots").GetInt32(), Number(data.GetProperty("quantity_moved")), data.GetProperty("reservations_released").GetInt32(), data.GetProperty("pick_lines_released").GetInt32()));
        var state = await factory.LotStateAsync(expired.Lot);
        Assert.Equal(("expired", true), (state.Status, state.Quarantined));
        Assert.NotNull(state.Location);
        Assert.Equal(new Dictionary<string, decimal> { ["scrap_expired"] = 50m }, await factory.LotQuantityByZoneAsync(expired.Lot));
        Assert.Equal(40m, await factory.BinLotQuantityAsync(stock.Bin, fresh.Lot));
        Assert.Equal("cancelled", await factory.PickLineStatusAsync(pick.Line));
        Assert.Equal(0m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
        var second = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 0m), (second.GetProperty("lots").GetInt32(), Number(second.GetProperty("quantity_moved"))));
        Assert.Equal("released", (await factory.LotStateAsync(fresh.Lot)).Status);
    }

    [Fact]
    public async Task Sweep_ReusesTheScrapBin_OfALotThatExpiredEarlier()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var first = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-ONE", 5m, Today.AddDays(-1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var one = await owner.PostAsJsonAsync(Sweep, new { });
        var second = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.OtherBin, "L-TWO", 7m, expiration: null, bestBefore: Today.AddDays(-2));

        using var two = await owner.PostAsJsonAsync(Sweep, new { });

        Assert.Equal(1, (await one.ReadJsonAsync()).GetProperty("data").GetProperty("lots").GetInt32());
        Assert.Equal(1, (await two.ReadJsonAsync()).GetProperty("data").GetProperty("lots").GetInt32());
        Assert.Equal((await factory.LotStateAsync(first.Lot)).Location, (await factory.LotStateAsync(second.Lot)).Location);
        Assert.Equal(new Dictionary<string, decimal> { ["scrap_expired"] = 7m }, await factory.LotQuantityByZoneAsync(second.Lot));
    }

    [Fact]
    public async Task Sweep_UsesTheScrapBinOfTheWarehouse_OrItsQuarantineBinWithoutOne()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var quarantine = await factory.AddZoneBinAsync(world.Tenant, stock.Warehouse, "quarantine");
        var lot = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-Q", 8m, Today.AddDays(-1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var viaQuarantine = await owner.PostAsJsonAsync(Sweep, new { });
        var scrap = await factory.AddZoneBinAsync(world.Tenant, stock.Warehouse, "scrap_expired");
        var other = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.OtherBin, "L-S", 9m, Today.AddDays(-1));
        using var viaScrap = await owner.PostAsJsonAsync(Sweep, new { });

        Assert.Equal(quarantine, (await factory.LotStateAsync(lot.Lot)).Location);
        Assert.Equal(scrap, (await factory.LotStateAsync(other.Lot)).Location);
        Assert.Equal(new Dictionary<string, decimal> { ["quarantine"] = 8m }, await factory.LotQuantityByZoneAsync(lot.Lot));
        Assert.Equal(HttpStatusCode.OK, viaQuarantine.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viaScrap.StatusCode);
    }

    [Fact]
    public async Task Sweep_LeavesBlockedLots_FreshLots_AndStockAlreadySetApart()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var blocked = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-BLK", 3m, Today.AddDays(-1), status: "blocked");
        var recalled = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-RCL", 3m, Today.AddDays(-1), status: "recalled");
        var future = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-FUT", 3m, Today.AddDays(400), bestBefore: Today.AddDays(-1));
        var undated = await factory.AddEmptyLotAsync(world.Tenant, stock.ItemA, "L-UNDATED");
        var segregatedBin = await factory.AddZoneBinAsync(world.Tenant, stock.Warehouse, "quarantine");
        var held = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, segregatedBin, "L-HELD", 4m, Today.AddDays(-1), status: "quarantine");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Sweep, new { });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1, 0m), (data.GetProperty("lots").GetInt32(), Number(data.GetProperty("quantity_moved"))));
        Assert.Equal("blocked", (await factory.LotStateAsync(blocked.Lot)).Status);
        Assert.Equal("recalled", (await factory.LotStateAsync(recalled.Lot)).Status);
        Assert.Equal(new Dictionary<string, decimal> { ["storage"] = 3m }, await factory.LotQuantityByZoneAsync(blocked.Lot));
        Assert.Equal("released", (await factory.LotStateAsync(future.Lot)).Status);
        Assert.Null((await factory.LotStateAsync(undated)).Status);
        var alreadyApart = await factory.LotStateAsync(held.Lot);
        Assert.Equal(("expired", true), (alreadyApart.Status, alreadyApart.Quarantined));
        Assert.Null(alreadyApart.Location);
        Assert.Equal(new Dictionary<string, decimal> { ["quarantine"] = 4m }, await factory.LotQuantityByZoneAsync(held.Lot));
    }

    [Fact]
    public async Task Sweep_JudgesOnTheDayAsked_AndAcceptsAnEmptyBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var lot = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-SOON", 6m, Today.AddDays(10));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var today = await owner.PostAsync(Sweep, content: null);
        var untouched = await factory.LotStateAsync(lot.Lot);
        using var later = await owner.PostAsJsonAsync(Sweep, new { as_of_date = Today.AddDays(11).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.Equal(0, (await today.ReadJsonAsync()).GetProperty("data").GetProperty("lots").GetInt32());
        Assert.Equal("released", untouched.Status);
        Assert.Equal(1, (await later.ReadJsonAsync()).GetProperty("data").GetProperty("lots").GetInt32());
        Assert.Equal("expired", (await factory.LotStateAsync(lot.Lot)).Status);
    }

    [Fact]
    public async Task Sweep_NeedsAManager_AndAValidDay()
    {
        var world = await factory.SeedInventoryWorldAsync("Sweep");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var byAdmin = await admin.PostAsJsonAsync(Sweep, new { });
        using var byMember = await member.PostAsJsonAsync(Sweep, new { });
        using var byReader = await reader.PostAsJsonAsync(Sweep, new { });
        using var byDenied = await denied.PostAsJsonAsync(Sweep, new { });
        using var badDay = await admin.PostAsJsonAsync(Sweep, new { as_of_date = "someday" });
        using var typedDay = await admin.PostAsJsonAsync(Sweep, new { as_of_date = 5 });

        Assert.Equal(HttpStatusCode.OK, byAdmin.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDay.StatusCode);
        Assert.True((await badDay.ReadJsonAsync()).GetProperty("errors").TryGetProperty("as_of_date", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typedDay.StatusCode);
    }

    private static decimal Number(JsonElement value) => value.ValueKind == JsonValueKind.String ? decimal.Parse(value.GetString()!, System.Globalization.CultureInfo.InvariantCulture) : value.GetDecimal();
}
