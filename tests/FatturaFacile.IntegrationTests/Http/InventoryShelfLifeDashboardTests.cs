// <copyright file="InventoryShelfLifeDashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryShelfLifeDashboardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/shelf-life";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Dashboard_ClassesTheLotsByTrafficLight_WithTheIndicators()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfDash");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.SetItemShelfLifeAsync(stock.ItemA, expiryBasis: null, shelfLifeDays: null, standardCost: 2m, averageCost: 0m);
        var black = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-BLACK", 10m, Today.AddDays(-5));
        var red = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-RED", 20m, Today.AddDays(10), production: Today.AddDays(-50));
        var yellow = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.OtherBin, "L-YELLOW", 30m, Today.AddDays(60));
        var green = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-GREEN", 40m, Today.AddDays(200));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/dashboard");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        var rows = json.GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["L-BLACK", "L-RED", "L-YELLOW", "L-GREEN"], rows.Select(r => r.GetProperty("lot_number").GetString()));
        Assert.Equal(["black", "red", "yellow", "green"], rows.Select(r => r.GetProperty("traffic_light").GetString()));
        var redRow = rows[1];
        Assert.Equal(red.Lot.ToString(), redRow.GetProperty("lot_id").GetString());
        Assert.Equal((10, 60, 16.67m, 40m, false), (redRow.GetProperty("remaining_days").GetInt32(), redRow.GetProperty("total_days").GetInt32(), redRow.GetProperty("residual_percent").GetDecimal(), Number(redRow.GetProperty("stock_value")), redRow.GetProperty("is_quarantined_location").GetBoolean()));
        Assert.Equal((stock.Bin.ToString(), "B1", "storage", 20m), (redRow.GetProperty("bin_id").GetString(), redRow.GetProperty("bin_code").GetString(), redRow.GetProperty("zone_type").GetString(), Number(redRow.GetProperty("quantity_on_hand"))));
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("residual_percent").ValueKind);
        Assert.Equal(-5, rows[0].GetProperty("remaining_days").GetInt32());
        Assert.Equal(yellow.Quant.ToString(), rows[2].GetProperty("quant_id").GetString());
        Assert.NotEqual(black.Lot, green.Lot);

        var kpis = json.GetProperty("meta").GetProperty("kpis");
        var buckets = kpis.GetProperty("buckets");
        Assert.Equal((1, 1, 1, 1), (buckets.GetProperty("black").GetProperty("lots").GetInt32(), buckets.GetProperty("red").GetProperty("lots").GetInt32(), buckets.GetProperty("yellow").GetProperty("lots").GetInt32(), buckets.GetProperty("green").GetProperty("lots").GetInt32()));
        Assert.Equal((10m, 40m, 60m, 80m), (Number(buckets.GetProperty("black").GetProperty("quantity")), Number(buckets.GetProperty("red").GetProperty("value")), Number(buckets.GetProperty("yellow").GetProperty("value")), Number(buckets.GetProperty("green").GetProperty("value"))));
        Assert.Equal((40m, 0m, 200m, Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), (Number(kpis.GetProperty("expiring_soon_value")), Number(kpis.GetProperty("quarantine_value")), Number(kpis.GetProperty("total_value")), kpis.GetProperty("as_of").GetString()));
        Assert.Equal(4, json.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Dashboard_UsesTheBestBeforeDate_ForItemsKeptByIt_AndTheStandardCostWithoutAverage()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfDash");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.SetItemShelfLifeAsync(stock.ItemA, "best_before_date", 100, standardCost: 3m, averageCost: 0m);
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-BB", 10m, Today.AddDays(200), bestBefore: Today.AddDays(5), production: Today.AddDays(-5));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/dashboard");

        var json = await response.ReadJsonAsync();
        var row = Assert.Single(json.GetProperty("data").EnumerateArray());
        Assert.Equal(("red", 5, 10, 30m), (row.GetProperty("traffic_light").GetString(), row.GetProperty("remaining_days").GetInt32(), row.GetProperty("total_days").GetInt32(), Number(row.GetProperty("stock_value"))));
        Assert.Equal(Today.AddDays(5).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), row.GetProperty("best_before_date").GetString());
        Assert.Equal(50m, row.GetProperty("residual_percent").GetDecimal());
    }

    [Fact]
    public async Task Dashboard_FiltersTheMatrix_ButNotTheIndicatorsByTrafficLight()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfDash");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var quarantineBin = await factory.AddZoneBinAsync(world.Tenant, stock.Warehouse, "quarantine");
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-ONE", 10m, Today.AddDays(10));
        _ = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.OtherBin, "L-TWO", 20m, Today.AddDays(300), status: "released");
        var held = await factory.AddDatedLotAsync(world.Tenant, stock.ItemB, quarantineBin, "L-HELD", 5m, Today.AddDays(40), status: "quarantine");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var red = await owner.GetAtAsync(Root + "/dashboard?traffic_light=red");
        using var green = await owner.GetAtAsync(Root + "/dashboard?traffic_light=green&per_page=1");
        using var byWarehouse = await owner.GetAtAsync($"{Root}/dashboard?warehouse_id={stock.Warehouse}");
        using var byItem = await owner.GetAtAsync($"{Root}/dashboard?stock_item_id={stock.ItemB}");
        using var byStatus = await owner.GetAtAsync(Root + "/dashboard?status=quarantine");
        using var bySearch = await owner.GetAtAsync(Root + "/dashboard?search=l-tw");
        using var bySku = await owner.GetAtAsync(Root + "/dashboard?search=ITEM%20B");
        using var values = await owner.GetAtAsync(Root + "/dashboard?grid_values=zone_type");

        static string[] Lots(JsonElement json) => [.. json.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("lot_number").GetString()!)];
        var redJson = await red.ReadJsonAsync();
        Assert.Equal(["L-ONE"], Lots(redJson));
        Assert.Equal(3, redJson.GetProperty("meta").GetProperty("kpis").GetProperty("buckets").EnumerateObject().Sum(b => b.Value.GetProperty("lots").GetInt32()));
        Assert.Equal(["L-TWO"], Lots(await green.ReadJsonAsync()));
        Assert.Equal(["L-ONE", "L-HELD", "L-TWO"], Lots(await byWarehouse.ReadJsonAsync()));
        var heldJson = await byItem.ReadJsonAsync();
        var heldRow = Assert.Single(heldJson.GetProperty("data").EnumerateArray());
        Assert.Equal(("L-HELD", "quarantine", true, held.Lot.ToString()), (heldRow.GetProperty("lot_number").GetString(), heldRow.GetProperty("zone_type").GetString(), heldRow.GetProperty("is_quarantined_location").GetBoolean(), heldRow.GetProperty("lot_id").GetString()));
        Assert.Equal(("quarantine", 0m), (heldRow.GetProperty("compliance_status").GetString(), Number(heldRow.GetProperty("stock_value"))));
        Assert.Equal(["L-HELD"], Lots(await byStatus.ReadJsonAsync()));
        Assert.Equal(["L-TWO"], Lots(await bySearch.ReadJsonAsync()));
        Assert.Equal(["L-HELD"], Lots(await bySku.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        var zoneValues = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(v => v.GetProperty("value").GetString()).Order(StringComparer.Ordinal);
        Assert.Equal(["quarantine", "storage"], zoneValues);
    }

    [Fact]
    public async Task Dashboard_RefusesUnknownFilters_AndIsLimitedToTheTenantAndTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfDash");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("ShelfDashForeign");
        var foreignStock = await factory.SeedStockAsync(foreign.Tenant);
        _ = await factory.AddDatedLotAsync(foreign.Tenant, foreignStock.ItemA, foreignStock.Bin, "L-FOREIGN", 10m, Today.AddDays(10));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var tenantOnly = await owner.GetAtAsync(Root + "/dashboard");
        using var badLight = await owner.GetAtAsync(Root + "/dashboard?traffic_light=blue");
        using var badStatus = await owner.GetAtAsync(Root + "/dashboard?status=lost");
        using var badWarehouse = await owner.GetAtAsync($"{Root}/dashboard?warehouse_id={foreignStock.Warehouse}");
        using var badItem = await owner.GetAtAsync($"{Root}/dashboard?stock_item_id={Guid.NewGuid()}");
        using var notUuid = await owner.GetAtAsync(Root + "/dashboard?warehouse_id=nope");
        using var longSearch = await owner.GetAtAsync($"{Root}/dashboard?search={new string('x', 101)}");
        using var noModule = await denied.GetAtAsync(Root + "/dashboard");

        Assert.Empty((await tenantOnly.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        foreach (var refused in new[] { badLight, badStatus, badWarehouse, badItem, notUuid, longSearch })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        foreach (var (response, field) in new[] { (badLight, "traffic_light"), (badStatus, "status"), (badWarehouse, "warehouse_id"), (badItem, "stock_item_id"), (notUuid, "warehouse_id"), (longSearch, "search") })
        {
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.NotNull(stock);
    }

    [Fact]
    public async Task OverrideLogs_ListTheLatestFirst_WithTheNamesAndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLog");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var pick = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, stock.Lot, 5m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (userId, _) = await factory.AddMemberAsync(world.Tenant, "Authorizer", TenantRoles.Admin);
        var older = await factory.AddOverrideLogAsync(world.Tenant, stock.ItemA, userId, "fefo_sequence", "damaged_packaging", new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc), pick.List, stock.Lot);
        var newer = await factory.AddOverrideLogAsync(world.Tenant, stock.ItemB, userId, "shelf_life", "customer_agreement", new DateTime(2026, 4, 20, 8, 0, 0, DateTimeKind.Utc));
        const string root = Root + "/override-logs";

        using var all = await owner.GetAtAsync(root);
        using var byPeriod = await owner.GetAtAsync($"{root}?from=2026-04-20&to=2026-04-20");
        using var byItem = await owner.GetAtAsync($"{root}?stock_item_id={stock.ItemA}");
        using var byReason = await owner.GetAtAsync($"{root}?override_reason_code=customer_agreement");
        using var byViolation = await owner.GetAtAsync($"{root}?violation_type=fefo_sequence");
        using var byUser = await owner.GetAtAsync($"{root}?authorized_by_user_id={userId}");
        using var byPick = await owner.GetAtAsync($"{root}?pick_list_id={pick.List}");
        using var byOrder = await owner.GetAtAsync($"{root}?sales_order_id={Guid.NewGuid()}");

        static string[] Ids(JsonElement json) => [.. json.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!)];
        var allJson = await all.ReadJsonAsync();
        Assert.Equal([newer.ToString(), older.ToString()], Ids(allJson));
        var row = allJson.GetProperty("data").EnumerateArray().Last();
        Assert.Equal((stock.ItemA.ToString(), "Item A", stock.Lot.ToString(), stock.Lot.ToString(), "fefo_sequence", "damaged_packaging"), (row.GetProperty("stock_item_id").GetString(), row.GetProperty("item_name").GetString(), row.GetProperty("selected_lot_id").GetString(), row.GetProperty("recommended_fefo_lot_id").GetString(), row.GetProperty("violation_type").GetString(), row.GetProperty("override_reason_code").GetString()));
        Assert.StartsWith("LOT-", row.GetProperty("selected_lot_number").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("PL-", row.GetProperty("pick_list_number").GetString(), StringComparison.Ordinal);
        Assert.Equal((5, 12.5m, 30, 50m, -37.5m, "10.0.0.9", "warn_with_override"), (row.GetProperty("calculated_residual_days").GetInt32(), row.GetProperty("calculated_residual_percent").GetDecimal(), row.GetProperty("required_residual_days").GetInt32(), row.GetProperty("required_residual_percent").GetDecimal(), row.GetProperty("residual_percent_delta").GetDecimal(), row.GetProperty("ip_address").GetString(), row.GetProperty("enforcement_mode").GetString()));
        Assert.Equal(userId.ToString(), row.GetProperty("authorized_by_user_id").GetString());
        Assert.False(string.IsNullOrEmpty(row.GetProperty("authorized_by_name").GetString()));
        Assert.Equal("Because damaged_packaging", row.GetProperty("justification_notes").GetString());
        Assert.Equal([newer.ToString()], Ids(await byPeriod.ReadJsonAsync()));
        Assert.Equal([older.ToString()], Ids(await byItem.ReadJsonAsync()));
        Assert.Equal([newer.ToString()], Ids(await byReason.ReadJsonAsync()));
        Assert.Equal([older.ToString()], Ids(await byViolation.ReadJsonAsync()));
        Assert.Equal(2, Ids(await byUser.ReadJsonAsync()).Length);
        Assert.Equal([older.ToString()], Ids(await byPick.ReadJsonAsync()));
        Assert.Empty(Ids(await byOrder.ReadJsonAsync()));
    }

    [Fact]
    public async Task OverrideLogs_RefuseBadFilters_AndStayInTheTenantAndTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLog");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("ShelfLogForeign");
        var foreignStock = await factory.SeedStockAsync(foreign.Tenant);
        _ = await factory.AddOverrideLogAsync(foreign.Tenant, foreignStock.ItemA, Guid.NewGuid(), "shelf_life", "sample_request", DateTime.UtcNow);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        const string root = Root + "/override-logs";

        using var mine = await owner.GetAtAsync(root);
        using var reversed = await owner.GetAtAsync($"{root}?from=2026-05-02&to=2026-05-01");
        using var badDate = await owner.GetAtAsync($"{root}?from=soon");
        using var badReason = await owner.GetAtAsync($"{root}?override_reason_code=because");
        using var badViolation = await owner.GetAtAsync($"{root}?violation_type=other");
        using var foreignItem = await owner.GetAtAsync($"{root}?stock_item_id={foreignStock.ItemA}");
        using var badUser = await owner.GetAtAsync($"{root}?authorized_by_user_id=nope");
        using var noModule = await denied.GetAtAsync(root);
        using var values = await owner.GetAtAsync($"{root}?grid_values=violation_type");

        Assert.Empty((await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        foreach (var (response, field) in new[] { (reversed, "to"), (badDate, "from"), (badReason, "override_reason_code"), (badViolation, "violation_type"), (foreignItem, "stock_item_id"), (badUser, "authorized_by_user_id") })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.NotNull(stock);
    }

    private static decimal Number(JsonElement value) => value.ValueKind == JsonValueKind.String ? decimal.Parse(value.GetString()!, System.Globalization.CultureInfo.InvariantCulture) : value.GetDecimal();
}
