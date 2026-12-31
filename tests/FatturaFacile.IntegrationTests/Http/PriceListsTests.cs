// <copyright file="PriceListsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PriceListsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/price-lists";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract_AndItemsAreReplaced()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await client.CreateAsync(Path, new { name = "Parent", currency = "CHF" });
        var product = await factory.AddReferencedProductAsync();

        using var created = await client.PostAsJsonAsync(Path, new
        {
            name = " Retail ",
            currency = " EUR ",
            is_default = true,
            is_active = true,
            valid_from = "2026-01-01",
            valid_to = "2026-12-31",
            parent_price_list_id = parent.Id(),
            price_adjustment_percent = 10,
            code = " RT ",
            channel = "RETAIL",
            rounding_mode = "SWISS_005",
            priority = 5,
            items = new[]
            {
                new { product_id = product, price = 12.5, min_quantity = 1, max_quantity = 9, discount_cascade = "10+5", discount_mode = "ADDITIVE", valid_from = "2026-01-01", valid_to = "2026-06-30" },
            },
        });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        var item = data.GetProperty("items")[0];
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var renamed = await client.PatchAsJsonAsync($"{Path}/{id}", new { name = "Retail 2026" });
        using var replaced = await client.PutAsJsonAsync($"{Path}/{id}", new { items = new[] { new { product_id = product, price = 20, min_quantity = 5 } } });
        using var cleared = await client.PatchAsJsonAsync($"{Path}/{id}", new { items = Array.Empty<object>() });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("Retail", data.GetProperty("name").GetString());
        Assert.Equal("EUR", data.GetProperty("currency").GetString());
        Assert.True(data.GetProperty("is_default").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.StartsWith("2026-01-01", data.GetProperty("valid_from").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("2026-12-31", data.GetProperty("valid_to").GetString(), StringComparison.Ordinal);
        Assert.Equal(parent.Id(), data.GetProperty("parent_price_list_id").GetString());
        Assert.Equal("10.000", data.GetProperty("price_adjustment_percent").GetString());
        Assert.Equal("RT", data.GetProperty("code").GetString());
        Assert.Equal("RETAIL", data.GetProperty("channel").GetString());
        Assert.Equal("SWISS_005", data.GetProperty("rounding_mode").GetString());
        Assert.Equal(5, data.GetProperty("priority").GetInt32());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(product.ToString(), item.GetProperty("product_id").GetString());
        Assert.Equal(id, item.GetProperty("price_list_id").GetString());
        Assert.Equal("12.5000", item.GetProperty("price").GetString());
        Assert.Equal("1.0000", item.GetProperty("min_quantity").GetString());
        Assert.Equal("9.0000", item.GetProperty("max_quantity").GetString());
        Assert.Equal("10+5", item.GetProperty("discount_cascade").GetString());
        Assert.Equal("ADDITIVE", item.GetProperty("discount_mode").GetString());
        Assert.StartsWith("2026-06-30", item.GetProperty("valid_to").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("items").GetArrayLength());
        var renamedData = (await renamed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Retail 2026", renamedData.GetProperty("name").GetString());
        Assert.Equal(1, renamedData.GetProperty("items").GetArrayLength());
        var replacedItems = (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("items");
        Assert.Equal(1, replacedItems.GetArrayLength());
        Assert.Equal("20.0000", replacedItems[0].GetProperty("price").GetString());
        Assert.Equal("5.0000", replacedItems[0].GetProperty("min_quantity").GetString());
        Assert.Equal(JsonValueKind.Null, replacedItems[0].GetProperty("max_quantity").ValueKind);
        Assert.Equal("MULTIPLICATIVE", replacedItems[0].GetProperty("discount_mode").GetString());
        Assert.Equal(0, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutOptionalFields_UsesTheDefaults()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var list = await client.CreateAsync(Path, new { name = "Minimal", currency = "CHF" });

        Assert.False(list.GetProperty("is_default").GetBoolean());
        Assert.True(list.GetProperty("is_active").GetBoolean());
        Assert.Equal("DEFAULT", list.GetProperty("channel").GetString());
        Assert.Equal("NONE", list.GetProperty("rounding_mode").GetString());
        Assert.Equal(0, list.GetProperty("priority").GetInt32());
        Assert.Equal(JsonValueKind.Null, list.GetProperty("code").ValueKind);
        Assert.Equal(JsonValueKind.Null, list.GetProperty("parent_price_list_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, list.GetProperty("valid_from").ValueKind);
        Assert.Equal(0, list.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Index_OrdersByPriorityThenName_AndOmitsTheItems()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Path, new { name = "Beta", currency = "CHF", priority = 1, items = new[] { new { product_id = await factory.AddReferencedProductAsync(), price = 1 } } });
        _ = await client.CreateAsync(Path, new { name = "Alpha", currency = "CHF", priority = 1 });
        _ = await client.CreateAsync(Path, new { name = "Zulu", currency = "CHF", priority = 9 });
        _ = await client.CreateAsync(Path, new { name = "Low", currency = "CHF", priority = -3 });

        using var list = await client.GetAtAsync(Path);
        var body = await list.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(["Zulu", "Alpha", "Beta", "Low"], body.Strings("name"));
        Assert.All(body.GetProperty("data").EnumerateArray(), row => Assert.False(row.TryGetProperty("items", out _)));
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var existing = await client.CreateAsync(Path, new { name = "Existing", currency = "CHF", code = "TAKEN" });

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var duplicates = await client.PostAsJsonAsync(Path, new { name = "Existing", currency = "CHF", code = "TAKEN" });
        using var lengths = await client.PostAsJsonAsync(Path, new { name = new string('n', PriceList.NameMaxLength + 1), currency = "CH", code = new string('c', PriceList.CodeMaxLength + 1) });
        using var ranges = await client.PostAsJsonAsync(Path, new { name = "R", currency = "CHF", price_adjustment_percent = 1001, priority = 1001, channel = "TV", rounding_mode = "UP" });
        using var lowRange = await client.PostAsJsonAsync(Path, new { name = "R2", currency = "CHF", price_adjustment_percent = -101, priority = -1001 });
        using var types = await client.PostAsJsonAsync(Path, new { name = "T", currency = "CHF", is_default = "maybe", is_active = 7, valid_from = "yesterday", priority = "abc", price_adjustment_percent = "x", parent_price_list_id = "nope" });
        using var window = await client.PostAsJsonAsync(Path, new { name = "W", currency = "CHF", valid_from = "2026-02-01", valid_to = "2026-01-01" });
        using var toWithoutFrom = await client.PostAsJsonAsync(Path, new { name = "W2", currency = "CHF", valid_to = "2026-01-01" });
        using var unknownParent = await client.PostAsJsonAsync(Path, new { name = "P", currency = "CHF", parent_price_list_id = Guid.CreateVersion7() });
        using var sameOnSelf = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { name = "Existing", code = "TAKEN" });

        var missingBody = await missing.ReadJsonAsync();
        Assert.True(missingBody.HasError("name"));
        Assert.True(missingBody.HasError("currency"));
        var duplicateBody = await duplicates.ReadJsonAsync();
        Assert.True(duplicateBody.HasError("name"));
        Assert.True(duplicateBody.HasError("code"));
        var lengthBody = await lengths.ReadJsonAsync();
        Assert.True(lengthBody.HasError("name"));
        Assert.True(lengthBody.HasError("currency"));
        Assert.True(lengthBody.HasError("code"));
        var rangeBody = await ranges.ReadJsonAsync();
        foreach (var field in new[] { "price_adjustment_percent", "priority", "channel", "rounding_mode" })
        {
            Assert.True(rangeBody.HasError(field), field);
        }

        var lowBody = await lowRange.ReadJsonAsync();
        Assert.True(lowBody.HasError("price_adjustment_percent"));
        Assert.True(lowBody.HasError("priority"));
        var typeBody = await types.ReadJsonAsync();
        foreach (var field in new[] { "is_default", "is_active", "valid_from", "priority", "price_adjustment_percent", "parent_price_list_id" })
        {
            Assert.True(typeBody.HasError(field), field);
        }

        Assert.True((await window.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await toWithoutFrom.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await unknownParent.ReadJsonAsync()).HasError("parent_price_list_id"));
        foreach (var response in new[] { missing, duplicates, lengths, ranges, lowRange, types, window, toWithoutFrom, unknownParent })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, sameOnSelf.StatusCode);
    }

    [Fact]
    public async Task InvalidItems_AreReportedWithNestedKeys()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var body = $$"""{ "name": "Items", "currency": "CHF", "items": [ { "price": -1 }, { "product_id": "nope", "price": "abc", "min_quantity": "x" }, { "product_id": "{{Guid.Empty}}", "price": 1 }, { "product_id": "{{product}}", "price": 1, "min_quantity": 0, "max_quantity": -1, "discount_cascade": "10++", "discount_mode": "BAD", "valid_to": "2026-01-01" }, { "product_id": "{{product}}", "price": 1, "valid_from": "2026-02-01", "valid_to": "2026-01-01" } ] }""";

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent(body, Encoding.UTF8, "application/json"));
        using var notAnArray = await client.PostAsJsonAsync(Path, new { name = "NA", currency = "CHF", items = "x" });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(errors.TryGetProperty("items.0.product_id", out _));
        Assert.True(errors.TryGetProperty("items.0.price", out _));
        Assert.Equal("The items.1.product id field must be a valid UUID.", errors.GetProperty("items.1.product_id")[0].GetString());
        Assert.Equal("The items.1.price field must be a number.", errors.GetProperty("items.1.price")[0].GetString());
        Assert.Equal("The items.1.min quantity field must be a number.", errors.GetProperty("items.1.min_quantity")[0].GetString());
        Assert.True(errors.TryGetProperty("items.2.product_id", out _));
        foreach (var field in new[] { "min_quantity", "max_quantity", "discount_cascade", "discount_mode", "valid_to" })
        {
            Assert.True(errors.TryGetProperty($"items.3.{field}", out _), field);
        }

        Assert.True(errors.TryGetProperty("items.4.valid_to", out _));
        Assert.False(errors.TryGetProperty("items.4.product_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnArray.StatusCode);
        Assert.Equal("The items field must be an array.", (await notAnArray.ReadJsonAsync()).GetProperty("errors").GetProperty("items")[0].GetString());
    }

    [Fact]
    public async Task InconsistentRanges_AreBusinessRuleProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var list = await client.CreateAsync(Path, new { name = "Windowed", currency = "CHF", valid_from = "2026-01-01", valid_to = "2026-12-31" });

        using var maxBelowMin = await client.PostAsJsonAsync(Path, new { name = "Range", currency = "CHF", items = new[] { new { product_id = product, price = 1, min_quantity = 10, max_quantity = 5 } } });
        using var startAfterStoredEnd = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { valid_from = "2027-01-01" });
        using var endAlone = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { valid_to = "2026-06-30" });
        using var both = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { valid_from = "2026-02-01", valid_to = "2026-06-30" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, maxBelowMin.StatusCode);
        Assert.Equal("price_list_item_invalid_range", (await maxBelowMin.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, startAfterStoredEnd.StatusCode);
        Assert.Equal("price_list_invalid_validity", (await startAfterStoredEnd.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, endAlone.StatusCode);
        Assert.True((await endAlone.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.OK, both.StatusCode);
    }

    [Fact]
    public async Task ParentLoops_AreRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await client.CreateAsync(Path, new { name = "A", currency = "CHF" });
        var b = await client.CreateAsync(Path, new { name = "B", currency = "CHF", parent_price_list_id = a.Id() });
        var c = await client.CreateAsync(Path, new { name = "C", currency = "CHF", parent_price_list_id = b.Id() });

        using var self = await client.PatchAsJsonAsync($"{Path}/{a.Id()}", new { parent_price_list_id = a.Id() });
        using var direct = await client.PatchAsJsonAsync($"{Path}/{a.Id()}", new { parent_price_list_id = b.Id() });
        using var indirect = await client.PutAsJsonAsync($"{Path}/{a.Id()}", new { parent_price_list_id = c.Id() });
        using var fine = await client.PatchAsJsonAsync($"{Path}/{c.Id()}", new { parent_price_list_id = a.Id(), price_adjustment_percent = -10 });
        using var detached = await client.PatchAsJsonAsync($"{Path}/{c.Id()}", new { parent_price_list_id = (string?)null });

        foreach (var response in new[] { self, direct, indirect })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("parent_price_list_id"));
        }

        var fineData = (await fine.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, fine.StatusCode);
        Assert.Equal(a.Id(), fineData.GetProperty("parent_price_list_id").GetString());
        Assert.Equal("-10.000", fineData.GetProperty("price_adjustment_percent").GetString());
        Assert.Equal(JsonValueKind.Null, (await detached.ReadJsonAsync()).GetProperty("data").GetProperty("parent_price_list_id").ValueKind);
    }

    [Fact]
    public async Task Delete_RemovesTheItemsAndKeepsTheChildLists()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await client.CreateAsync(Path, new { name = "Parent", currency = "CHF", items = new[] { new { product_id = await factory.AddReferencedProductAsync(), price = 3 } } });
        var child = await client.CreateAsync(Path, new { name = "Child", currency = "CHF", parent_price_list_id = parent.Id() });
        var parentId = Guid.Parse(parent.Id());

        using var deleted = await client.DeleteAtAsync($"{Path}/{parentId}");
        using var again = await client.DeleteAtAsync($"{Path}/{parentId}");
        using var childShow = await client.GetAtAsync($"{Path}/{child.Id()}");
        using var list = await client.GetAtAsync(Path);
        var remaining = await factory.InGlobalScopeAsync(ctx => ctx.PriceListItems.CountAsync(i => i.PriceListId == parentId));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, childShow.StatusCode);
        Assert.Equal(["Child"], (await list.ReadJsonAsync()).Strings("name"));
        Assert.Equal(0, remaining);
    }

    [Fact]
    public async Task OtherTenantsPriceLists_AreInvisibleAndCannotBeParents()
    {
        var world = await factory.SeedCatalogWorldAsync("PriceLists");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new PriceList("Foreign secret", "CHF");
            foreign.AssignTenant(world.Foreign);
            ctx.PriceLists.Add(foreign);
            await ctx.SaveChangesAsync();
            return foreign.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Path);
        using var missing = await client.GetAtAsync($"{Path}/{Guid.CreateVersion7()}");
        using var show = await client.GetAtAsync($"{Path}/{foreignId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignId}", new { name = "Hijacked" });
        using var delete = await client.DeleteAtAsync($"{Path}/{foreignId}");
        using var asParent = await client.PostAsJsonAsync(Path, new { name = "Child", currency = "CHF", parent_price_list_id = foreignId });

        Assert.Empty((await list.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, asParent.StatusCode);
        Assert.True((await asParent.ReadJsonAsync()).HasError("parent_price_list_id"));
    }
}
