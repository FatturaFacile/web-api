// <copyright file="ProcurementReceiptStockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementReceiptsReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The stock movements of the procurement receive, inspection and return routes, and the landed costs that need them.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ProcurementReceiptStockTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Receipt_BooksStockAndCostLayers_LandedCostsReachThem_AndAReturnTakesThemOut()
    {
        var (world, client) = await StartAsync("PrStock");
        using var owner = client;
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (null, 5m));

        var receipt = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[0], quantity_received = 10m }), HttpStatusCode.Created);

        Assert.Equal(10m, await factory.OnHandAsync(world.PlainItem, world.Bin));
        var booked = receipt.GetProperty("lines")[0];
        Assert.Equal(world.Bin.ToString(), booked.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(10m, await factory.ReadAsync(async ctx => (await ctx.Set<StockItem>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(i => i.Id == world.PlainItem)).CurrentMovingAverageCost));

        using var created = await client.PostAsJsonAsync(InventoryLandedCostSupport.Root, new { document_date = DateText(0), cost_type = "freight", allocation_key = "quantity", currency = "EUR", total_amount = 20m, receipt_ids = new[] { receipt.GetProperty("id").GetString() } });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var applied = await client.PostAsJsonAsync($"{InventoryLandedCostSupport.Root}/{(await created.DataAsync()).GetProperty("id").GetString()}/apply", new { });
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        using var layers = await client.GetAtAsync($"{InventoryTestSupport.Root}/valuation/cost-layers?item_id={world.PlainItem}");
        var layer = Assert.Single((await layers.DataAsync()).EnumerateArray().ToList());
        Assert.Equal(2m, layer.GetProperty("landed_cost_unit").GetDecimal());

        _ = await client.PostForDataAsync(OrderPath(order, "returns"), ReturnBody(lines[0], 3m), HttpStatusCode.Created);
        Assert.Equal(7m, await factory.OnHandAsync(world.PlainItem, world.Bin));

        // A line without a stock item is received without any stock movement.
        var service = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[1], quantity_received = 5m }), HttpStatusCode.Created);
        Assert.Equal(JsonValueKind.Null, service.GetProperty("lines")[0].GetProperty("warehouse_bin_id").ValueKind);
    }

    [Fact]
    public async Task InspectedReceipt_WaitsInQuarantine_UntilReleased_AndReturnsLeaveQuarantineFirst()
    {
        var (world, client) = await StartAsync("PrStockQc");
        using var owner = client;
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 10m));

        var receipt = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), Inspected(world, new { purchase_order_line_id = lines[0], quantity_received = 10m, lot_number = "L-1" }), HttpStatusCode.Created);
        Assert.Equal((10m, 0m), (await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)));
        Assert.True(await LotQuarantinedAsync(world.LotItem));

        var lineId = receipt.GetProperty("lines")[0].GetProperty("id").GetString();
        _ = await client.PostForDataAsync($"{GoodsReceiptsRoot}/{receipt.GetProperty("id").GetString()}/inspection", new { results = new[] { new { purchase_receipt_line_id = lineId, quantity_released = 8m } } }, HttpStatusCode.OK);
        Assert.Equal((2m, 8m), (await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)));

        _ = await client.PostForDataAsync(OrderPath(order, "returns"), ReturnBody(lines[0], 3m), HttpStatusCode.Created);
        Assert.Equal((0m, 7m), (await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)));
    }

    [Fact]
    public async Task TrackedItems_NeedTheirNumbers_AndTheBinMustBelongToTheWarehouse()
    {
        var (world, client) = await StartAsync("PrStockTrace");
        using var owner = client;
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 10m), (world.SerialCatalog, 4m), (world.PlainCatalog, 4m));

        using var noLot = await client.PostAsJsonAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[0], quantity_received = 1m }));
        using var noSerials = await client.PostAsJsonAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[1], quantity_received = 2m, serial_numbers = new[] { "A" } }));
        using var foreignBin = await client.PostAsJsonAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[2], quantity_received = 1m, warehouse_bin_id = world.OtherBin }));
        (await noLot.ReadJsonAsync()).AssertErrors("lines.0.lot_number");
        (await noSerials.ReadJsonAsync()).AssertErrors("lines.0.serial_numbers");
        (await foreignBin.ReadJsonAsync()).AssertErrors("lines.0.warehouse_bin_id");
        Assert.Equal(0m, await factory.OnHandAsync(world.LotItem, world.Bin));

        var named = await factory.AddExtraBinAsync(world, "storage");
        _ = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[1], quantity_received = 2m, serial_numbers = new[] { "A", "B" } }, new { purchase_order_line_id = lines[2], quantity_received = 1m, warehouse_bin_id = named }), HttpStatusCode.Created);
        Assert.Equal((2m, 1m), (await factory.OnHandAsync(world.SerialItem, world.Bin), await factory.OnHandAsync(world.PlainItem, named)));
        using var duplicate = await client.PostAsJsonAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[1], quantity_received = 1m, serial_numbers = new[] { "A" } }));
        (await duplicate.ReadJsonAsync()).AssertErrors("lines.0.serial_numbers");

        // Two lines of one receipt that share the item, the bin and the lot end up on one quant.
        _ = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), Body(world, new { purchase_order_line_id = lines[0], quantity_received = 2m, lot_number = "L-2" }, new { purchase_order_line_id = lines[0], quantity_received = 3m, lot_number = "L-2" }), HttpStatusCode.Created);
        Assert.Equal(5m, await factory.OnHandAsync(world.LotItem, world.Bin));
    }

    [Fact]
    public async Task WarehouseWithoutBins_GetsTheReceivingAndQuarantineBins()
    {
        var (world, client) = await StartAsync("PrStockBins");
        using var owner = client;
        var empty = await factory.AddEmptyWarehouseAsync(world);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));

        _ = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN", received_date = DateText(0), warehouse_id = empty, lines = new[] { new { purchase_order_line_id = lines[0], quantity_received = 4m } } }, HttpStatusCode.Created);
        _ = await client.PostForDataAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN", received_date = DateText(0), warehouse_id = empty, inspection_required = true, lines = new[] { new { purchase_order_line_id = lines[0], quantity_received = 2m } } }, HttpStatusCode.Created);

        var zones = await factory.ReadAsync(async ctx => await ctx.Set<WarehouseZone>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(z => z.WarehouseId == empty).Select(z => z.ZoneType).ToListAsync());
        Assert.Equal(["quarantine", "receiving"], zones.Order(StringComparer.Ordinal));
    }

    private static object Body(GoodsReceivingWorld world, params object[] lines) => new { warehouse_id = world.Warehouse, supplier_delivery_note_ref = "DN-" + lines.Length.ToString(CultureInfo.InvariantCulture), received_date = DateText(0), lines };

    private static object Inspected(GoodsReceivingWorld world, params object[] lines) => new { warehouse_id = world.Warehouse, supplier_delivery_note_ref = "DN-QC", received_date = DateText(0), inspection_required = true, lines };

    private Task<bool> LotQuarantinedAsync(Guid item) =>
        factory.ReadAsync(async ctx => (await ctx.Set<StockLot>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(l => l.StockItemId == item)).IsQuarantined);

    private async Task<(GoodsReceivingWorld World, HttpClient Client)> StartAsync(string label)
    {
        var world = await factory.SeedGoodsReceivingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }
}
