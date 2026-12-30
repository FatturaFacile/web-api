// <copyright file="PricingResolveTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The price resolution endpoint: the tiers of the base price, the cascades, the rounding, the promotions and the margin verdict.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PricingResolveTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Resolve = "/api/v1/pricing/resolve";
    private const string Lists = "/api/v1/catalog/price-lists";

    [Fact]
    public async Task Resolve_WithoutAnyList_UsesTheCataloguePrice_AndTheMarginOfTheProduct()
    {
        var world = await factory.SeedCatalogWorldAsync("ResolveBasic");
        var product = await factory.AddProductAsync(world.Tenant, "RES-" + Guid.NewGuid().ToString("N")[..6], salePrice: 20m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Resolve, new { currency = "eur", date = "2026-06-15", lines = new[] { new { product_id = product, quantity = 2 } } });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var line = data.GetProperty("lines")[0];
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("EUR", "DEFAULT", "2026-06-15", "40.0000", "40.0000"), (data.GetProperty("currency").GetString(), data.GetProperty("channel").GetString(), data.GetProperty("date").GetString(), data.GetProperty("subtotal").GetString(), data.GetProperty("total").GetString()));
        Assert.Equal(("base_price", "20.0000", "20.0000", "40.0000", "2.0000", "OK"), (line.GetProperty("price_source").GetString(), line.GetProperty("base_price").GetString(), line.GetProperty("net_unit_price").GetString(), line.GetProperty("line_total").GetString(), line.GetProperty("quantity").GetString(), line.GetProperty("margin_status").GetString()));
        Assert.Equal("8.0000", line.GetProperty("cost").GetString());
        Assert.Equal("60.00", line.GetProperty("margin_percent").GetString());
        Assert.Equal("product", line.GetProperty("trace")[0].GetProperty("source").GetString());
        Assert.Equal(0, data.GetProperty("gifts").GetArrayLength());
        Assert.Equal(0, data.GetProperty("applied_promotions").GetArrayLength());
    }

    [Fact]
    public async Task Resolve_AppliesTheCustomerListTheSpecialPriceTheCascadeAndTheRounding()
    {
        var world = await factory.SeedCatalogWorldAsync("ResolveTiers");
        var product = await factory.AddProductAsync(world.Tenant, "TIER-" + Guid.NewGuid().ToString("N")[..6], salePrice: 50m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = (await client.CreateAsync(Lists, new { name = "Customer list", currency = "CHF", rounding_mode = "SWISS_005", channel = "B2B", items = new[] { new { product_id = product, price = 100, discount_cascade = "3.27" } } })).Id();
        var customer = await factory.AddContactAsync(world.Tenant, "List customer", configure: c => c.SetCommercialTerms(Guid.Parse(list), null));
        var special = await factory.AddContactAsync(world.Tenant, "Special customer");
        _ = await client.CreateAsync("/api/v1/pricing/special-prices", new { customer_id = special, product_id = product, currency = "CHF", fixed_price = 90, discount_cascade = "10" });

        using var viaList = await client.PostAsJsonAsync(Resolve, new { customer_id = customer, currency = "CHF", lines = new[] { new { product_id = product, quantity = 2 } } });
        using var viaSpecial = await client.PostAsJsonAsync(Resolve, new { customer_id = special, currency = "CHF", lines = new[] { new { product_id = product, quantity = 1, manual_discount_cascade = "10" } } });
        using var anonymous = await client.PostAsJsonAsync(Resolve, new { currency = "CHF", channel = "B2B", lines = new[] { new { product_id = product, quantity = 1 } } });

        var listed = (await viaList.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        var specialLine = (await viaSpecial.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        var channelLine = (await anonymous.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.Equal(("customer_price_list", "100.0000", "96.7500", "0.0200", "SWISS_005", "193.5000"), (listed.GetProperty("price_source").GetString(), listed.GetProperty("base_price").GetString(), listed.GetProperty("net_unit_price").GetString(), listed.GetProperty("rounding_delta").GetString(), listed.GetProperty("rounding_mode").GetString(), listed.GetProperty("line_total").GetString()));
        Assert.Equal(list, listed.GetProperty("price_list_id").GetString());
        Assert.Equal(("customer_special_price", "90.0000", "10", "10", "72.9000"), (specialLine.GetProperty("price_source").GetString(), specialLine.GetProperty("base_price").GetString(), specialLine.GetProperty("discount_cascade").GetString(), specialLine.GetProperty("manual_discount_cascade").GetString(), specialLine.GetProperty("net_unit_price").GetString()));
        Assert.Equal(("channel_price_list", list), (channelLine.GetProperty("price_source").GetString(), channelLine.GetProperty("price_list_id").GetString()));
        Assert.Equal(["customer_special_price", "discount_cascade", "manual_discount_cascade"], [.. specialLine.GetProperty("trace").EnumerateArray().Select(t => t.GetProperty("rule").GetString()!)]);
    }

    [Fact]
    public async Task Resolve_AppliesThePromotionsAndTheMarginGuardrail()
    {
        var world = await factory.SeedCatalogWorldAsync("ResolvePromotions");
        var product = await factory.AddProductAsync(world.Tenant, "PROM-" + Guid.NewGuid().ToString("N")[..6], salePrice: 10m);
        var gift = await factory.AddProductAsync(world.Tenant, "GIFT-" + Guid.NewGuid().ToString("N")[..6], salePrice: 8m, taxRate: 22m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 20, requires_approval_role = "sales_manager" });
        _ = await client.CreateAsync("/api/v1/pricing/promotions", new { code = "A-3X2", name = "3x2", type = "BUY_X_GET_Y", rules = new { buy_qty = 3, pay_qty = 2 }, is_stackable = true });
        _ = await client.CreateAsync("/api/v1/pricing/promotions", new { code = "B-TIER", name = "Cart", type = "CART_VALUE_TIER", rules = new { tiers = new[] { new { min_amount = 10, discount_percent = 10 } } }, is_stackable = true });
        _ = await client.CreateAsync("/api/v1/pricing/promotions", new { code = "C-GIFT", name = "Gift", type = "FREE_GIFT", rules = new { gift_product_id = gift, trigger_min_amount = 10, vat_treatment = "WITH_VAT_RECOURSE" }, is_stackable = true });

        using var response = await client.PostAsJsonAsync(Resolve, new { currency = "EUR", lines = new[] { new { product_id = product, quantity = 3 } } });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var line = data.GetProperty("lines")[0];
        Assert.Equal(["A-3X2", "B-TIER", "C-GIFT"], [.. data.GetProperty("applied_promotions").EnumerateArray().Select(p => p.GetProperty("code").GetString()!)]);
        Assert.Equal(("30.0000", "10.0000", "20.0000", "6.6666"), (line.GetProperty("line_total").GetString(), line.GetProperty("promotion_discount").GetString(), line.GetProperty("line_net_total").GetString(), line.GetProperty("effective_unit_price").GetString()));
        Assert.Equal(("20.0000", "2.0000", "18.0000"), (data.GetProperty("subtotal").GetString(), data.GetProperty("document_discount").GetString(), data.GetProperty("total").GetString()));
        var giftLine = Assert.Single(data.GetProperty("gifts").EnumerateArray());
        Assert.Equal((gift.ToString(), "8.0000", "1.7600", "WITH_VAT_RECOURSE", "C-GIFT"), (giftLine.GetProperty("product_id").GetString(), giftLine.GetProperty("gift_value").GetString(), giftLine.GetProperty("vat_recourse_amount").GetString(), giftLine.GetProperty("vat_treatment").GetString(), giftLine.GetProperty("promotion_code").GetString()));
        Assert.Equal(("8.0000", "BLOCKED", "20.00", "sales_manager"), (line.GetProperty("cost").GetString(), line.GetProperty("margin_status").GetString(), line.GetProperty("margin_threshold_percent").GetString(), line.GetProperty("requires_approval_role").GetString()));
        Assert.Equal("BLOCKED", data.GetProperty("margin").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Resolve_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ResolveInvalid");
        var foreign = await factory.AddProductAsync(world.Foreign, "FOREIGN-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Resolve, new { });
        using var header = await client.PostAsJsonAsync(Resolve, new { customer_id = Guid.CreateVersion7(), currency = "EURO", channel = "SHOP", lines = new[] { new { product_id = foreign, quantity = 0, manual_discount_cascade = "a+b" } } });
        using var types = await client.PostAsJsonAsync(Resolve, new { customer_id = "x", currency = 5, date = "tomorrow", lines = new[] { new { product_id = "y", quantity = "z" } } });
        using var notArray = await client.PostAsJsonAsync(Resolve, new { currency = "EUR", lines = "none" });
        using var noLines = await client.PostAsJsonAsync(Resolve, new { currency = "EUR", lines = Array.Empty<object>() });

        foreach (var response in new[] { empty, header, types, notArray, noLines })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        (await empty.ReadJsonAsync()).AssertErrors("currency", "lines");
        (await header.ReadJsonAsync()).AssertErrors("customer_id", "currency", "channel", "lines.0.product_id", "lines.0.quantity", "lines.0.manual_discount_cascade");
        (await types.ReadJsonAsync()).AssertErrors("customer_id", "currency", "date", "lines.0.product_id", "lines.0.quantity");
        Assert.True((await notArray.ReadJsonAsync()).HasError("lines"));
        Assert.True((await noLines.ReadJsonAsync()).HasError("lines"));
    }

    [Fact]
    public async Task Resolve_DoesNotSeeAnotherTenantsPrices()
    {
        var world = await factory.SeedCatalogWorldAsync("ResolveTenancy");
        var other = await factory.SeedCatalogWorldAsync("ResolveTenancyOther");
        var product = await factory.AddProductAsync(world.Tenant, "TEN-" + Guid.NewGuid().ToString("N")[..6], salePrice: 30m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        // The API refuses a list that names another company's product: the row is written directly
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new PriceList("Foreign", "EUR");
            foreign.AssignTenant(other.Tenant);
            foreign.SetDefault(isDefault: true);
            ctx.PriceLists.Add(foreign);
            ctx.PriceListItems.Add(new PriceListItem(foreign.Id, other.Tenant, product, 1m));
            return await ctx.SaveChangesAsync();
        });

        using var response = await client.PostAsJsonAsync(Resolve, new { currency = "EUR", lines = new[] { new { product_id = product, quantity = 1 } } });
        using var asOther = await otherClient.PostAsJsonAsync(Resolve, new { currency = "EUR", lines = new[] { new { product_id = product, quantity = 1 } } });

        var line = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.Equal(("base_price", "30.0000"), (line.GetProperty("price_source").GetString(), line.GetProperty("net_unit_price").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, asOther.StatusCode);
    }
}
