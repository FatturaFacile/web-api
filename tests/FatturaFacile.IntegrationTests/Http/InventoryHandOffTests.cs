// <copyright file="InventoryHandOffTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryHandOffTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = InventoryTestSupport.Root + "/reorder-rules";
    private const string HandOff = InventoryTestSupport.Root + "/replenishment/hand-off";

    [Fact]
    public async Task HandOff_CreatesOneSuggestionPerRuleAtItsReorderPoint_AndNothingTheSecondTime()
    {
        var world = await factory.SeedInventoryWorldAsync("HandOff");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier AG");
        using var needed = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemB, reorder_point = 5, max_stock_level = 6, economic_order_quantity = 10, min_stock_level = 0, lead_time_days = 7, preferred_supplier_id = supplier });
        using var covered = await owner.PostAsJsonAsync(Rules, new { warehouse_id = stock.Warehouse, stock_item_id = stock.ItemA, reorder_point = 100, max_stock_level = 1000, economic_order_quantity = 100, min_stock_level = 0 });
        Assert.Equal(HttpStatusCode.Created, needed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, covered.StatusCode);
        var ruleId = (await needed.DataAsync()).GetProperty("id").GetString();

        using var first = await owner.PostAsJsonAsync(HandOff, new { });
        using var second = await owner.PostAsJsonAsync(HandOff, new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var data = await first.DataAsync();
        Assert.Equal(1, data.GetProperty("created").GetInt32());
        var suggestion = Assert.Single(data.GetProperty("data").EnumerateArray());
        Assert.Equal("reorder_rule", suggestion.GetProperty("source").GetString());
        Assert.Equal(ruleId, suggestion.GetProperty("source_id").GetString());
        Assert.Equal("open", suggestion.GetProperty("status").GetString());
        Assert.Equal("10.0000", suggestion.GetProperty("quantity").GetString());
        Assert.Equal(0, (await second.DataAsync()).GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task HandOff_NeedsTheWriteRightOfTheInventoryModule()
    {
        var world = await factory.SeedInventoryWorldAsync("HandOffAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var byReader = await reader.PostAsJsonAsync(HandOff, new { });
        using var byDenied = await denied.PostAsJsonAsync(HandOff, new { });

        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
    }
}
