// <copyright file="GoodsReceiptsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class GoodsReceiptsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.ReceiptsRoot;

    [Fact]
    public async Task Index_ListsTheReceiptsWithGridSupport()
    {
        var world = await factory.SeedPurchasesWorldAsync("Receipts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-GR-1", true, ("Bolts", 10m, 2m));
        var itemId = order.ItemIds[0].ToString();
        foreach (var day in new[] { 1, 2, 3 })
        {
            using var receive = await client.PostAsJsonAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}/receive", new { lines = new Dictionary<string, decimal> { [itemId] = day }, date = "2026-03-0" + day.ToString(System.Globalization.CultureInfo.InvariantCulture) });
            Assert.Equal(HttpStatusCode.Created, receive.StatusCode);
        }

        using var all = await client.GetAtAsync(Root);
        using var ascending = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc&per_page=2");
        using var values = await client.GetAtAsync(Root + "?grid_values=date");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(3, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["2026-03-01", "2026-03-02"], (await ascending.ReadJsonAsync()).Strings("date"));
        Assert.Equal("date", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Show_ReturnsTheReceiptWithItsLinesOrNotFound()
    {
        var world = await factory.SeedPurchasesWorldAsync("ReceiptsShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-GR-2", true, ("Bolts", 10m, 2m));
        using var receive = await client.PostAsJsonAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}/receive", new { });
        var receiptId = (await receive.ReadJsonAsync()).GetProperty("data").Id();

        using var show = await client.GetAtAsync($"{Root}/{receiptId}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        var line = Assert.Single(data.GetProperty("items").EnumerateArray());
        Assert.Equal(10m, line.GetProperty("quantity").AsDecimal());
        Assert.Equal(2m, line.GetProperty("unit_cost").AsDecimal());
        Assert.Equal(order.ItemIds[0].ToString(), line.GetProperty("purchase_order_item_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
