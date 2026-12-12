// <copyright file="WmsLoadUnitHandlingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Split, merge, seal, reopen and damage of load units, and the freeze and closed period refusals of WMS transfers.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsLoadUnitHandlingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task SplitSealReopenMergeAndDamage_FollowTheUnitContent()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuHandle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var pallet = await client.CreateUnitAsync(floor, "euro_pallet", floor.Storage);

        using var emptySeal = await client.UnitActionAsync(pallet, "seal", new { });
        using var pack = await client.UnitActionAsync(pallet, "pack", new { stock_item_id = floor.Fast, quantity = 6 });
        using var tooMuch = await client.UnitActionAsync(pallet, "split", new { lines = new[] { new { stock_item_id = floor.Fast, quantity = 7 } } });
        using var noLines = await client.UnitActionAsync(pallet, "split", new { container_type = "bag" });
        using var split = await client.UnitActionAsync(pallet, "split", new { container_type = "carton", lines = new[] { new { stock_item_id = floor.Fast, quantity = 2 } } });
        var carton = Guid.Parse((await split.ReportDataAsync()).GetProperty("id").GetString()!);
        using var seal = await client.UnitActionAsync(pallet, "seal", new { seal_number = "S-1" });
        using var sealedSplit = await client.UnitActionAsync(pallet, "split", new { lines = new[] { new { stock_item_id = floor.Fast, quantity = 1 } } });
        using var reopen = await client.UnitActionAsync(pallet, "reopen", new { });
        using var reopenAgain = await client.UnitActionAsync(pallet, "reopen", new { });
        using var self = await client.UnitActionAsync(carton, "merge", new { target_load_unit_id = carton });
        using var unknown = await client.UnitActionAsync(carton, "merge", new { target_load_unit_id = Guid.NewGuid() });
        using var merge = await client.UnitActionAsync(carton, "merge", new { target_load_unit_id = pallet });
        using var consumed = await client.UnitActionAsync(carton, "damage", new { });
        using var damage = await client.UnitActionAsync(pallet, "damage", new { notes = "Crushed" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptySeal.StatusCode);
        Assert.Equal(HttpStatusCode.OK, pack.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        (await noLines.ReadJsonAsync()).AssertErrors("container_type", "lines");
        Assert.Equal(HttpStatusCode.Created, split.StatusCode);
        Assert.Equal(HttpStatusCode.OK, seal.StatusCode);
        Assert.Equal(("sealed", "S-1"), ((await seal.ReportDataAsync()).GetProperty("status").GetString(), (await seal.ReportDataAsync()).GetProperty("seal_number").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sealedSplit.StatusCode);
        Assert.Equal("open", (await reopen.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopenAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("target_load_unit_id");
        Assert.Equal(6m, (await merge.ReportDataAsync()).GetProperty("metrics").GetProperty("quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, consumed.StatusCode);
        Assert.Equal(("damaged", "Crushed"), ((await damage.ReportDataAsync()).GetProperty("status").GetString(), (await damage.ReportDataAsync()).GetProperty("notes").GetString()));
    }

    [Fact]
    public async Task Move_IsRefusedWhileACountFreezesTheWarehouseOrThePeriodIsClosed()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuFreeze");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var pallet = await client.CreateUnitAsync(floor, "euro_pallet", floor.Storage);
        using var pack = await client.UnitActionAsync(pallet, "pack", new { stock_item_id = floor.Fast, quantity = 3 });

        var count = await factory.FreezeWarehouseAsync(world.Tenant, floor.Warehouse);
        using var frozen = await client.UnitActionAsync(pallet, "move", new { destination_bin_id = floor.PickNear });
        await factory.CancelCountAsync(count);
        using var moved = await client.UnitActionAsync(pallet, "move", new { destination_bin_id = floor.PickNear });
        await factory.ClosePeriodAsync(world.Tenant, floor.Warehouse);
        using var closed = await client.UnitActionAsync(pallet, "move", new { destination_bin_id = floor.Storage });

        Assert.Equal(HttpStatusCode.OK, pack.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        (await frozen.ReadJsonAsync()).AssertErrors("bin");
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal((7m, 3m), (await factory.StockOnHandAsync(floor.Storage, floor.Fast), await factory.StockOnHandAsync(floor.PickNear, floor.Fast)));
    }

    [Fact]
    public async Task Seal_AcceptsAStoredUnit()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuStored");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var pallet = await client.CreateUnitAsync(floor, "euro_pallet", floor.Storage);
        await factory.PackAsync(world.Tenant, pallet, floor.Fast, 1m);
        await factory.SetLoadUnitStatusAsync(pallet, WmsLoadUnitStatuses.Stored);

        using var seal = await client.UnitActionAsync(pallet, "seal", new { seal_number = new string('s', 61) });
        using var accepted = await client.UnitActionAsync(pallet, "seal", new { });

        (await seal.ReadJsonAsync()).AssertErrors("seal_number");
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
    }
}
