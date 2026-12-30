// <copyright file="SalesPricingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesPricingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/sales/pricing/price";
    private const string Policies = "/api/v1/sales/discount-policies";
    private const string PriceLists = CatalogTestSupport.Root + "/price-lists";

    [Fact]
    public async Task ListPrice_WithoutPolicies_IsReturnedUndiscounted()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingList");
        using var client = await factory.CreateBearerClientAsync(email);

        var data = await PriceAsync(client, product, contact, $"price_list_id={list}");

        Assert.Equal("price_list", data.GetProperty("price_source").GetString());
        Assert.Equal(list, data.GetProperty("price_list_id").GetString());
        Assert.Equal((100m, 100m, 0m, 100m), (data.GetProperty("list_price").AsDecimal(), data.GetProperty("unit_price").AsDecimal(), data.GetProperty("discount_percentage").AsDecimal(), data.GetProperty("net_unit_price").AsDecimal()));
        Assert.Empty(data.GetProperty("applied_discounts").EnumerateArray());
    }

    [Fact]
    public async Task DefaultPriceList_IsUsedWhenNoneIsGiven_AndAProductWithoutPriceHasNone()
    {
        var (email, contact, product, _) = await SetUpAsync("PricingDefault");
        using var client = await factory.CreateBearerClientAsync(email);

        var priced = await PriceAsync(client, product, contact);
        var unpriced = await PriceAsync(client, await factory.AddReferencedProductAsync(), contact);

        Assert.Equal(("price_list", 100m), (priced.GetProperty("price_source").GetString(), priced.GetProperty("list_price").AsDecimal()));
        Assert.Equal(("none", 0m), (unpriced.GetProperty("price_source").GetString(), unpriced.GetProperty("list_price").AsDecimal()));
    }

    [Fact]
    public async Task AutoApplyPercentage_ReducesTheNetPrice()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingPercent");
        using var client = await factory.CreateBearerClientAsync(email);
        _ = await client.CreateAsync(Policies, new { code = "TEN", name = "Ten percent", discount_type = "percentage", value = 10, auto_apply = true });

        var data = await PriceAsync(client, product, contact, $"price_list_id={list}");

        Assert.Equal((100m, 10m, 90m), (data.GetProperty("unit_price").AsDecimal(), data.GetProperty("discount_percentage").AsDecimal(), data.GetProperty("net_unit_price").AsDecimal()));
        var applied = Assert.Single(data.GetProperty("applied_discounts").EnumerateArray());
        Assert.Equal("TEN", applied.GetProperty("code").GetString());
    }

    [Fact]
    public async Task AutoApplyFixedAmount_ReducesTheUnitPrice()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingFixed");
        using var client = await factory.CreateBearerClientAsync(email);
        _ = await client.CreateAsync(Policies, new { code = "FIX", name = "Fifteen off", discount_type = "fixed_amount", value = 15, auto_apply = true });

        var data = await PriceAsync(client, product, contact, $"price_list_id={list}");

        Assert.Equal((85m, 15m, 85m, 0m), (data.GetProperty("unit_price").AsDecimal(), data.GetProperty("fixed_discount_per_unit").AsDecimal(), data.GetProperty("net_unit_price").AsDecimal(), data.GetProperty("discount_percentage").AsDecimal()));
    }

    [Fact]
    public async Task ExplicitPolicy_IsAppliedEvenWithoutAutoApply_AndMarkedAsRequested()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingExplicit");
        using var client = await factory.CreateBearerClientAsync(email);
        var policy = await client.CreateAsync(Policies, new { code = "MANUAL", name = "Manual", discount_type = "percentage", value = 20, auto_apply = false });

        var without = await PriceAsync(client, product, contact, $"price_list_id={list}");
        var with = await PriceAsync(client, product, contact, $"price_list_id={list}&discount_policy_id={policy.Id()}");

        Assert.Empty(without.GetProperty("applied_discounts").EnumerateArray());
        Assert.Equal((20m, 80m), (with.GetProperty("discount_percentage").AsDecimal(), with.GetProperty("net_unit_price").AsDecimal()));
        Assert.Equal("MANUAL", Assert.Single(with.GetProperty("applied_discounts").EnumerateArray()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task NonStackablePolicy_StopsLowerPriorityOnes_WhileStackableOnesCompound()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingStack");
        using var client = await factory.CreateBearerClientAsync(email);
        _ = await client.CreateAsync(Policies, new { code = "FIRST", name = "First", discount_type = "percentage", value = 10, auto_apply = true, priority = 1, is_stackable = false });
        _ = await client.CreateAsync(Policies, new { code = "SECOND", name = "Second", discount_type = "percentage", value = 20, auto_apply = true, priority = 2, is_stackable = false });
        var single = await PriceAsync(client, product, contact, $"price_list_id={list}");

        var (stackEmail, stackContact, stackProduct, stackList) = await SetUpAsync("PricingStackable");
        using var stackClient = await factory.CreateBearerClientAsync(stackEmail);
        _ = await stackClient.CreateAsync(Policies, new { code = "A", name = "A", discount_type = "percentage", value = 10, auto_apply = true, priority = 1, is_stackable = true });
        _ = await stackClient.CreateAsync(Policies, new { code = "B", name = "B", discount_type = "percentage", value = 10, auto_apply = true, priority = 2, is_stackable = true });
        var compound = await PriceAsync(stackClient, stackProduct, stackContact, $"price_list_id={stackList}");

        Assert.Equal(("FIRST", 10m), (Assert.Single(single.GetProperty("applied_discounts").EnumerateArray()).GetProperty("code").GetString(), single.GetProperty("discount_percentage").AsDecimal()));
        Assert.Equal(2, compound.GetProperty("applied_discounts").GetArrayLength());
        Assert.Equal((19m, 81m), (compound.GetProperty("discount_percentage").AsDecimal(), compound.GetProperty("net_unit_price").AsDecimal()));
    }

    [Fact]
    public async Task RuleWithAThreshold_AppliesOnlyFromTheMinimumQuantity()
    {
        var (email, contact, product, list) = await SetUpAsync("PricingRules");
        using var client = await factory.CreateBearerClientAsync(email);
        _ = await client.CreateAsync(Policies, new
        {
            code = "BULK",
            name = "Bulk",
            discount_type = "percentage",
            value = 0,
            auto_apply = true,
            rules = new[] { new { product_id = product, min_threshold = 5, discount_percent = 7 } },
        });

        var few = await PriceAsync(client, product, contact, $"price_list_id={list}", quantity: 1);
        var many = await PriceAsync(client, product, contact, $"price_list_id={list}", quantity: 5);

        Assert.Empty(few.GetProperty("applied_discounts").EnumerateArray());
        Assert.Equal((7m, 93m), (many.GetProperty("discount_percentage").AsDecimal(), many.GetProperty("net_unit_price").AsDecimal()));
    }

    [Fact]
    public async Task InvalidInput_IsRefused()
    {
        var (email, contact, product, _) = await SetUpAsync("PricingInvalid");
        using var client = await factory.CreateBearerClientAsync(email);

        using var missing = await client.GetAtAsync(Path);
        using var quantity = await client.GetAtAsync($"{Path}?product_id={product}&quantity=0");
        using var list = await client.GetAtAsync($"{Path}?product_id={product}&contact_id={contact}&price_list_id={Guid.CreateVersion7()}");
        using var policy = await client.GetAtAsync($"{Path}?product_id={product}&discount_policy_id={Guid.CreateVersion7()}");
        using var negative = await client.GetAtAsync($"{Path}?product_id={product}&order_amount=-1");
        using var unknownContact = await client.GetAtAsync($"{Path}?product_id={product}&contact_id={Guid.CreateVersion7()}");

        foreach (var response in new[] { missing, quantity, list, policy, negative, unknownContact })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await missing.ReadJsonAsync()).HasError("product_id"));
        Assert.True((await quantity.ReadJsonAsync()).HasError("quantity"));
        Assert.True((await list.ReadJsonAsync()).HasError("price_list_id"));
        Assert.True((await policy.ReadJsonAsync()).HasError("discount_policy_id"));
        Assert.True((await negative.ReadJsonAsync()).HasError("order_amount"));
        Assert.True((await unknownContact.ReadJsonAsync()).HasError("contact_id"));
    }

    [Fact]
    public async Task Access_IsEnforced()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingAccess");
        var product = await factory.AddReferencedProductAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousResponse = await anonymous.GetAtAsync($"{Path}?product_id={product}");
        using var deniedResponse = await denied.GetAtAsync($"{Path}?product_id={product}");
        using var readerResponse = await reader.GetAtAsync($"{Path}?product_id={product}");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerResponse.StatusCode);
    }

    private static async Task<JsonElement> PriceAsync(HttpClient client, Guid product, Guid contact, string? extra = null, int quantity = 1)
    {
        var query = $"product_id={product}&contact_id={contact}&quantity={quantity.ToString(CultureInfo.InvariantCulture)}&date=2026-05-01" + (extra is null ? string.Empty : "&" + extra);
        using var response = await client.GetAtAsync($"{Path}?{query}");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private async Task<(string Email, Guid Contact, Guid Product, string List)> SetUpAsync(string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var list = await client.CreateAsync(PriceLists, new { name = "Retail", currency = "EUR", is_default = true, items = new[] { new { product_id = product, price = 100 } } });
        return (world.OwnerEmail, contact, product, list.Id());
    }
}
