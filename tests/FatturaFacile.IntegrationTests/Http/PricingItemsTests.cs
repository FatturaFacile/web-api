// <copyright file="PricingItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The price list item endpoints of the advanced pricing module: add, list, update, bulk save and delete, with the price
/// history they write, validation and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PricingItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Lists = "/api/v1/catalog/price-lists";

    [Fact]
    public async Task Crud_AddsListsUpdatesAndDeletesAnItem_AndWritesThePriceHistory()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingItems");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await CreateListAsync(client);
        var product = await factory.AddReferencedProductAsync();
        var other = await factory.AddReferencedProductAsync();

        using var store = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = 10, min_quantity = 5, max_quantity = 50, discount_cascade = "10,5+5", discount_mode = "ADDITIVE", valid_from = "2026-01-01", valid_to = "2026-12-31", reason = "launch" });
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var second = await client.PostAsJsonAsync(Root(list), new { product_id = other, price = 3 });
        using var put = await client.PutAsJsonAsync($"{Root(list)}/{id}", new { price = 12, reason = "increase" });
        using var untouched = await client.PutAsJsonAsync($"{Root(list)}/{id}", new { min_quantity = 1, discount_cascade = (string?)null });
        var updated = (await untouched.ReadJsonAsync()).GetProperty("data");
        using var filtered = await client.GetAtAsync($"{Root(list)}?product_id={product}");
        using var all = await client.GetAtAsync(Root(list));
        using var history = await client.GetAtAsync($"/api/v1/pricing/price-history?price_list_item_id={id}");
        using var delete = await client.DeleteAtAsync($"{Root(list)}/{id}");
        using var after = await client.GetAtAsync(Root(list));
        using var deleted = await client.GetAtAsync($"/api/v1/pricing/price-history?price_list_item_id={id}");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("10.0000", "5.0000", "50.0000", "10.5+5", "ADDITIVE"), (created.GetProperty("price").GetString(), created.GetProperty("min_quantity").GetString(), created.GetProperty("max_quantity").GetString(), created.GetProperty("discount_cascade").GetString(), created.GetProperty("discount_mode").GetString()));
        Assert.Equal(list, created.GetProperty("price_list_id").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(("12.0000", "1.0000", JsonValueKind.Null), (updated.GetProperty("price").GetString(), updated.GetProperty("min_quantity").GetString(), updated.GetProperty("discount_cascade").ValueKind));
        Assert.Equal(product.ToString(), Assert.Single((await filtered.ReadJsonAsync()).Strings("product_id")));
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var rows = (await history.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal(["increase", "launch"], rows.Where(r => r.GetProperty("reason").ValueKind == JsonValueKind.String).Select(r => r.GetProperty("reason").GetString()!).Order(StringComparer.Ordinal));
        Assert.Contains(rows, r => Has(r, "old_price", "10.0000") && Has(r, "new_price", "12.0000"));
        Assert.Contains(rows, r => Has(r, "old_price", null) && Has(r, "new_price", "10.0000") && Has(r, "new_discount_cascade", "10.5+5"));
        Assert.All(rows, r => Assert.Equal(world.Owner.ToString(), r.GetProperty("changed_by_user_id").GetString()));
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(other.ToString(), Assert.Single((await after.ReadJsonAsync()).Strings("product_id")));
        var last = (await deleted.ReadJsonAsync()).GetProperty("data").EnumerateArray().First();
        Assert.Equal("deleted", last.GetProperty("reason").GetString());
        Assert.Equal(JsonValueKind.Null, last.GetProperty("new_price").ValueKind);
    }

    [Fact]
    public async Task Bulk_CreatesAndUpdatesByProductQuantityAndValidityStart()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingBulk");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await CreateListAsync(client);
        var product = await factory.AddReferencedProductAsync();
        var other = await factory.AddReferencedProductAsync();
        _ = await client.PostAsJsonAsync($"{Root(list)}", new { product_id = product, price = 5 });

        using var bulk = await client.PostAsJsonAsync($"{Root(list)}/bulk", new
        {
            items = new object[]
            {
                new { product_id = product, price = 6 },
                new { product_id = other, price = 7, min_quantity = 2, valid_from = "2026-03-01", discount_cascade = "5" },
                new { product_id = other, price = 8, min_quantity = 2, valid_from = "2026-03-01" },
                new { product_id = other, price = 9, min_quantity = 2 },
            },
        });
        using var again = await client.PostAsJsonAsync($"{Root(list)}/bulk", new { items = new[] { new { product_id = product, price = 6 } }, reason = "same" });
        using var list2 = await client.GetAtAsync(Root(list));
        using var history = await client.GetAtAsync($"/api/v1/pricing/price-history?product_id={other}");

        var result = (await bulk.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, bulk.StatusCode);
        Assert.Equal((2, 2), (result.GetProperty("created").GetInt32(), result.GetProperty("updated").GetInt32()));
        var repeat = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 1), (repeat.GetProperty("created").GetInt32(), repeat.GetProperty("updated").GetInt32()));
        var prices = (await list2.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("price").GetString()!).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["6.0000", "8.0000", "9.0000"], prices);
        var reasons = (await history.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("reason").GetString()!).Distinct().ToArray();
        Assert.Equal(["bulk update"], reasons);
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingItemsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await CreateListAsync(client);
        var product = await factory.AddReferencedProductAsync();
        var valid = new { product_id = product, price = 1 };
        var id = (await client.CreateAsync(Root(list), valid)).Id();

        using var empty = await client.PostAsJsonAsync(Root(list), new { });
        using var rules = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = -1, min_quantity = 0, max_quantity = 0, discount_cascade = "a+b", discount_mode = "X", valid_to = "2026-01-01", reason = new string('r', 256) });
        using var tooHigh = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = 100_000_000_000m, discount_cascade = new string('1', 121) });
        using var range = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = 1, min_quantity = 5, max_quantity = 2 });
        using var reversed = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = 1, valid_from = "2026-05-01", valid_to = "2026-04-01" });
        using var types = await client.PostAsJsonAsync(Root(list), new { product_id = "nope", price = "abc", valid_from = "soon" });
        using var businessRange = await client.PostAsJsonAsync(Root(list), new { product_id = product, price = 1, max_quantity = 0.5 });
        using var putProduct = await client.PutAsJsonAsync($"{Root(list)}/{id}", new { product_id = (Guid?)null, price = (decimal?)null });

        foreach (var response in new[] { empty, rules, tooHigh, range, reversed, types, businessRange, putProduct })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var required = await empty.ReadJsonAsync();
        required.AssertErrors("product_id", "price");
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("price", "min_quantity", "max_quantity", "discount_cascade", "discount_mode", "valid_to", "reason");
        var high = await tooHigh.ReadJsonAsync();
        high.AssertErrors("price", "discount_cascade");
        Assert.True((await range.ReadJsonAsync()).HasError("max_quantity"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        var typed = await types.ReadJsonAsync();
        typed.AssertErrors("product_id", "price", "valid_from");
        var put = await putProduct.ReadJsonAsync();
        put.AssertErrors("product_id", "price");
    }

    [Fact]
    public async Task Bulk_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingBulkInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await CreateListAsync(client);
        var url = $"{Root(list)}/bulk";

        using var empty = await client.PostAsJsonAsync(url, new { });
        using var none = await client.PostAsJsonAsync(url, new { items = Array.Empty<object>() });
        using var tooMany = await client.PostAsJsonAsync(url, new { items = Enumerable.Range(0, 1001).Select(_ => new { product_id = Guid.CreateVersion7(), price = 1 }).ToArray() });
        using var rows = await client.PostAsJsonAsync(url, new { reason = new string('r', 256), items = new object[] { new { price = -1 }, new { product_id = await factory.AddReferencedProductAsync(), price = 1, min_quantity = 0, discount_cascade = "x", discount_mode = "Y" } } });
        using var notArray = await client.PostAsJsonAsync(url, new { items = "no" });
        using var notRows = await client.PostAsJsonAsync(url, new { items = new object[] { 5 } });
        using var reversed = await client.PostAsJsonAsync(url, new { items = new[] { new { product_id = Guid.CreateVersion7(), price = 1, valid_from = "2026-05-01", valid_to = "2026-04-01" } } });

        foreach (var response in new[] { empty, none, tooMany, rows, notArray, notRows, reversed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).HasError("items"));
        Assert.True((await none.ReadJsonAsync()).HasError("items"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("items"));
        var errors = await rows.ReadJsonAsync();
        errors.AssertErrors("reason", "items.0.product_id", "items.0.price", "items.1.min_quantity", "items.1.discount_cascade", "items.1.discount_mode");
        Assert.True((await notArray.ReadJsonAsync()).HasError("items"));
        Assert.True((await notRows.ReadJsonAsync()).HasError("items.0.product_id"));
    }

    [Fact]
    public async Task UnknownListOrItem_IsNotFound_AndAnotherTenantsListIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingItemsTenancy");
        var other = await factory.SeedCatalogWorldAsync("PricingItemsTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await CreateListAsync(client);
        var foreign = await CreateListAsync(otherClient);
        var foreignItem = (await otherClient.CreateAsync(Root(foreign), new { product_id = await factory.AddReferencedProductAsync(), price = 1 })).Id();
        var ownItem = (await client.CreateAsync(Root(mine), new { product_id = await factory.AddReferencedProductAsync(), price = 1 })).Id();
        var body = new { product_id = await factory.AddReferencedProductAsync(), price = 1 };
        var unknown = Guid.CreateVersion7();

        using var index = await client.GetAtAsync(Root(foreign));
        using var store = await client.PostAsJsonAsync(Root(foreign), body);
        using var bulk = await client.PostAsJsonAsync($"{Root(foreign)}/bulk", new { items = new[] { body } });
        using var put = await client.PutAsJsonAsync($"{Root(foreign)}/{foreignItem}", new { price = 2 });
        using var delete = await client.DeleteAtAsync($"{Root(foreign)}/{foreignItem}");
        using var crossList = await client.PutAsJsonAsync($"{Root(mine)}/{foreignItem}", new { price = 2 });
        using var crossDelete = await client.DeleteAtAsync($"{Root(unknown.ToString())}/{ownItem}");
        using var unknownItem = await client.DeleteAtAsync($"{Root(mine)}/{unknown}");
        using var unknownPut = await client.PutAsJsonAsync($"{Root(mine)}/{unknown}", new { price = 2 });

        foreach (var response in new[] { index, store, bulk, put, delete, crossList, crossDelete, unknownItem, unknownPut })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    internal static bool Has(JsonElement row, string property, string? expected) =>
        string.Equals(row.GetProperty(property).GetString(), expected, StringComparison.Ordinal);

    internal static string Root(string list) => $"/api/v1/pricing/price-lists/{list}/items";

    internal static async Task<string> CreateListAsync(HttpClient client)
    {
        var list = await client.CreateAsync(Lists, new { name = "List " + Guid.NewGuid().ToString("N")[..6], currency = "CHF" });
        return list.Id();
    }
}
