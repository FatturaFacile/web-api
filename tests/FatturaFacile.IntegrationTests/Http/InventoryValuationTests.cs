// <copyright file="InventoryValuationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryValuationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/valuation";

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task AtDate_ForcedMovingAverage_ValuesTheLedger_AndUndoesLaterMovements()
    {
        var world = await factory.SeedInventoryWorldAsync("ValAvg");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddMovementAsync(world.Tenant, stock.ItemA, (null, stock.Bin), 500m, DateTime.UtcNow.AddDays(-2));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var today = await owner.GetAtAsync($"{Root}/at-date?date={Today}&valuation_method=moving_average");
        using var yesterday = await owner.GetAtAsync($"{Root}/at-date?date={Day(-1)}&valuation_method=moving_average");
        using var before = await owner.GetAtAsync($"{Root}/at-date?date={Day(-3)}&valuation_method=moving_average");

        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        var report = await today.DataAsync();
        Assert.Equal(500m, report.GetProperty("total_value").GetDecimal());
        var row = Assert.Single(report.GetProperty("items").EnumerateArray());
        Assert.Equal((stock.ItemA.ToString(), stock.Warehouse.ToString(), 500m, 1m, 500m, "weighted_average", "movements"), (row.GetProperty("stock_item_id").GetString(), row.GetProperty("warehouse_id").GetString(), row.GetProperty("quantity").GetDecimal(), row.GetProperty("unit_cost").GetDecimal(), row.GetProperty("value").GetDecimal(), row.GetProperty("valuation_method").GetString(), row.GetProperty("cost_source").GetString()));
        var warehouse = Assert.Single(report.GetProperty("warehouses").EnumerateArray());
        Assert.Equal((stock.Warehouse.ToString(), 500m), (warehouse.GetProperty("warehouse_id").GetString(), warehouse.GetProperty("total_value").GetDecimal()));
        Assert.Equal(500m, (await (await owner.GetAtAsync($"{Root}/at-date?date={Day(-1)}&valuation_method=moving_average")).DataAsync()).GetProperty("total_value").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, yesterday.StatusCode);
        var past = await before.DataAsync();
        Assert.Equal(0m, past.GetProperty("total_value").GetDecimal());
        Assert.Empty(past.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task AtDate_UsesTheMethodOfTheCategory_AndTheStandardCostWhenForced()
    {
        var world = await factory.SeedInventoryWorldAsync("ValCat");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var byCategory = await owner.GetAtAsync($"{Root}/at-date?date={Today}");
        using var standard = await owner.GetAtAsync($"{Root}/at-date?date={Today}&valuation_method=standard_cost");

        var fifo = Assert.Single((await byCategory.DataAsync()).GetProperty("items").EnumerateArray());
        Assert.Equal(("fifo", "fifo_layers_and_moving_average", 2m, 1000m), (fifo.GetProperty("valuation_method").GetString(), fifo.GetProperty("cost_source").GetString(), fifo.GetProperty("unit_cost").GetDecimal(), fifo.GetProperty("value").GetDecimal()));
        var fixedCost = Assert.Single((await standard.DataAsync()).GetProperty("items").EnumerateArray());
        Assert.Equal(("standard_cost", "standard_cost", 2m, 1000m), (fixedCost.GetProperty("valuation_method").GetString(), fixedCost.GetProperty("cost_source").GetString(), fixedCost.GetProperty("unit_cost").GetDecimal(), fixedCost.GetProperty("value").GetDecimal()));
        Assert.Equal(stock.Warehouse.ToString(), Assert.Single((await standard.DataAsync()).GetProperty("warehouses").EnumerateArray()).GetProperty("warehouse_id").GetString());
    }

    [Fact]
    public async Task AtDate_FifoUsesTheLatestReceiptCosts()
    {
        var world = await factory.SeedInventoryWorldAsync("ValFifo");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Root}/at-date?date={Today}&valuation_method=fifo&warehouse_id={stock.Warehouse}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var report = await response.DataAsync();
        Assert.Equal(stock.Warehouse.ToString(), report.GetProperty("warehouse_id").GetString());
        Assert.Equal(1000m, report.GetProperty("total_value").GetDecimal());
    }

    [Fact]
    public async Task AtDate_FiltersByWarehouse_AndRefusesAnUnknownOne()
    {
        var world = await factory.SeedInventoryWorldAsync("ValWh");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var other = await factory.AddPlainWarehouseAsync(world.Tenant, "EMPTY");
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.GetAtAsync($"{Root}/at-date?date={Today}&warehouse_id={other}");
        using var unknown = await owner.GetAtAsync($"{Root}/at-date?date={Today}&warehouse_id={Guid.NewGuid()}");
        using var foreignWarehouse = await owner.GetAtAsync($"{Root}/at-date?date={Today}&warehouse_id={foreign.Warehouse}");

        var report = await empty.DataAsync();
        Assert.Empty(report.GetProperty("items").EnumerateArray());
        Assert.Equal(0m, Assert.Single(report.GetProperty("warehouses").EnumerateArray()).GetProperty("total_value").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignWarehouse.StatusCode);
        Assert.NotEqual(stock.Warehouse, other);
    }

    [Fact]
    public async Task AtDate_ValidatesTheQuery_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("ValQuery");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var missing = await owner.GetAtAsync($"{Root}/at-date");
        using var future = await owner.GetAtAsync($"{Root}/at-date?date={Day(2)}");
        using var method = await owner.GetAtAsync($"{Root}/at-date?date={Today}&valuation_method=lifo");
        using var typed = await owner.GetAtAsync($"{Root}/at-date?date=soon&warehouse_id=x");
        using var allowed = await reader.GetAtAsync($"{Root}/at-date?date={Today}");
        using var forbidden = await denied.GetAtAsync($"{Root}/at-date?date={Today}");

        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("date", out _));
        Assert.True((await future.ReadJsonAsync()).GetProperty("errors").TryGetProperty("date", out _));
        Assert.True((await method.ReadJsonAsync()).GetProperty("errors").TryGetProperty("valuation_method", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typedErrors.TryGetProperty("date", out _));
        Assert.True(typedErrors.TryGetProperty("warehouse_id", out _));
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Config_ListsTheEffectiveMethod_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("ValCfg");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var all = await reader.GetAtAsync($"{Root}/config");
        var rows = (await all.DataAsync()).EnumerateArray().ToList();
        var categoryId = rows[0].GetProperty("category_id").GetString();
        using var byItem = await owner.GetAtAsync($"{Root}/config?item_id={stock.ItemB}");
        using var byCategory = await owner.GetAtAsync($"{Root}/config?category_id={categoryId}");
        using var unknown = await owner.GetAtAsync($"{Root}/config?item_id={Guid.NewGuid()}");
        using var malformed = await owner.GetAtAsync($"{Root}/config?item_id=x&category_id=y");

        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Equal(("fifo", "fifo", "category"), (row.GetProperty("category_method").GetString(), row.GetProperty("effective_method").GetString(), row.GetProperty("source").GetString())));
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("item_method").ValueKind);
        Assert.Equal(rows.Select(r => r.GetProperty("sku").GetString()).Order(StringComparer.Ordinal), rows.Select(r => r.GetProperty("sku").GetString()));
        Assert.Equal(stock.ItemB.ToString(), Assert.Single((await byItem.DataAsync()).EnumerateArray()).GetProperty("item_id").GetString());
        Assert.Equal(2, (await byCategory.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await unknown.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task UpdateItem_SetsTheOverride_TheCostAndTheSize_AndClearsTheOverride()
    {
        var world = await factory.SeedInventoryWorldAsync("ValItem");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year, DateTime.UtcNow.Year);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var updated = await admin.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { valuation_method = "STANDARD", standard_cost = 3.5, weight_kg = 0.5, volume_m3 = (double?)null, revalue_on_change = true });

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var data = await updated.DataAsync();
        Assert.Equal(("standard_cost", "fifo", "standard_cost", "item", 3.5m, 2m, 0.5m), (data.GetProperty("valuation_method").GetString(), data.GetProperty("category_method").GetString(), data.GetProperty("effective_method").GetString(), data.GetProperty("source").GetString(), data.GetProperty("standard_cost").GetDecimal(), data.GetProperty("moving_average_cost").GetDecimal(), data.GetProperty("weight_kg").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("volume_m3").ValueKind);
        var revaluation = data.GetProperty("revaluation");
        Assert.Equal(("method_change", 750m, -750m), (revaluation.GetProperty("source_type").GetString(), revaluation.GetProperty("total_inventory_delta").GetDecimal(), revaluation.GetProperty("total_cogs_delta").GetDecimal()));
        Assert.Equal(JsonValueKind.String, revaluation.GetProperty("journal_entry_id").ValueKind);
        var report = await (await owner.GetAtAsync($"{Root}/at-date?date={Today}")).DataAsync();
        Assert.Equal(1750m, report.GetProperty("total_value").GetDecimal());

        using var cleared = await owner.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { valuation_method = (string?)null });
        var after = await cleared.DataAsync();
        Assert.Equal(("category", "fifo", 3.5m), (after.GetProperty("source").GetString(), after.GetProperty("effective_method").GetString(), after.GetProperty("standard_cost").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, after.GetProperty("valuation_method").ValueKind);
    }

    [Fact]
    public async Task UpdateItem_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("ValItemRules");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedStockAsync(world.Foreign);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var invalid = await owner.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { valuation_method = "lifo", standard_cost = -1, weight_kg = -1, volume_m3 = -1 });
        using var nulls = await owner.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { standard_cost = (double?)null, revalue_on_change = (bool?)null });
        using var typed = await owner.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { valuation_method = 4, standard_cost = "cheap", weight_kg = "heavy", volume_m3 = "big", revalue_on_change = "yes" });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/items/{Guid.NewGuid()}", new { standard_cost = 1 });
        using var foreignItem = await owner.PutAsJsonAsync($"{Root}/items/{foreign.ItemA}", new { standard_cost = 1 });
        using var memberUpdate = await member.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { standard_cost = 1 });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Root}/items/{stock.ItemA}", new { standard_cost = 1 });

        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "valuation_method", "standard_cost", "weight_kg", "volume_m3" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        Assert.True(nullErrors.TryGetProperty("standard_cost", out _));
        Assert.True(nullErrors.TryGetProperty("revalue_on_change", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "valuation_method", "standard_cost", "weight_kg", "volume_m3", "revalue_on_change" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignItem.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
    }

    [Fact]
    public async Task UpdateCategory_ChangesTheMethodAndKeepsTheAccountsThatAreNotSent()
    {
        var world = await factory.SeedInventoryWorldAsync("ValCategory");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var inventory = await factory.AddValuationAccountAsync(world.Tenant, "1300");
        var cogs = await factory.AddValuationAccountAsync(world.Tenant, "5100");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var categoryId = (await (await owner.GetAtAsync($"{Root}/config?item_id={stock.ItemA}")).DataAsync()).EnumerateArray().First().GetProperty("category_id").GetString();

        using var first = await owner.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { valuation_method = "moving_average", inventory_account_id = inventory, cogs_account_id = cogs });
        using var second = await owner.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { valuation_method = "standard", cogs_account_id = (Guid?)null });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var data = await first.DataAsync();
        Assert.Equal((categoryId, "weighted_average", inventory.ToString(), cogs.ToString()), (data.GetProperty("id").GetString(), data.GetProperty("valuation_method").GetString(), data.GetProperty("inventory_account_id").GetString(), data.GetProperty("cogs_account_id").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("ppv_account_id").ValueKind);
        var again = await second.DataAsync();
        Assert.Equal(("standard_cost", inventory.ToString()), (again.GetProperty("valuation_method").GetString(), again.GetProperty("inventory_account_id").GetString()));
        Assert.Equal(JsonValueKind.Null, again.GetProperty("cogs_account_id").ValueKind);
        var config = (await (await owner.GetAtAsync($"{Root}/config?item_id={stock.ItemA}")).DataAsync()).EnumerateArray().First();
        Assert.Equal(("standard_cost", "category"), (config.GetProperty("effective_method").GetString(), config.GetProperty("source").GetString()));
    }

    [Fact]
    public async Task UpdateCategory_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("ValCategoryRules");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        var categoryId = (await (await owner.GetAtAsync($"{Root}/config?item_id={stock.ItemA}")).DataAsync()).EnumerateArray().First().GetProperty("category_id").GetString();

        using var empty = await owner.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { });
        using var invalid = await owner.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { valuation_method = "lifo", inventory_account_id = Guid.NewGuid(), cogs_account_id = Guid.NewGuid(), ppv_account_id = Guid.NewGuid(), landed_cost_clearing_account_id = Guid.NewGuid() });
        using var typed = await owner.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { valuation_method = 3, inventory_account_id = "x" });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/categories/{Guid.NewGuid()}", new { valuation_method = "fifo" });
        using var forbidden = await member.PutAsJsonAsync($"{Root}/categories/{categoryId}", new { valuation_method = "fifo" });

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("valuation_method", out _));
        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "valuation_method", "inventory_account_id", "cogs_account_id", "ppv_account_id", "landed_cost_clearing_account_id" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typedErrors.TryGetProperty("valuation_method", out _));
        Assert.True(typedErrors.TryGetProperty("inventory_account_id", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Snapshot_StoresTheWarehouseShare_AndRefreshesItTheSameDay()
    {
        var world = await factory.SeedInventoryWorldAsync("ValSnap");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var empty = await factory.AddPlainWarehouseAsync(world.Tenant, "NONE");
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await member.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, valuation_method = "STANDARD" });
        using var second = await owner.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, valuation_method = "moving_average" });
        using var byDefault = await owner.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = stock.ItemA, warehouse_id = empty });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await first.DataAsync();
        Assert.Equal((Today, "standard_cost", 500m, 2m, 1000m), (one.GetProperty("snapshot_date").GetString(), one.GetProperty("valuation_method").GetString(), one.GetProperty("quantity_on_hand").GetDecimal(), one.GetProperty("unit_cost").GetDecimal(), one.GetProperty("total_valuation").GetDecimal()));
        var two = await second.DataAsync();
        Assert.Equal((one.GetProperty("id").GetString(), "weighted_average", 1000m), (two.GetProperty("id").GetString(), two.GetProperty("valuation_method").GetString(), two.GetProperty("total_valuation").GetDecimal()));
        var share = await byDefault.DataAsync();
        Assert.Equal(("fifo", 0m, 0m), (share.GetProperty("valuation_method").GetString(), share.GetProperty("quantity_on_hand").GetDecimal(), share.GetProperty("total_valuation").GetDecimal()));
    }

    [Fact]
    public async Task Snapshot_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("ValSnapRules");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await owner.PostAsJsonAsync($"{Root}/snapshot", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = foreign.ItemA, warehouse_id = foreign.Warehouse, valuation_method = "lifo" });
        using var typed = await owner.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = 1, warehouse_id = "x", valuation_method = 2 });
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/snapshot", new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("stock_item_id", out _));
        Assert.True(emptyErrors.TryGetProperty("warehouse_id", out _));
        var unknownErrors = (await unknown.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "valuation_method" })
        {
            Assert.True(unknownErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    private static string Day(int offset) => DateTime.UtcNow.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
