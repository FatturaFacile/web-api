// <copyright file="InventoryPutawaySuggestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPutawaySuggestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Suggest = InventoryTestSupport.Root + "/putaway/suggest";
    private const string Rules = InventoryTestSupport.Root + "/putaway-rules";

    [Fact]
    public async Task Suggest_WithoutRules_OffersTheBinsThatHoldTheItemFirst_ThenTheEmptyOnes()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 10 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, data.GetArrayLength());
        Assert.Equal(stock.Bin.ToString(), data[0].GetProperty("bin_id").GetString());
        Assert.Equal(stock.OtherBin.ToString(), data[1].GetProperty("bin_id").GetString());
        var first = data[0];
        Assert.Equal("fallback", first.GetProperty("source").GetString());
        Assert.Equal("consolidate", first.GetProperty("strategy").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("rule_id").ValueKind);
        Assert.Equal("Z1-A1-R1-B1", first.GetProperty("full_path_code").GetString());
        Assert.Equal("Z1", first.GetProperty("zone_code").GetString());
        Assert.Equal("storage", first.GetProperty("bin_type").GetString());
        Assert.Equal("500.0000", first.GetProperty("occupancy").GetProperty("quantity").GetString());
        Assert.Equal(1, first.GetProperty("occupancy").GetProperty("items").GetInt32());
        Assert.Equal("Fallback: no putaway rule matched", first.GetProperty("reasons")[0].GetString());
        Assert.Equal("Consolidates with the same item", first.GetProperty("reasons")[1].GetString());
        Assert.Equal(1, data[1].GetProperty("reasons").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("distance_to_dock").ValueKind);
    }

    [Fact]
    public async Task Suggest_FollowsTheRulesAndTheirStrategy()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "empty_bin", bin_type = "storage" });
        var ruleId = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var inactive = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.Bin, is_active = false });
        using var elsewhere = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.Bin, abc_class = "C" });

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 10 });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, data.GetArrayLength());
        Assert.Equal(stock.OtherBin.ToString(), data[0].GetProperty("bin_id").GetString());
        Assert.Equal("rule", data[0].GetProperty("source").GetString());
        Assert.Equal(ruleId, data[0].GetProperty("rule_id").GetString());
        Assert.Equal("empty_bin", data[0].GetProperty("strategy").GetString());
        Assert.Equal("Matches putaway rule (empty_bin)", data[0].GetProperty("reasons")[0].GetString());
        Assert.Equal(stock.Bin.ToString(), data[1].GetProperty("bin_id").GetString());
    }

    [Fact]
    public async Task Suggest_ARuleOfTheItemBeatsTheOneOfTheCategory_AndAFixedBinNamesTheOnlyCandidate()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await factory.CategoryOfAsync(stock.ItemA);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var byCategory = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.Bin, category_id = category, priority = 1 });
        using var byItem = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, priority = 99 });
        using var forOtherItem = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, strategy = "fixed_location", target_bin_id = stock.Bin, stock_item_id = stock.ItemB });

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1 });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, data.GetArrayLength());
        Assert.Equal(stock.OtherBin.ToString(), data[0].GetProperty("bin_id").GetString());
        Assert.Equal(stock.Bin.ToString(), data[1].GetProperty("bin_id").GetString());
    }

    [Fact]
    public async Task Suggest_KeepsOnlyTheBinsThatTakePutawayAndHaveTheCapacity()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var small = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "SMALL", b => b.SetCapacity(5m, null, null, null));
        var locked = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "LOCKED", b => b.SetLock(true, "Damaged"));
        var receiving = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "DOCK", b => b.SetTypes("receiving", WarehouseBin.DefaultStorageType));
        var quarantine = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "quarantine", "storage");
        var picking = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "PICK", b => b.SetTypes("picking", WarehouseBin.DefaultStorageType));

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 10, limit = 50 });

        var ids = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("bin_id").GetString()!).ToHashSet();
        HashSet<string> expected = [stock.Bin.ToString(), stock.OtherBin.ToString(), picking.ToString()];
        Assert.Equal(expected, ids);
        Assert.DoesNotContain(small.ToString(), ids);
        Assert.DoesNotContain(locked.ToString(), ids);
        Assert.DoesNotContain(receiving.ToString(), ids);
        Assert.DoesNotContain(quarantine.Bin.ToString(), ids);
    }

    [Fact]
    public async Task Suggest_HonoursTheLimit_AndAtLeastOneBin()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 10, limit = 1 });

        Assert.Equal(1, (await response.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Suggest_RefusesBinsThatMixWhatTheyDoNotAllow()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var noMixedSkus = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "ONLYB", b => b.SetRules(allowMixedSkus: false, allowMixedLots: true, isHazmatAllowed: false, null, null, null));
        _ = await factory.AddQuantAsync(world.Tenant, noMixedSkus, stock.ItemB, 3m);
        var noMixedLots = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "ONELOT", b => b.SetRules(allowMixedSkus: true, allowMixedLots: false, isHazmatAllowed: false, null, null, null));
        _ = await factory.AddQuantAsync(world.Tenant, noMixedLots, stock.ItemA, 3m, stock.Lot);

        using var withoutLot = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, limit = 50 });
        using var withLot = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, limit = 50, lot_id = stock.Lot });

        var plain = (await withoutLot.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("bin_id").GetString()!).ToList();
        Assert.DoesNotContain(noMixedSkus.ToString(), plain);
        Assert.DoesNotContain(noMixedLots.ToString(), plain);
        var lotted = (await withLot.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var single = lotted.Single(r => string.Equals(r.GetProperty("bin_id").GetString(), noMixedLots.ToString(), StringComparison.Ordinal));
        Assert.Contains("Consolidates with the same item and lot", single.GetProperty("reasons").EnumerateArray().Select(r => r.GetString()));
        Assert.DoesNotContain(noMixedSkus.ToString(), lotted.Select(r => r.GetProperty("bin_id").GetString()));
    }

    [Fact]
    public async Task Suggest_ZonesAreAmbient_SoOtherTemperaturesFindNothing()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var ambient = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, temperature_control = "ambient", packaging_unit = "box" });
        using var frozen = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, temperature_control = "frozen" });

        Assert.Equal(2, (await ambient.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await frozen.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Suggest_RanksByTheDistanceToTheDock_AndReportsTheUtilization()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.ConfigureItemAsync(stock.ItemB, weightKg: 2m, abcClass: "A");
        _ = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "SHIP", b =>
        {
            b.SetTypes("shipping", WarehouseBin.DefaultStorageType);
            b.SetGeometry(null, 0m, 0m, 0m, null, null, null);
        });
        var near = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "NEAR", b =>
        {
            b.SetGeometry(null, 3m, 4m, 0m, null, null, null);
            b.SetCapacity(null, 100m, null, null);
        });
        var far = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "FAR", b => b.SetGeometry(null, 6m, 8m, 0m, null, null, null));
        var flat = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "FLAT", b => b.SetGeometry(null, 6m, 8m, 3m, null, null, null));

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemB, quantity = 10, limit = 50 });

        var data = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var ids = data.Select(r => r.GetProperty("bin_id").GetString()).ToArray();
        Assert.Equal(near.ToString(), ids[0]);
        Assert.True(Array.IndexOf(ids, far.ToString()) < Array.IndexOf(ids, stock.Bin.ToString()));
        Assert.True(Array.IndexOf(ids, flat.ToString()) > Array.IndexOf(ids, far.ToString()));
        Assert.Equal(5.0, data[0].GetProperty("distance_to_dock").GetDouble());
        Assert.Equal(20.0, data[0].GetProperty("weight_utilization_pct").GetDouble());
        Assert.Equal(JsonValueKind.Null, data[0].GetProperty("volume_utilization_pct").ValueKind);
        Assert.Contains("5.0 m from the shipping dock", data[0].GetProperty("reasons").EnumerateArray().Select(r => r.GetString()));
        var farRow = data.Single(r => string.Equals(r.GetProperty("bin_id").GetString(), far.ToString(), StringComparison.Ordinal));
        Assert.Equal(10.0, farRow.GetProperty("distance_to_dock").GetDouble());
    }

    [Fact]
    public async Task Suggest_SlowMoversGoNearTheReceivingDock()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "RECV", b =>
        {
            b.SetTypes("receiving", WarehouseBin.DefaultStorageType);
            b.SetGeometry(null, 1m, 1m, null, null, null, null);
        });
        var near = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "NEAR", b => b.SetGeometry(null, 1m, 3m, null, null, null, null));

        using var response = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemB, quantity = 1, abc_class = "C" });

        var first = (await response.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(near.ToString(), first.GetProperty("bin_id").GetString());
        Assert.Contains("2.0 m from the receiving dock", first.GetProperty("reasons").EnumerateArray().Select(r => r.GetString()));
    }

    [Fact]
    public async Task Suggest_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Suggest, new { });
        using var invalid = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = Guid.NewGuid(), stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = 0, limit = 51, temperature_control = "hot", packaging_unit = "crate", abc_class = "Z", source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin });
        using var tooSmall = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, limit = 0 });
        using var typed = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = "nope", quantity = "many", limit = "all" });
        using var nullLimit = await owner.PostAsJsonAsync(Suggest, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1, limit = (int?)null });

        foreach (var response in new[] { empty, invalid, tooSmall, typed, nullLimit })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "stock_item_id", "lot_id", "quantity", "limit", "temperature_control", "packaging_unit", "abc_class", "source_bin_id", "destination_bin_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await tooSmall.ReadJsonAsync()).GetProperty("errors").TryGetProperty("limit", out _));
        Assert.True((await nullLimit.ReadJsonAsync()).GetProperty("errors").TryGetProperty("limit", out _));
    }

    [Fact]
    public async Task Suggest_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Suggest");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, quantity = 1 };

        using var read = await reader.PostAsJsonAsync(Suggest, body);
        using var forbidden = await denied.PostAsJsonAsync(Suggest, body);
        using var foreign = await stranger.PostAsJsonAsync(Suggest, body);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
    }
}
