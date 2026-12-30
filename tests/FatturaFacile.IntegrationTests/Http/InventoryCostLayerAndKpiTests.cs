// <copyright file="InventoryCostLayerAndKpiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCostLayerAndKpiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Valuation = InventoryTestSupport.Root + "/valuation";
    private const string Kpis = InventoryTestSupport.Root + "/kpis";
    private const string InTransit = InventoryTestSupport.Root + "/in-transit";
    private const string Orders = InventoryTestSupport.Root + "/transfer-orders";

    private static string Today => Day(0);

    [Fact]
    public async Task CostLayers_ConsumeTheReceiptsOldestFirst_AndFilter()
    {
        var world = await factory.SeedInventoryWorldAsync("LayerFifo");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (null, stock.Bin), 100m, DateTime.UtcNow.AddDays(-5));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (null, stock.Bin), 200m, DateTime.UtcNow.AddDays(-3));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (stock.Bin, null), 150m, DateTime.UtcNow.AddDays(-1));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (stock.Bin, stock.OtherBin), 10m, DateTime.UtcNow.AddDays(-1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync($"{Valuation}/cost-layers?item_id={stock.ItemB}");
        using var open = await owner.GetAtAsync($"{Valuation}/cost-layers?item_id={stock.ItemB}&open_only=true&warehouse_id={stock.Warehouse}");
        using var otherLot = await owner.GetAtAsync($"{Valuation}/cost-layers?item_id={stock.ItemB}&lot_id={stock.Lot}");
        using var second = await owner.GetAtAsync($"{Valuation}/cost-layers?item_id={stock.ItemB}&per_page=1&page=2");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        var layers = (await all.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(2, layers.Count);
        Assert.Equal((1, 100m, 0m, 1m, 1m), (layers[0].GetProperty("layer_sequence").GetInt32(), layers[0].GetProperty("original_quantity").GetDecimal(), layers[0].GetProperty("remaining_quantity").GetDecimal(), layers[0].GetProperty("unit_cost").GetDecimal(), layers[0].GetProperty("effective_unit_cost").GetDecimal()));
        Assert.Equal((2, 200m, 150m, 0m), (layers[1].GetProperty("layer_sequence").GetInt32(), layers[1].GetProperty("original_quantity").GetDecimal(), layers[1].GetProperty("remaining_quantity").GetDecimal(), layers[1].GetProperty("landed_cost_unit").GetDecimal()));
        Assert.Equal((stock.ItemB.ToString(), stock.Warehouse.ToString()), (layers[1].GetProperty("item_id").GetString(), layers[1].GetProperty("warehouse_id").GetString()));
        Assert.False(string.IsNullOrEmpty(layers[0].GetProperty("source_type").GetString()));
        Assert.Equal(JsonValueKind.Null, layers[0].GetProperty("lot_id").ValueKind);
        var onlyOpen = Assert.Single((await open.DataAsync()).EnumerateArray());
        Assert.Equal(2, onlyOpen.GetProperty("layer_sequence").GetInt32());
        Assert.Empty((await otherLot.DataAsync()).EnumerateArray());
        var page = await second.ReadJsonAsync();
        Assert.Equal(2, Assert.Single(page.GetProperty("data").EnumerateArray()).GetProperty("layer_sequence").GetInt32());
        Assert.Equal((2, 2, 1), (page.GetProperty("meta").GetProperty("total").GetInt32(), page.GetProperty("meta").GetProperty("last_page").GetInt32(), page.GetProperty("meta").GetProperty("per_page").GetInt32()));
    }

    [Fact]
    public async Task CostLayers_ValidateTheQuery_AndTheAccess_AndStayInsideTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("LayerRules");
        var foreign = await factory.SeedStockAsync(world.Foreign);
        await factory.AddMovementAsync(world.Foreign, foreign.ItemA, (null, foreign.Bin), 5m, DateTime.UtcNow.AddDays(-2));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var tooBig = await owner.GetAtAsync($"{Valuation}/cost-layers?per_page=201");
        using var zero = await owner.GetAtAsync($"{Valuation}/cost-layers?page=0");
        using var typed = await owner.GetAtAsync($"{Valuation}/cost-layers?item_id=nope&per_page=many");
        using var mine = await reader.GetAtAsync($"{Valuation}/cost-layers");
        using var forbidden = await denied.GetAtAsync($"{Valuation}/cost-layers");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooBig.StatusCode);
        Assert.True((await tooBig.ReadJsonAsync()).GetProperty("errors").TryGetProperty("per_page", out _));
        Assert.True((await zero.ReadJsonAsync()).GetProperty("errors").TryGetProperty("page", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typedErrors.TryGetProperty("item_id", out _));
        Assert.True(typedErrors.TryGetProperty("per_page", out _));
        Assert.Empty((await mine.DataAsync()).EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Summary_ValuesEveryActiveItem_WithTheMethodOfEach()
    {
        var world = await factory.SeedInventoryWorldAsync("ValSummary");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var other = await factory.AddPlainWarehouseAsync(world.Tenant, "SUM-EMPTY");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var effective = await owner.GetAtAsync($"{Valuation}/summary");
        using var forced = await owner.GetAtAsync($"{Valuation}/summary?valuation_method=standard_cost");
        using var limited = await owner.GetAtAsync($"{Valuation}/summary?warehouse_id={other}&valuation_method=AVCO");

        var summary = await effective.DataAsync();
        Assert.Equal(("effective", 2, 1000m), (summary.GetProperty("valuation_method").GetString(), summary.GetProperty("items_count").GetInt32(), summary.GetProperty("total_valuation").GetDecimal()));
        var items = summary.GetProperty("items").EnumerateArray().ToList();
        var itemA = items.Single(i => string.Equals(i.GetProperty("item_id").GetString(), stock.ItemA.ToString(), StringComparison.Ordinal));
        Assert.Equal(1000m, itemA.GetProperty("valuation").GetDecimal());
        Assert.Equal(0m, items.Single(i => string.Equals(i.GetProperty("item_id").GetString(), stock.ItemB.ToString(), StringComparison.Ordinal)).GetProperty("valuation").GetDecimal());
        var standard = await forced.DataAsync();
        Assert.Equal("standard_cost", standard.GetProperty("valuation_method").GetString());
        Assert.All(standard.GetProperty("items").EnumerateArray(), i => Assert.Equal("standard_cost", i.GetProperty("method").GetString()));
        var empty = await limited.DataAsync();
        Assert.Equal((other.ToString(), 0m), (empty.GetProperty("warehouse_id").GetString(), empty.GetProperty("total_valuation").GetDecimal()));
        Assert.All(empty.GetProperty("items").EnumerateArray(), i => Assert.Equal("weighted_average", i.GetProperty("method").GetString()));
    }

    [Fact]
    public async Task Summary_ValidatesTheQuery_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("SummaryRules");
        var foreign = await factory.AddPlainWarehouseAsync(world.Foreign, "SUM-FOREIGN");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var method = await owner.GetAtAsync($"{Valuation}/summary?valuation_method=lifo");
        using var unknown = await owner.GetAtAsync($"{Valuation}/summary?warehouse_id={Guid.NewGuid()}");
        using var other = await owner.GetAtAsync($"{Valuation}/summary?warehouse_id={foreign}");
        using var forbidden = await denied.GetAtAsync($"{Valuation}/summary");

        Assert.True((await method.ReadJsonAsync()).GetProperty("errors").TryGetProperty("valuation_method", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Kpis_ReportTheConsumptionTurnoverAndDeadStock()
    {
        var world = await factory.SeedInventoryWorldAsync("KpiMain");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemA, stock.Bin, 100m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Kpis}?from={Day(-7)}&to={Today}&dead_stock_days=30");
        using var dead = await owner.GetAtAsync($"{Kpis}?from={Day(-7)}&to={Today}&dead_stock_days=1&warehouse_id={stock.Warehouse}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var kpis = await response.DataAsync();
        Assert.Equal((Day(-7), Today, 8, 100m), (kpis.GetProperty("from").GetString(), kpis.GetProperty("to").GetString(), kpis.GetProperty("period_days").GetInt32(), kpis.GetProperty("consumption_value").GetDecimal()));
        Assert.True(kpis.GetProperty("stock_value_end").GetDecimal() > 0m);
        Assert.NotEqual(JsonValueKind.Null, kpis.GetProperty("inventory_turnover").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, kpis.GetProperty("coverage_days").ValueKind);
        var fresh = kpis.GetProperty("dead_stock");
        Assert.Equal((30, 0, 0m), (fresh.GetProperty("days").GetInt32(), fresh.GetProperty("items_count").GetInt32(), fresh.GetProperty("value").GetDecimal()));
        var accuracy = kpis.GetProperty("accuracy");
        Assert.Equal((0, 0, 0m), (accuracy.GetProperty("counted_lines").GetInt32(), accuracy.GetProperty("exact_lines").GetInt32(), accuracy.GetProperty("absolute_difference_value").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, accuracy.GetProperty("accuracy_percent").ValueKind);

        var stale = (await dead.DataAsync()).GetProperty("dead_stock");
        var row = Assert.Single(stale.GetProperty("items").EnumerateArray());
        Assert.Equal((1, stock.ItemA.ToString(), stock.Warehouse.ToString()), (stale.GetProperty("items_count").GetInt32(), row.GetProperty("stock_item_id").GetString(), (await dead.DataAsync()).GetProperty("warehouse_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, row.GetProperty("last_consumed_at").ValueKind);
        Assert.True(stale.GetProperty("value").GetDecimal() > 0m);
    }

    [Fact]
    public async Task Kpis_OfAnEmptyWarehouse_HaveNoTurnoverAndNoCoverage()
    {
        var world = await factory.SeedInventoryWorldAsync("KpiEmpty");
        var empty = await factory.AddPlainWarehouseAsync(world.Tenant, "KPI-EMPTY");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Kpis}?from={Today}&to={Today}&dead_stock_days=10&warehouse_id={empty}");

        var kpis = await response.DataAsync();
        Assert.Equal((1, 0m, 0m), (kpis.GetProperty("period_days").GetInt32(), kpis.GetProperty("average_stock_value").GetDecimal(), kpis.GetProperty("consumption_value").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, kpis.GetProperty("inventory_turnover").ValueKind);
        Assert.Equal(JsonValueKind.Null, kpis.GetProperty("coverage_days").ValueKind);
    }

    [Fact]
    public async Task Kpis_ValidateTheQuery_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("KpiRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var missing = await owner.GetAtAsync(Kpis);
        using var reversed = await owner.GetAtAsync($"{Kpis}?from={Today}&to={Day(-3)}&dead_stock_days=5");
        using var future = await owner.GetAtAsync($"{Kpis}?from={Today}&to={Day(4)}&dead_stock_days=5");
        using var days = await owner.GetAtAsync($"{Kpis}?from={Day(-2)}&to={Today}&dead_stock_days=3651&warehouse_id={Guid.NewGuid()}");
        using var zero = await owner.GetAtAsync($"{Kpis}?from={Day(-2)}&to={Today}&dead_stock_days=0");
        using var forbidden = await denied.GetAtAsync($"{Kpis}?from={Day(-2)}&to={Today}&dead_stock_days=5");

        var missingErrors = (await missing.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "from", "to", "dead_stock_days" })
        {
            Assert.True(missingErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await reversed.ReadJsonAsync()).GetProperty("errors").TryGetProperty("to", out _));
        Assert.True((await future.ReadJsonAsync()).GetProperty("errors").TryGetProperty("to", out _));
        var daysErrors = (await days.ReadJsonAsync()).GetProperty("errors");
        Assert.True(daysErrors.TryGetProperty("dead_stock_days", out _));
        Assert.True(daysErrors.TryGetProperty("warehouse_id", out _));
        Assert.True((await zero.ReadJsonAsync()).GetProperty("errors").TryGetProperty("dead_stock_days", out _));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task InTransit_ListsTheShippedLines_UntilTheyAreReceived()
    {
        var world = await factory.SeedInventoryWorldAsync("TransitList");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (destination, _) = await factory.AddTransferWarehouseAsync(world.Tenant);
        var (otherDestination, _) = await factory.AddTransferWarehouseAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        // The line names its lot, which the list then carries
        var order = await ShipAsync(owner, stock.Warehouse, destination, stock.ItemA, 100, stock.Lot);

        using var all = await owner.GetAtAsync(InTransit);
        using var toDestination = await reader.GetAtAsync($"{InTransit}?destination_warehouse_id={destination}");
        using var elsewhere = await owner.GetAtAsync($"{InTransit}?destination_warehouse_id={otherDestination}");

        var line = Assert.Single((await all.DataAsync()).EnumerateArray());
        Assert.Equal((order, "in_transit", stock.Warehouse.ToString(), destination.ToString(), stock.ItemA.ToString(), 100m, 0m, 0m, 100m), (line.GetProperty("transfer_order_id").GetString(), line.GetProperty("status").GetString(), line.GetProperty("source_warehouse_id").GetString(), line.GetProperty("destination_warehouse_id").GetString(), line.GetProperty("stock_item_id").GetString(), line.GetProperty("shipped_qty").GetDecimal(), line.GetProperty("received_qty").GetDecimal(), line.GetProperty("damaged_qty").GetDecimal(), line.GetProperty("outstanding_qty").GetDecimal()));
        Assert.StartsWith("TO-", line.GetProperty("transfer_number").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("SKU-A-", line.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal(stock.Lot.ToString(), line.GetProperty("lot_id").GetString());
        Assert.NotEqual(JsonValueKind.Null, line.GetProperty("transit_bin_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, line.GetProperty("shipped_at").ValueKind);
        Assert.Single((await toDestination.DataAsync()).EnumerateArray());
        Assert.Empty((await elsewhere.DataAsync()).EnumerateArray());

        var lineId = await FirstLineAsync(owner, order);
        using var received = await owner.PostAsJsonAsync($"{Orders}/{order}/receive", new { lines = new[] { new { line_id = lineId, quantity = 100 } } });
        Assert.Equal(HttpStatusCode.OK, received.StatusCode);
        Assert.Empty((await (await owner.GetAtAsync(InTransit)).DataAsync()).EnumerateArray());
    }

    [Fact]
    public async Task InTransit_ValidatesTheDestination_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("TransitRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var unknown = await owner.GetAtAsync($"{InTransit}?destination_warehouse_id={Guid.NewGuid()}");
        using var typed = await owner.GetAtAsync($"{InTransit}?destination_warehouse_id=nope");
        using var forbidden = await denied.GetAtAsync(InTransit);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await typed.ReadJsonAsync()).GetProperty("errors").TryGetProperty("destination_warehouse_id", out _));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static string Day(int offset) => DateTime.UtcNow.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<string> ShipAsync(HttpClient client, Guid source, Guid destination, Guid item, int quantity, Guid? lot = null)
    {
        using var created = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = source, destination_warehouse_id = destination, lines = new[] { new { stock_item_id = item, lot_id = lot, quantity } } });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.DataAsync()).GetProperty("id").GetString()!;
        foreach (var step in new[] { "approve", "ship" })
        {
            using var response = await client.PostAsync($"{Orders}/{id}/{step}", content: null);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        return id;
    }

    private static async Task<string> FirstLineAsync(HttpClient client, string order)
    {
        using var response = await client.GetAtAsync($"{Orders}/{order}");
        return (await response.DataAsync()).GetProperty("lines")[0].GetProperty("id").GetString()!;
    }
}
