// <copyright file="InventoryReorderRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryReorderRuleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/reorder-rules";

    [Fact]
    public async Task Create_StoresTheRule_WithTheDefaultLeadTimeAndAutoRequisition()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 5, reorder_point = 10.5, max_stock_level = 100, economic_order_quantity = 25 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("stock_item_id").GetString());
        Assert.Equal(5m, data.GetProperty("min_stock_level").GetDecimal());
        Assert.Equal(10.5m, data.GetProperty("reorder_point").GetDecimal());
        Assert.Equal(100m, data.GetProperty("max_stock_level").GetDecimal());
        Assert.Equal(25m, data.GetProperty("economic_order_quantity").GetDecimal());
        Assert.Equal(7, data.GetProperty("lead_time_days").GetInt32());
        Assert.True(data.GetProperty("auto_trigger_requisition").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("preferred_supplier_id").ValueKind);
    }

    [Fact]
    public async Task Create_AcceptsTheSupplyOptions()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier AG");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 0, reorder_point = 0, max_stock_level = 0, economic_order_quantity = 1, lead_time_days = 30, preferred_supplier_id = supplier, auto_trigger_requisition = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(30, data.GetProperty("lead_time_days").GetInt32());
        Assert.Equal(supplier.ToString(), data.GetProperty("preferred_supplier_id").GetString());
        Assert.False(data.GetProperty("auto_trigger_requisition").GetBoolean());
    }

    [Fact]
    public async Task Create_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), stock_item_id = Guid.NewGuid(), min_stock_level = -1, reorder_point = -1, max_stock_level = -1, economic_order_quantity = 0, lead_time_days = 4000, preferred_supplier_id = Guid.NewGuid() });
        using var negativeLead = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 1, reorder_point = 2, max_stock_level = 3, economic_order_quantity = 1, lead_time_days = -1 });
        using var typed = await owner.PostAsJsonAsync(Root, new { warehouse_id = "nope", stock_item_id = 3, min_stock_level = "many", reorder_point = "x", max_stock_level = "y", economic_order_quantity = "z", lead_time_days = "soon", preferred_supplier_id = "x", auto_trigger_requisition = "maybe" });

        foreach (var response in new[] { empty, invalid, negativeLead, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "min_stock_level", "reorder_point", "max_stock_level", "economic_order_quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "min_stock_level", "reorder_point", "max_stock_level", "economic_order_quantity", "lead_time_days", "preferred_supplier_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await negativeLead.ReadJsonAsync()).GetProperty("errors").TryGetProperty("lead_time_days", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "min_stock_level", "reorder_point", "max_stock_level", "economic_order_quantity", "lead_time_days", "preferred_supplier_id", "auto_trigger_requisition" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Create_KeepsTheLevelsConsistent_AndOneRulePerItemAndWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var pointBelowMinimum = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 10, reorder_point = 5, max_stock_level = 100, economic_order_quantity = 1 });
        using var maximumBelowPoint = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 1, reorder_point = 50, max_stock_level = 20, economic_order_quantity = 1 });
        using var first = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 1, reorder_point = 5, max_stock_level = 20, economic_order_quantity = 1 });
        using var second = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, min_stock_level = 1, reorder_point = 5, max_stock_level = 20, economic_order_quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, pointBelowMinimum.StatusCode);
        Assert.True((await pointBelowMinimum.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reorder_point", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, maximumBelowPoint.StatusCode);
        Assert.True((await maximumBelowPoint.ReadJsonAsync()).GetProperty("errors").TryGetProperty("max_stock_level", out _));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).GetProperty("errors").TryGetProperty("stock_item_id", out _));
    }

    [Fact]
    public async Task List_ShowsTheRulesOldestFirst_AndFiltersByWarehouseAndItem()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var forA = await CreateAsync(owner, stock.Warehouse, stock.ItemA);
        var forB = await CreateAsync(owner, stock.Warehouse, stock.ItemB);
        var elsewhere = await CreateAsync(owner, otherWarehouse, stock.ItemA);

        using var all = await owner.GetAtAsync(Root);
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={otherWarehouse}");
        using var byItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemB}");
        using var both = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemA}&warehouse_id={stock.Warehouse}");
        using var none = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}?stock_item_id=nope");

        Assert.Equal(new[] { forA, forB, elsewhere }, Ids(await all.ReadJsonAsync()));
        Assert.Equal(new[] { elsewhere }, Ids(await byWarehouse.ReadJsonAsync()));
        Assert.Equal(new[] { forB }, Ids(await byItem.ReadJsonAsync()));
        Assert.Equal(new[] { forA }, Ids(await both.ReadJsonAsync()));
        Assert.Empty(Ids(await none.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheSentFields_AndKeepsTheOthers()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier AG");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, stock.Warehouse, stock.ItemA, supplier);

        using var changed = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = otherWarehouse, min_stock_level = 2, reorder_point = 8, max_stock_level = 80, economic_order_quantity = 40, lead_time_days = 3, preferred_supplier_id = (Guid?)null, auto_trigger_requisition = false });
        using var untouched = await owner.PutAsJsonAsync($"{Root}/{id}", new { });
        using var partial = await owner.PutAsJsonAsync($"{Root}/{id}", new { reorder_point = 20 });

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var data = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(otherWarehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal((2m, 8m, 80m, 40m), (data.GetProperty("min_stock_level").GetDecimal(), data.GetProperty("reorder_point").GetDecimal(), data.GetProperty("max_stock_level").GetDecimal(), data.GetProperty("economic_order_quantity").GetDecimal()));
        Assert.Equal(3, data.GetProperty("lead_time_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("preferred_supplier_id").ValueKind);
        Assert.False(data.GetProperty("auto_trigger_requisition").GetBoolean());
        var same = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(8m, same.GetProperty("reorder_point").GetDecimal());
        Assert.Equal(3, same.GetProperty("lead_time_days").GetInt32());
        var onlyPoint = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((2m, 20m, 80m), (onlyPoint.GetProperty("min_stock_level").GetDecimal(), onlyPoint.GetProperty("reorder_point").GetDecimal(), onlyPoint.GetProperty("max_stock_level").GetDecimal()));
    }

    [Fact]
    public async Task Update_RefusesTheItem_BadValues_InconsistentLevelsAndATakenPair()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, stock.Warehouse, stock.ItemA);
        _ = await CreateAsync(owner, otherWarehouse, stock.ItemA);

        using var item = await owner.PutAsJsonAsync($"{Root}/{id}", new { stock_item_id = stock.ItemB });
        using var invalid = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = Guid.NewGuid(), min_stock_level = -1, reorder_point = -1, max_stock_level = -1, economic_order_quantity = 0, lead_time_days = 4000, preferred_supplier_id = Guid.NewGuid() });
        using var nulls = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = (Guid?)null, min_stock_level = (int?)null, reorder_point = (int?)null, max_stock_level = (int?)null, economic_order_quantity = (int?)null, lead_time_days = (int?)null, auto_trigger_requisition = (bool?)null });
        using var pointBelow = await owner.PutAsJsonAsync($"{Root}/{id}", new { min_stock_level = 50 });
        using var maximumBelow = await owner.PutAsJsonAsync($"{Root}/{id}", new { max_stock_level = 1 });
        using var taken = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = otherWarehouse });
        using var missing = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { lead_time_days = 1 });

        foreach (var response in new[] { item, invalid, nulls, pointBelow, maximumBelow, taken })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await item.ReadJsonAsync()).GetProperty("errors").TryGetProperty("stock_item_id", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "min_stock_level", "reorder_point", "max_stock_level", "economic_order_quantity", "lead_time_days", "preferred_supplier_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "min_stock_level", "reorder_point", "max_stock_level", "economic_order_quantity", "lead_time_days", "auto_trigger_requisition" })
        {
            Assert.True(nullErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await pointBelow.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reorder_point", out _));
        Assert.True((await maximumBelow.ReadJsonAsync()).GetProperty("errors").TryGetProperty("max_stock_level", out _));
        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("stock_item_id", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheRule_SoTheItemCanGetANewOne()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, stock.Warehouse, stock.ItemA);

        using var deleted = await owner.DeleteAsync($"{Root}/{id}");
        using var again = await owner.DeleteAsync($"{Root}/{id}");
        using var list = await owner.GetAtAsync(Root);
        var recreated = await CreateAsync(owner, stock.Warehouse, stock.ItemA);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty(Ids(await list.ReadJsonAsync()));
        Assert.NotEqual(id, recreated);
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Reorder");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await CreateAsync(owner, stock.Warehouse, stock.ItemA);
        var body = new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemB, min_stock_level = 1, reorder_point = 2, max_stock_level = 3, economic_order_quantity = 1 };

        using var read = await reader.GetAtAsync(Root);
        using var write = await reader.PostAsJsonAsync(Root, body);
        using var update = await reader.PutAsJsonAsync($"{Root}/{id}", new { lead_time_days = 2 });
        using var remove = await reader.DeleteAsync($"{Root}/{id}");
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var updateByStranger = await stranger.PutAsJsonAsync($"{Root}/{id}", new { lead_time_days = 2 });
        using var removeByStranger = await stranger.DeleteAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, remove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Empty(Ids(await listByStranger.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, updateByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removeByStranger.StatusCode);
    }

    private static string[] Ids(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!)];

    private static async Task<string> CreateAsync(HttpClient client, Guid warehouse, Guid item, Guid? supplier = null)
    {
        using var response = await client.PostAsJsonAsync(Root, new { warehouse_id = warehouse, stock_item_id = item, min_stock_level = 1, reorder_point = 5, max_stock_level = 100, economic_order_quantity = 10, preferred_supplier_id = supplier });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }
}
