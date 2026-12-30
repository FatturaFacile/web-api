// <copyright file="PriceResolutionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PriceResolutionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/price-lists";

    [Fact]
    public async Task WithoutAnApplicableDefaultList_NoPriceIsReturned()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        _ = await client.CreateAsync(Path, new { name = "Not default", currency = "CHF", items = new[] { new { product_id = product, price = 10 } } });
        _ = await client.CreateAsync(Path, new { name = "Inactive", currency = "CHF", is_default = true, is_active = false, items = new[] { new { product_id = product, price = 11 } } });

        var data = await ResolveAsync(client, product, "date=2026-05-01");

        Assert.Equal(product.ToString(), data.GetProperty("product_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("price_list_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("currency").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("base_price").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("price").ValueKind);
        Assert.Equal(1m, data.GetProperty("quantity").AsDecimal());
        Assert.Equal("2026-05-01", data.GetProperty("date").GetString());
    }

    [Fact]
    public async Task TheDefaultListWithTheHighestPriorityWins_ThenTheName()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var low = await CreateListAsync(client, "Low", priority: 1, price: 5, product);
        var high = await CreateListAsync(client, "High", priority: 5, price: 7, product);
        _ = await client.CreateAsync(Path, new { name = "Disabled", currency = "CHF", is_default = true, is_active = false, priority = 99, items = new[] { new { product_id = product, price = 9 } } });
        var tieWorld = await factory.SeedCatalogWorldAsync("Resolve");
        using var tieClient = await factory.CreateBearerClientAsync(tieWorld.OwnerEmail);
        var tieProduct = await factory.AddReferencedProductAsync();
        _ = await CreateListAsync(tieClient, "B tie", priority: 5, price: 1, tieProduct);
        _ = await CreateListAsync(tieClient, "A tie", priority: 5, price: 2, tieProduct);

        var data = await ResolveAsync(client, product, "date=2026-05-01");
        var tie = await ResolveAsync(tieClient, tieProduct, "date=2026-05-01");

        Assert.Equal(7m, data.GetProperty("price").AsDecimal());
        Assert.Equal(high, data.GetProperty("price_list_id").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.NotEqual(low, data.GetProperty("price_list_id").GetString());
        Assert.Equal(2m, tie.GetProperty("price").AsDecimal());
    }

    [Fact]
    public async Task DiscountCascade_AppliesMultiplicativelyOrAdditively()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chained = await factory.AddReferencedProductAsync();
        var summed = await factory.AddReferencedProductAsync();
        var plain = await factory.AddReferencedProductAsync();
        var overDiscounted = await factory.AddReferencedProductAsync();
        _ = await client.CreateAsync(Path, new
        {
            name = "Discounts",
            currency = "CHF",
            is_default = true,
            items = new object[]
            {
                new { product_id = chained, price = 100, discount_cascade = "10+5", discount_mode = "MULTIPLICATIVE" },
                new { product_id = summed, price = 100, discount_cascade = "10+5", discount_mode = "ADDITIVE" },
                new { product_id = plain, price = 100 },
                new { product_id = overDiscounted, price = 100, discount_cascade = "60+60", discount_mode = "ADDITIVE" },
            },
        });

        var multiplicative = await ResolveAsync(client, chained, "date=2026-05-01");
        var additive = await ResolveAsync(client, summed, "date=2026-05-01");
        var undiscounted = await ResolveAsync(client, plain, "date=2026-05-01");
        var floor = await ResolveAsync(client, overDiscounted, "date=2026-05-01");

        Assert.Equal(85.5m, multiplicative.GetProperty("price").AsDecimal());
        Assert.Equal(100m, multiplicative.GetProperty("base_price").AsDecimal());
        Assert.Equal("10+5", multiplicative.GetProperty("discount_cascade").GetString());
        Assert.Equal("MULTIPLICATIVE", multiplicative.GetProperty("discount_mode").GetString());
        Assert.Equal(85m, additive.GetProperty("price").AsDecimal());
        Assert.Equal("ADDITIVE", additive.GetProperty("discount_mode").GetString());
        Assert.Equal(100m, undiscounted.GetProperty("price").AsDecimal());
        Assert.Equal(JsonValueKind.Null, undiscounted.GetProperty("discount_cascade").ValueKind);
        Assert.Equal(0m, floor.GetProperty("price").AsDecimal());
    }

    [Fact]
    public async Task RoundingModes_RoundTheFinalPrice()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var up = await factory.AddReferencedProductAsync();
        var down = await factory.AddReferencedProductAsync();
        var half = await factory.AddReferencedProductAsync();
        var discounted = await factory.AddReferencedProductAsync();
        var list = await client.CreateAsync(Path, new
        {
            name = "Rounding",
            currency = "CHF",
            is_default = true,
            items = new object[]
            {
                new { product_id = up, price = 10.03 },
                new { product_id = down, price = 10.02 },
                new { product_id = half, price = 10.005 },
                new { product_id = discounted, price = 33.33, discount_cascade = "10" },
            },
        });
        var unrounded = await ResolveAsync(client, half, "date=2026-05-01");

        using var swiss = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { rounding_mode = "SWISS_005" });
        var swissUp = await ResolveAsync(client, up, "date=2026-05-01");
        var swissDown = await ResolveAsync(client, down, "date=2026-05-01");
        var swissDiscounted = await ResolveAsync(client, discounted, "date=2026-05-01");
        using var halfUp = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { rounding_mode = "HALF_UP_001" });
        var halfUpPrice = await ResolveAsync(client, half, "date=2026-05-01");
        using var restored = await client.PatchAsJsonAsync($"{Path}/{list.Id()}", new { rounding_mode = (string?)null });
        var restoredPrice = await ResolveAsync(client, half, "date=2026-05-01");

        Assert.Equal(10.005m, unrounded.GetProperty("price").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, swiss.StatusCode);
        Assert.Equal(10.05m, swissUp.GetProperty("price").AsDecimal());
        Assert.Equal(10.00m, swissDown.GetProperty("price").AsDecimal());
        Assert.Equal(30.00m, swissDiscounted.GetProperty("price").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, halfUp.StatusCode);
        Assert.Equal(10.01m, halfUpPrice.GetProperty("price").AsDecimal());
        Assert.Equal("NONE", (await restored.ReadJsonAsync()).GetProperty("data").GetProperty("rounding_mode").GetString());
        Assert.Equal(10.005m, restoredPrice.GetProperty("price").AsDecimal());
    }

    [Fact]
    public async Task QuantityTiers_PickTheHighestMinimumThatCoversTheQuantity()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        _ = await client.CreateAsync(Path, new
        {
            name = "Tiers",
            currency = "CHF",
            is_default = true,
            items = new object[]
            {
                new { product_id = product, price = 10, min_quantity = 1, max_quantity = 9 },
                new { product_id = product, price = 8, min_quantity = 10 },
                new { product_id = product, price = 6, min_quantity = 100 },
            },
        });
        var expected = new (string Quantity, decimal? Price)[]
        {
            ("1", 10m), ("9", 10m), ("9.5", null), ("10", 8m), ("99.99", 8m), ("100", 6m), ("1000", 6m), ("0.5", null),
        };

        foreach (var (quantity, price) in expected)
        {
            var data = await ResolveAsync(client, product, $"quantity={quantity}&date=2026-05-01");
            decimal? actual = data.GetProperty("price").ValueKind == JsonValueKind.Null ? null : data.GetProperty("price").AsDecimal();
            Assert.Equal(price, actual);
            Assert.Equal(decimal.Parse(quantity, CultureInfo.InvariantCulture), data.GetProperty("quantity").AsDecimal());
        }

        var defaultQuantity = await ResolveAsync(client, product, "date=2026-05-01");
        Assert.Equal(10m, defaultQuantity.GetProperty("price").AsDecimal());
        Assert.Equal(1m, defaultQuantity.GetProperty("quantity").AsDecimal());
    }

    [Fact]
    public async Task ItemValidity_LimitsTheDatesAPriceApplies()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seasonal = await factory.AddReferencedProductAsync();
        var expired = await factory.AddReferencedProductAsync();
        _ = await client.CreateAsync(Path, new
        {
            name = "Seasonal",
            currency = "CHF",
            is_default = true,
            items = new object[]
            {
                new { product_id = seasonal, price = 10, valid_from = "2026-01-01", valid_to = "2026-01-31" },
                new { product_id = expired, price = 10, valid_from = "2000-01-01", valid_to = "2000-12-31" },
            },
        });

        var inside = await ResolveAsync(client, seasonal, "date=2026-01-15");
        var firstDay = await ResolveAsync(client, seasonal, "date=2026-01-01");
        var lastDay = await ResolveAsync(client, seasonal, "date=2026-01-31");
        var before = await ResolveAsync(client, seasonal, "date=2025-12-31");
        var after = await ResolveAsync(client, seasonal, "date=2026-02-01");
        var today = await ResolveAsync(client, expired, query: null);

        Assert.Equal(10m, inside.GetProperty("price").AsDecimal());
        Assert.Equal(10m, firstDay.GetProperty("price").AsDecimal());
        Assert.Equal(10m, lastDay.GetProperty("price").AsDecimal());
        Assert.Equal(JsonValueKind.Null, before.GetProperty("price").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("price").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, after.GetProperty("price_list_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, today.GetProperty("price").ValueKind);
        Assert.InRange(
            DateOnly.Parse(today.GetProperty("date").GetString()!, CultureInfo.InvariantCulture),
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1),
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1));
    }

    [Fact]
    public async Task ListValidity_LimitsTheDatesTheListApplies()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var list = await client.CreateAsync(Path, new
        {
            name = "Spring",
            currency = "CHF",
            is_default = true,
            valid_from = "2026-03-01",
            valid_to = "2026-03-31",
            items = new[] { new { product_id = product, price = 10 } },
        });

        var inside = await ResolveAsync(client, product, "date=2026-03-15");
        var firstDay = await ResolveAsync(client, product, "date=2026-03-01");
        var lastDay = await ResolveAsync(client, product, "date=2026-03-31");
        var before = await ResolveAsync(client, product, "date=2026-02-28");
        var after = await ResolveAsync(client, product, "date=2026-04-01");

        Assert.Equal(list.Id(), inside.GetProperty("price_list_id").GetString());
        Assert.Equal(10m, firstDay.GetProperty("price").AsDecimal());
        Assert.Equal(10m, lastDay.GetProperty("price").AsDecimal());
        Assert.Equal(JsonValueKind.Null, before.GetProperty("price_list_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("price_list_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("price").ValueKind);
    }

    [Fact]
    public async Task ParentLists_SupplyThePriceScaledByEveryAdjustmentPassed()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var inherited = await factory.AddReferencedProductAsync();
        var own = await factory.AddReferencedProductAsync();
        var discounted = await factory.AddReferencedProductAsync();
        var grandparent = await client.CreateAsync(Path, new
        {
            name = "Grandparent",
            currency = "CHF",
            items = new object[]
            {
                new { product_id = inherited, price = 100 },
                new { product_id = discounted, price = 100, discount_cascade = "10" },
            },
        });
        var parent = await client.CreateAsync(Path, new { name = "Parent", currency = "CHF", parent_price_list_id = grandparent.Id(), price_adjustment_percent = 20 });
        var child = await client.CreateAsync(Path, new
        {
            name = "Child",
            currency = "EUR",
            is_default = true,
            parent_price_list_id = parent.Id(),
            price_adjustment_percent = 10,
            items = new[] { new { product_id = own, price = 50 } },
        });

        var viaTwoParents = await ResolveAsync(client, inherited, "date=2026-05-01");
        var ownPrice = await ResolveAsync(client, own, "date=2026-05-01");
        var discountedByParent = await ResolveAsync(client, discounted, "date=2026-05-01");
        using var swiss = await client.PatchAsJsonAsync($"{Path}/{child.Id()}", new { rounding_mode = "SWISS_005", parent_price_list_id = grandparent.Id() });
        var rounded = await ResolveAsync(client, discounted, "date=2026-05-01");

        Assert.Equal(132m, viaTwoParents.GetProperty("price").AsDecimal());
        Assert.Equal(100m, viaTwoParents.GetProperty("base_price").AsDecimal());
        Assert.Equal(child.Id(), viaTwoParents.GetProperty("price_list_id").GetString());
        Assert.Equal("EUR", viaTwoParents.GetProperty("currency").GetString());
        Assert.Equal(50m, ownPrice.GetProperty("price").AsDecimal());
        Assert.Equal(118.8m, discountedByParent.GetProperty("price").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, swiss.StatusCode);
        Assert.Equal(99m, rounded.GetProperty("price").AsDecimal());
    }

    [Fact]
    public async Task ParentChains_WithoutAPriceOrWithACycle_ReturnNoPrice()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        var cyclic = await factory.InGlobalScopeAsync(async ctx =>
        {
            var first = new PriceList("Cycle A", "CHF");
            var second = new PriceList("Cycle B", "CHF");
            first.AssignTenant(world.Tenant);
            second.AssignTenant(world.Tenant);
            first.SetDefault(isDefault: true);
            ctx.PriceLists.AddRange(first, second);
            await ctx.SaveChangesAsync();

            // The lists point at each other only once both rows exist: one save cannot insert a cycle
            first.SetParent(second.Id, adjustmentPercent: null);
            second.SetParent(first.Id, adjustmentPercent: null);
            await ctx.SaveChangesAsync();
            return first.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await ResolveAsync(client, await factory.AddReferencedProductAsync(), "date=2026-05-01");

        Assert.Equal(cyclic.ToString(), data.GetProperty("price_list_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("price").ValueKind);
    }

    [Fact]
    public async Task DeletedParents_NoLongerSupplyPrices()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var parent = await CreateListAsync(client, "Parent", priority: 0, price: 100, product, isDefault: false);
        var child = await client.CreateAsync(Path, new { name = "Child", currency = "CHF", is_default = true, parent_price_list_id = parent });
        var before = await ResolveAsync(client, product, "date=2026-05-01");

        using var deleted = await client.DeleteAtAsync($"{Path}/{parent}");
        var after = await ResolveAsync(client, product, "date=2026-05-01");

        Assert.Equal(100m, before.GetProperty("price").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("price").ValueKind);
        Assert.Equal(child.Id(), after.GetProperty("price_list_id").GetString());
    }

    [Fact]
    public async Task ExistingContactWithoutPriceList_FallsBackToTheDefaultList_AndUnknownContactsAreRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        _ = await CreateListAsync(client, "Default", priority: 0, price: 12, product);
        var contact = await factory.AddContactAsync(world.Tenant, "Plain customer");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign customer");

        var data = await ResolveAsync(client, product, $"contact_id={contact}&date=2026-05-01");
        using var unknown = await client.GetAtAsync($"{Path}/resolve-price?product_id={product}&contact_id={Guid.CreateVersion7()}");
        using var otherTenant = await client.GetAtAsync($"{Path}/resolve-price?product_id={product}&contact_id={foreign}");

        Assert.Equal(12m, data.GetProperty("price").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherTenant.StatusCode);
    }

    [Fact]
    public async Task ContactWithAssignedPriceList_UsesThatListBeforeTheDefaultOne()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        _ = await CreateListAsync(client, "Default", priority: 0, price: 12, product);
        var special = await CreateListAsync(client, "Special", priority: 0, price: 9, product, isDefault: false);
        var contact = await factory.AddContactAsync(world.Tenant, "Special customer", configure: c => c.SetCommercialTerms(Guid.Parse(special), null));

        var data = await ResolveAsync(client, product, $"contact_id={contact}&date=2026-05-01");

        Assert.Equal(9m, data.GetProperty("price").AsDecimal());
        Assert.Equal(special, data.GetProperty("price_list_id").GetString());
    }

    [Fact]
    public async Task InvalidQueries_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{Path}/resolve-price");
        using var emptyProduct = await client.GetAtAsync($"{Path}/resolve-price?product_id={Guid.Empty}");
        using var badTypes = await client.GetAtAsync($"{Path}/resolve-price?product_id=nope&contact_id=nope&quantity=abc&date=yesterday");
        using var badContact = await client.GetAtAsync($"{Path}/resolve-price?product_id={Guid.CreateVersion7()}&contact_id={Guid.Empty}");
        using var zeroQuantity = await client.GetAtAsync($"{Path}/resolve-price?product_id={Guid.CreateVersion7()}&quantity=0");
        using var negativeQuantity = await client.GetAtAsync($"{Path}/resolve-price?product_id={Guid.CreateVersion7()}&quantity=-1");

        Assert.True((await missing.ReadJsonAsync()).HasError("product_id"));
        Assert.True((await emptyProduct.ReadJsonAsync()).HasError("product_id"));
        var typeBody = await badTypes.ReadJsonAsync();
        foreach (var field in new[] { "product_id", "contact_id", "quantity", "date" })
        {
            Assert.True(typeBody.HasError(field), field);
        }

        Assert.True((await badContact.ReadJsonAsync()).HasError("contact_id"));
        Assert.True((await zeroQuantity.ReadJsonAsync()).HasError("quantity"));
        Assert.True((await negativeQuantity.ReadJsonAsync()).HasError("quantity"));
        foreach (var response in new[] { missing, emptyProduct, badTypes, badContact, zeroQuantity, negativeQuantity })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task OtherTenantsLists_NeverSupplyPrices_AndTheEndpointIsGuarded()
    {
        var world = await factory.SeedCatalogWorldAsync("Resolve");
        var product = await factory.AddReferencedProductAsync();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new PriceList("Foreign default", "CHF");
            foreign.AssignTenant(world.Foreign);
            foreign.SetDefault(isDefault: true);
            var item = new PriceListItem(foreign.Id, world.Foreign, product, 99m);
            ctx.PriceLists.Add(foreign);
            ctx.PriceListItems.Add(item);
            return await ctx.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var query = $"{Path}/resolve-price?product_id={product}&date=2026-05-01";

        using var unauthenticated = await anonymous.GetAtAsync(query);
        using var deniedResponse = await denied.GetAtAsync(query);
        using var readerResponse = await reader.GetAtAsync(query);
        var ownerData = await ResolveAsync(owner, product, "date=2026-05-01");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal("module_access_denied", (await deniedResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, readerResponse.StatusCode);
        Assert.Equal(JsonValueKind.Null, ownerData.GetProperty("price").ValueKind);
        Assert.Equal(JsonValueKind.Null, ownerData.GetProperty("price_list_id").ValueKind);
    }

    private static async Task<JsonElement> ResolveAsync(HttpClient client, Guid product, string? query)
    {
        using var response = await client.GetAtAsync($"{Path}/resolve-price?product_id={product}" + (query is null ? string.Empty : "&" + query));
        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        return body.GetProperty("data").Clone();
    }

    private static async Task<string> CreateListAsync(HttpClient client, string name, int priority, decimal price, Guid product, bool isDefault = true)
    {
        var list = await client.CreateAsync(Path, new { name, currency = "CHF", is_default = isDefault, priority, items = new[] { new { product_id = product, price } } });
        return list.Id();
    }
}
