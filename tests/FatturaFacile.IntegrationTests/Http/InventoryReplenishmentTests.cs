// <copyright file="InventoryReplenishmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryReplenishmentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/replenishment/suggestions";
    private const string Rules = InventoryTestSupport.Root + "/reorder-rules";

    [Fact]
    public async Task Suggestions_OrderUpToTheMaximum_WhenTheStockIsAtTheReorderPoint()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier AG");
        var ruleA = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemA, new { reorder_point = 600, max_stock_level = 1000, economic_order_quantity = 100, lead_time_days = 12, preferred_supplier_id = supplier });
        var ruleB = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemB, new { reorder_point = 0, max_stock_level = 20, economic_order_quantity = 50 });

        using var response = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        var a = rows[0];
        Assert.Equal(ruleA, a.GetProperty("rule_id").GetString());
        Assert.Equal(stock.ItemA.ToString(), a.GetProperty("stock_item_id").GetString());
        Assert.StartsWith("SKU-A-", a.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal(500m, a.GetProperty("available").GetDecimal());
        Assert.True(a.GetProperty("needs_replenishment").GetBoolean());
        Assert.Equal(500m, a.GetProperty("suggested_quantity").GetDecimal());
        Assert.Equal(supplier.ToString(), a.GetProperty("preferred_supplier_id").GetString());
        Assert.Equal(12, a.GetProperty("lead_time_days").GetInt32());
        var b = rows[1];
        Assert.Equal(ruleB, b.GetProperty("rule_id").GetString());
        Assert.Equal(0m, b.GetProperty("available").GetDecimal());
        Assert.True(b.GetProperty("needs_replenishment").GetBoolean());
        Assert.Equal(50m, b.GetProperty("suggested_quantity").GetDecimal());
    }

    [Fact]
    public async Task Suggestions_SuggestNothing_WhenTheStockIsAboveTheReorderPoint_AndOnlyNeededKeepsTheRest()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemA, new { reorder_point = 100, max_stock_level = 1000, economic_order_quantity = 100 });
        var needed = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemB, new { reorder_point = 5, max_stock_level = 6, economic_order_quantity = 10 });

        using var all = await owner.GetAtAsync(Root);
        using var onlyNeeded = await owner.GetAtAsync($"{Root}?only_needed=1");
        using var notOnlyNeeded = await owner.GetAtAsync($"{Root}?only_needed=0");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.False(rows[0].GetProperty("needs_replenishment").GetBoolean());
        Assert.Equal(0m, rows[0].GetProperty("suggested_quantity").GetDecimal());
        var kept = Assert.Single((await onlyNeeded.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(needed, kept.GetProperty("rule_id").GetString());
        Assert.Equal(2, (await notOnlyNeeded.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Suggestions_CountOnlyWhatTheWarehouseCanStillGive()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var quarantine = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "quarantine", "storage");
        var transit = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "transit", "storage");
        _ = await factory.AddQuantAsync(world.Tenant, quarantine.Bin, stock.ItemB, 70m);
        _ = await factory.AddQuantAsync(world.Tenant, transit.Bin, stock.ItemB, 30m);
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 9m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var held = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/pick-lists", new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 40 } } });
        Assert.Equal(HttpStatusCode.Created, held.StatusCode);
        _ = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemA, new { reorder_point = 460, max_stock_level = 500, economic_order_quantity = 10 });
        _ = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemB, new { reorder_point = 9, max_stock_level = 12, economic_order_quantity = 1 });

        using var response = await owner.GetAtAsync(Root);

        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(460m, rows[0].GetProperty("available").GetDecimal());
        Assert.True(rows[0].GetProperty("needs_replenishment").GetBoolean());
        Assert.Equal(40m, rows[0].GetProperty("suggested_quantity").GetDecimal());
        Assert.Equal(9m, rows[1].GetProperty("available").GetDecimal());
        Assert.Equal(3m, rows[1].GetProperty("suggested_quantity").GetDecimal());
    }

    [Fact]
    public async Task Suggestions_LeaveOutTheStockOfQuarantinedLots_AndOtherWarehouses()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        var elsewhere = await factory.AddBinAsync(world.Tenant, otherWarehouse, "storage", "storage");
        _ = await factory.AddQuantAsync(world.Tenant, elsewhere.Bin, stock.ItemA, 11m);
        await factory.QuarantineLotAsync(stock.Lot);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemA, new { reorder_point = 0, max_stock_level = 50, economic_order_quantity = 5 });
        var inOther = await CreateRuleAsync(owner, otherWarehouse, stock.ItemA, new { reorder_point = 20, max_stock_level = 50, economic_order_quantity = 5 });

        using var all = await owner.GetAtAsync(Root);
        using var one = await owner.GetAtAsync($"{Root}?warehouse_id={otherWarehouse}");
        using var none = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(0m, rows[0].GetProperty("available").GetDecimal());
        Assert.Equal(50m, rows[0].GetProperty("suggested_quantity").GetDecimal());
        Assert.Equal(11m, rows[1].GetProperty("available").GetDecimal());
        Assert.Equal(39m, rows[1].GetProperty("suggested_quantity").GetDecimal());
        var only = Assert.Single((await one.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(inOther, only.GetProperty("rule_id").GetString());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Suggestions_FollowTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await CreateRuleAsync(owner, stock.Warehouse, stock.ItemA, new { reorder_point = 10, max_stock_level = 50, economic_order_quantity = 5 });

        using var read = await reader.GetAtAsync(Root);
        using var byDenied = await denied.GetAtAsync(Root);
        using var byStranger = await stranger.GetAtAsync(Root);

        Assert.Equal(1, (await read.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(0, (await byStranger.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static async Task<string> CreateRuleAsync(HttpClient client, Guid warehouse, Guid item, object levels)
    {
        var body = JsonSerializer.SerializeToElement(levels);
        var fields = body.EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value.Clone());
        fields["warehouse_id"] = warehouse;
        fields["stock_item_id"] = item;
        fields["min_stock_level"] = 0;
        using var response = await client.PostAsJsonAsync(Rules, fields);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }
}
