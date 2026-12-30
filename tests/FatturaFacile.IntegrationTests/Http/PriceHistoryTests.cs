// <copyright file="PriceHistoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The read-only price history: filters, order, the author of a change, the lists saved from the catalog and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PriceHistoryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pricing/price-history";

    [Fact]
    public async Task Index_ListsTheNewestChangeFirst_WithTheAuthorAndTheFilters()
    {
        var world = await factory.SeedCatalogWorldAsync("HistoryList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await PricingItemsTests.CreateListAsync(client);
        var second = await PricingItemsTests.CreateListAsync(client);
        var product = await factory.AddReferencedProductAsync();
        var item = (await client.CreateAsync(PricingItemsTests.Root(first), new { product_id = product, price = 1 })).Id();
        _ = await client.CreateAsync(PricingItemsTests.Root(second), new { product_id = await factory.AddReferencedProductAsync(), price = 2 });
        using var change = await client.PutAsJsonAsync($"{PricingItemsTests.Root(first)}/{item}", new { price = 3 });

        using var all = await client.GetAtAsync(Root);
        using var byList = await client.GetAtAsync($"{Root}?price_list_id={first}");
        using var byItem = await client.GetAtAsync($"{Root}?price_list_item_id={item}&per_page=1");
        using var byProduct = await client.GetAtAsync($"{Root}?product_id={product}");
        using var values = await client.GetAtAsync($"{Root}?grid_values=product_id");

        Assert.Equal(HttpStatusCode.OK, change.StatusCode);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal("3.0000", rows[0].GetProperty("new_price").GetString());
        Assert.Equal("User " + world.OwnerEmail, rows[0].GetProperty("changed_by_name").GetString());
        Assert.Equal(2, (await byList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var paged = await byItem.ReadJsonAsync();
        Assert.Equal(1, paged.GetProperty("data").GetArrayLength());
        Assert.Equal(2, paged.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, (await byProduct.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await values.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task SavingAPriceListFromTheCatalog_RecordsACreatedRowPerItem()
    {
        var world = await factory.SeedCatalogWorldAsync("HistoryCatalog");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();

        var list = await client.CreateAsync("/api/v1/catalog/price-lists", new { name = "Catalog list", currency = "CHF", items = new[] { new { product_id = product, price = 4.5 } } });
        using var history = await client.GetAtAsync($"{Root}?price_list_id={list.Id()}");

        var row = Assert.Single((await history.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("4.5000", row.GetProperty("new_price").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("old_price").ValueKind);
        Assert.Equal(product.ToString(), row.GetProperty("product_id").GetString());
    }

    [Fact]
    public async Task Index_HidesTheHistoryOfAnotherTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("HistoryTenancy");
        var other = await factory.SeedCatalogWorldAsync("HistoryTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await PricingItemsTests.CreateListAsync(otherClient);
        _ = await otherClient.CreateAsync(PricingItemsTests.Root(foreign), new { product_id = await factory.AddReferencedProductAsync(), price = 1 });

        using var own = await client.GetAtAsync(Root);
        using var byForeignList = await client.GetAtAsync($"{Root}?price_list_id={foreign}");

        Assert.Empty((await own.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await byForeignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
