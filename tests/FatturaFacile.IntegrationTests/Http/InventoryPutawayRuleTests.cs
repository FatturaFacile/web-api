// <copyright file="InventoryPutawayRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPutawayRuleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/putaway-rules";

    [Fact]
    public async Task Create_StoresTheRule_WithTheDefaultPriorityAndActive()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.OtherBin, stock_item_id = stock.ItemA });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal(stock.OtherBin.ToString(), data.GetProperty("target_bin_id").GetString());
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("stock_item_id").GetString());
        Assert.Equal("fixed_location", data.GetProperty("strategy").GetString());
        Assert.Equal(100, data.GetProperty("priority").GetInt32());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("category_id").ValueKind);
    }

    [Fact]
    public async Task Create_AcceptsTheWholeScope_AndABinTypeAsTheOnlyTarget()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await factory.CategoryOfAsync(stock.ItemA);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "bulk", category_id = category, abc_class = "A", temperature_control = "chilled", packaging_unit = "pallet", priority = 5, is_active = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("bulk", data.GetProperty("bin_type").GetString());
        Assert.Equal(category.ToString(), data.GetProperty("category_id").GetString());
        Assert.Equal("A", data.GetProperty("abc_class").GetString());
        Assert.Equal("chilled", data.GetProperty("temperature_control").GetString());
        Assert.Equal("pallet", data.GetProperty("packaging_unit").GetString());
        Assert.Equal(5, data.GetProperty("priority").GetInt32());
        Assert.False(data.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Create_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), stock_item_id = Guid.NewGuid(), category_id = Guid.NewGuid(), target_zone_id = Guid.NewGuid(), target_bin_id = Guid.NewGuid(), bin_type = "quarantine", strategy = "random", abc_class = "D", temperature_control = "hot", packaging_unit = "crate", priority = 100001 });
        using var negative = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage", priority = -1 });
        using var typed = await owner.PostAsJsonAsync(Root, new { warehouse_id = "nope", strategy = 3, priority = "high", is_active = "maybe", target_bin_id = "x" });

        foreach (var response in new[] { empty, invalid, negative, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "strategy", "target_bin_id" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "category_id", "target_zone_id", "target_bin_id", "bin_type", "strategy", "abc_class", "temperature_control", "packaging_unit", "priority" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await negative.ReadJsonAsync()).GetProperty("errors").TryGetProperty("priority", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "strategy", "priority", "is_active", "target_bin_id" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task List_TriesItemRulesFirst_ThenCategoryRules_ThenGenericOnes_EachByPriority()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await factory.CategoryOfAsync(stock.ItemA);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var generic = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage", priority = 1 });
        var forCategory = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage", category_id = category, priority = 50 });
        var lateItem = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "empty_bin", bin_type = "storage", stock_item_id = stock.ItemA, priority = 20 });
        var earlyItem = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "empty_bin", bin_type = "storage", stock_item_id = stock.ItemB, priority = 10 });
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        var elsewhere = await CreateAsync(owner, new { warehouse_id = otherWarehouse, strategy = "empty_bin", bin_type = "picking" });

        using var all = await owner.GetAtAsync(Root);
        using var one = await owner.GetAtAsync($"{Root}?warehouse_id={otherWarehouse}");
        using var none = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        var ids = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!).ToArray();
        Assert.Equal(new[] { earlyItem, lateItem, forCategory, generic, elsewhere }, ids);
        Assert.Equal(new[] { elsewhere }, (await one.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!).ToArray());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheSentFields_AndKeepsTheOthers()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, abc_class = "B", priority = 7 });

        using var changed = await owner.PutAsJsonAsync($"{Root}/{id}", new { strategy = "empty_bin", priority = 3, is_active = false, stock_item_id = (Guid?)null, target_bin_id = stock.Bin, bin_type = "picking", temperature_control = "frozen", packaging_unit = "box", abc_class = "C", warehouse_id = stock.Warehouse });
        using var untouched = await owner.PutAsJsonAsync($"{Root}/{id}", new { });

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var data = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("empty_bin", data.GetProperty("strategy").GetString());
        Assert.Equal(3, data.GetProperty("priority").GetInt32());
        Assert.False(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("stock_item_id").ValueKind);
        Assert.Equal(stock.Bin.ToString(), data.GetProperty("target_bin_id").GetString());
        Assert.Equal("picking", data.GetProperty("bin_type").GetString());
        Assert.Equal("frozen", data.GetProperty("temperature_control").GetString());
        Assert.Equal("box", data.GetProperty("packaging_unit").GetString());
        Assert.Equal("C", data.GetProperty("abc_class").GetString());
        var same = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("empty_bin", same.GetProperty("strategy").GetString());
        Assert.Equal(3, same.GetProperty("priority").GetInt32());
        Assert.Equal(stock.Bin.ToString(), same.GetProperty("target_bin_id").GetString());
    }

    [Fact]
    public async Task Update_ValidatesTheBody_AndFindsTheRule()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage" });

        using var invalid = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = Guid.NewGuid(), strategy = "random", bin_type = "transit", priority = 100001, abc_class = "Z", temperature_control = "hot", packaging_unit = "crate", stock_item_id = Guid.NewGuid(), category_id = Guid.NewGuid(), target_zone_id = Guid.NewGuid(), target_bin_id = Guid.NewGuid() });
        using var nulls = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = (Guid?)null, strategy = (string?)null, priority = (int?)null, is_active = (bool?)null });
        using var typed = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = 5, priority = "high" });
        using var missing = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { priority = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "strategy", "bin_type", "priority", "abc_class", "temperature_control", "packaging_unit", "stock_item_id", "category_id", "target_zone_id", "target_bin_id" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "strategy", "priority", "is_active" })
        {
            Assert.True(nullErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheRule_AndAnUnknownOneIsNotFound()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage" });

        using var deleted = await owner.DeleteAsync($"{Root}/{id}");
        using var list = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var again = await owner.DeleteAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Access_ManagersDecide_ReadersListAndTenantsAreIsolated()
    {
        var world = await factory.SeedInventoryWorldAsync("Rule");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await CreateAsync(owner, new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage" });
        var body = new { warehouse_id = stock.Warehouse, strategy = "consolidate", bin_type = "storage" };

        using var createByMember = await member.PostAsJsonAsync(Root, body);
        using var updateByMember = await member.PutAsJsonAsync($"{Root}/{id}", new { priority = 2 });
        using var deleteByMember = await member.DeleteAsync($"{Root}/{id}");
        using var createByReader = await reader.PostAsJsonAsync(Root, body);
        using var listByReader = await reader.GetAtAsync(Root);
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var updateByStranger = await stranger.PutAsJsonAsync($"{Root}/{id}", new { priority = 2 });
        using var foreignWarehouse = await stranger.PostAsJsonAsync(Root, body);

        Assert.Equal(HttpStatusCode.Forbidden, createByMember.StatusCode);
        Assert.Equal("inventory_manager_required", (await createByMember.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, updateByMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleteByMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, createByReader.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listByReader.StatusCode);
        Assert.Equal(1, (await listByReader.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Equal(0, (await listByStranger.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, updateByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignWarehouse.StatusCode);
    }

    private static async Task<string> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }
}
