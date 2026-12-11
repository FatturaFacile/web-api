// <copyright file="InventoryMovementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryMovementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/movements";

    [Fact]
    public async Task Index_ListsTheMovementsNewestFirst_WithTheirItemAndBins()
    {
        var world = await factory.SeedInventoryWorldAsync("Mov");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await SeedMovementsAsync(world.Tenant, stock);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root);
        using var byItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemA}");
        using var otherItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemB}");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var otherWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var byType = await owner.GetAtAsync($"{Root}?movement_type=ADJUSTMENT_OUT");
        using var badUuid = await owner.GetAtAsync($"{Root}?stock_item_id=nope");
        using var values = await owner.GetAtAsync($"{Root}?grid_values=movement_type");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        Assert.Equal("ADJUSTMENT_OUT", rows[0].GetProperty("movement_type").GetString());
        Assert.Equal(-3m, rows[0].GetProperty("signed_quantity").GetDecimal());
        Assert.Equal(3m, rows[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(stock.Bin.ToString(), rows[0].GetProperty("source_bin_id").GetString());
        Assert.Equal(8, rows[0].GetProperty("movement_number").GetString()!.Length);
        Assert.Equal("Item A", rows[0].GetProperty("item").GetProperty("name").GetString());
        Assert.Equal("B1", rows[0].GetProperty("source_bin").GetProperty("code").GetString());
        Assert.Equal("ADJUSTMENT_IN", rows[1].GetProperty("movement_type").GetString());
        Assert.Equal(10m, rows[1].GetProperty("signed_quantity").GetDecimal());
        Assert.Equal(20m, rows[1].GetProperty("total_valuation").GetDecimal());
        Assert.Equal(stock.OtherBin.ToString(), rows[1].GetProperty("destination_bin").GetProperty("id").GetString());
        Assert.Equal(stock.Lot.ToString(), rows[1].GetProperty("stock_lot_id").GetString());
        Assert.Equal("count", rows[1].GetProperty("reference_type").GetString());
        Assert.Equal(2, (await byItem.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherItem.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await byWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byType.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badUuid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Index_IsTenantScoped_AndNeedsTheModuleAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Mov");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await SeedMovementsAsync(world.Tenant, stock);
        var foreign = await factory.SeedInventoryWorldAsync("Mov");
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var foreignList = await stranger.GetAtAsync(Root);
        using var deniedList = await denied.GetAtAsync(Root);
        using var anonymousList = await anonymous.GetAtAsync(Root);

        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private async Task SeedMovementsAsync(Guid tenant, InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var incoming = new StockMovement(null, StockMovement.In, 10m);
            incoming.AssignTenant(tenant);
            incoming.AssignWarehouse(stock.Warehouse);
            incoming.Document(2m, "count", null, "found stock");
            incoming.RecordDoubleEntry(stock.ItemA, null, stock.OtherBin, stock.Lot, "PCE", 20m, StockMovement.AdjustmentIn);
            incoming.Execute("count", null, null, DateTime.UtcNow.AddMinutes(-5));
            _ = ctx.StockMovements.Add(incoming);
            _ = await ctx.SaveChangesAsync();

            var outgoing = new StockMovement(null, StockMovement.Out, 3m);
            outgoing.AssignTenant(tenant);
            outgoing.AssignWarehouse(stock.Warehouse);
            outgoing.Document(2m, null, null, null);
            outgoing.RecordDoubleEntry(stock.ItemA, stock.Bin, null, null, "PCE", 6m, StockMovement.AdjustmentOut);
            outgoing.Execute(null, null, null, DateTime.UtcNow);
            _ = ctx.StockMovements.Add(outgoing);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
}
