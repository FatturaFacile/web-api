// <copyright file="ShopDriverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Infrastructure.Ecommerce;

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// The three shop drivers against a scripted HTTP handler: connection test, order reading, stock, webhooks and failures.
/// </summary>
public sealed class ShopDriverTests
{
    private const string Secret = "0123456789abcdef0123456789abcdef";

    private const string WooOrder = /*lang=json,strict*/ """{"id":501,"number":"501","status":"processing","currency":"eur","date_created_gmt":"2026-03-02T10:00:00", "customer_id":7, "billing":{"email":"Buyer@Shop.TEST","first_name":"Ada","last_name":"Lovelace","company":"","phone":"+39 02 1","address_1":"Via Roma 1","address_2":"","postcode":"20100","city":"Milano","state":"MI","country":"IT"}, "line_items":[{"product_id":11,"variation_id":0,"name":"Widget","sku":"W-1","quantity":2,"total":"100.00","total_tax":"22.00"}], "shipping_lines":[{"method_title":"Flat rate","total":"5.00","total_tax":"1.10"}]}""";

    [Fact]
    public async Task WooCommerce_TestsTheConnectionWithBasicAuthentication()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "[]").Reply(HttpStatusCode.Unauthorized, "{}").Fail();
        var driver = Woo(stub);

        Assert.True(await driver.TestConnectionAsync(default));
        Assert.False(await driver.TestConnectionAsync(default));
        Assert.False(await driver.TestConnectionAsync(default));
        var call = stub.Calls[0];
        Assert.Equal("https://shop.test/wp-json/wc/v3/products?per_page=1", call.Uri!.ToString());
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("ck:cs")), call.Authorization);
    }

    [Fact]
    public async Task WooCommerce_PullsAndNormalisesOrders()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, $"[{WooOrder}]");

        var orders = await Woo(stub).PullOrdersAsync(since: null, default);

        var order = Assert.Single(orders);
        Assert.Equal(("501", "501", "processing", CanonicalOrderStatuses.Processing), (order.RemoteId, order.Number, order.Status, order.CanonicalStatus));
        Assert.Equal("EUR", order.Currency);
        Assert.Equal(new DateOnly(2026, 3, 2), order.Date);
        Assert.Equal("buyer@shop.test", order.Customer.Email);
        Assert.Equal("Milano", order.Customer.Address.City);
        Assert.Equal(2, order.Lines.Count);
        var line = order.Lines[0];
        Assert.Equal(("11", "W-1", 2m, 50m, 22m), (line.RemoteProductId, line.Sku, line.Quantity, line.UnitPrice, line.TaxRate));
        Assert.Equal("Flat rate", order.Lines[1].ShippingMethod);
        Assert.Equal(22m, order.Lines[1].TaxRate);
    }

    [Fact]
    public async Task WooCommerce_PagesUntilAShortPage_AndFiltersBySince()
    {
        var full = "[" + string.Join(',', Enumerable.Range(1, 100).Select(i => WooOrder.Replace("\"id\":501", $"\"id\":{i.ToString(CultureInfo.InvariantCulture)}", StringComparison.Ordinal))) + "]";
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, full).Reply(HttpStatusCode.OK, "[]");

        var orders = await Woo(stub).PullOrdersAsync(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), default);

        Assert.Equal(100, orders.Count);
        Assert.Equal(2, stub.Calls.Count);
        Assert.Contains("after=2026-03-01T00%3A00%3A00%2B00%3A00", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        Assert.Contains("page=2", stub.Calls[1].Uri!.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task WooCommerce_ReportsShopFailures()
    {
        var error = await Assert.ThrowsAsync<EcommerceException>(() => Woo(new StubShopHandler().Reply(HttpStatusCode.InternalServerError, "{}")).PullOrdersAsync(null, default));
        var garbage = await Assert.ThrowsAsync<EcommerceException>(() => Woo(new StubShopHandler().Reply(HttpStatusCode.OK, "<html>")).PullOrdersAsync(null, default));
        var down = await Assert.ThrowsAsync<EcommerceException>(() => Woo(new StubShopHandler().Fail()).PullOrdersAsync(null, default));

        Assert.Equal(EcommerceException.HttpError, error.Reason);
        Assert.Equal(EcommerceException.InvalidResponse, garbage.Reason);
        Assert.Equal(EcommerceException.ConnectionFailed, down.Reason);
    }

    [Fact]
    public async Task WooCommerce_PushesStockOfProductsAndVariations()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "{}").Reply(HttpStatusCode.OK, "{}");
        var driver = Woo(stub);

        var simple = await driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.Product, "11", new Dictionary<string, string?>(StringComparer.Ordinal)), 3.6m, default);
        var variant = await driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.ProductVariant, "12", new Dictionary<string, string?>(StringComparer.Ordinal) { ["parent_remote_id"] = "11" }), -2m, default);

        Assert.True(simple.Accepted && variant.Accepted);
        Assert.Equal(HttpMethod.Put, stub.Calls[0].Method);
        Assert.EndsWith("/products/11", stub.Calls[0].Uri!.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains("\"stock_quantity\":4", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.EndsWith("/products/11/variations/12", stub.Calls[1].Uri!.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains("\"stock_quantity\":0", stub.Calls[1].Body, StringComparison.Ordinal);
        var orphan = await Assert.ThrowsAsync<EcommerceException>(() => driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.ProductVariant, "12", new Dictionary<string, string?>(StringComparer.Ordinal)), 1m, default));
        Assert.Equal(EcommerceException.MissingConfiguration, orphan.Reason);
    }

    [Fact]
    public async Task WooCommerce_VerifiesAndReadsWebhooks()
    {
        var driver = Woo(new StubShopHandler());
        var signature = Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(WooOrder)));

        var signed = Call(WooOrder, ("X-WC-Webhook-Signature", signature), ("X-WC-Webhook-Topic", "order.created"), ("X-WC-Webhook-Delivery-ID", "delivery-9"));
        var forged = Call(WooOrder, ("X-WC-Webhook-Signature", "AAAA"));
        var unsigned = Call(WooOrder);
        var ping = Call(/*lang=json,strict*/ "{\"webhook_id\":5}", ("X-WC-Webhook-Topic", "action.woocommerce_ping"));

        Assert.True(driver.VerifyWebhookSignature(signed));
        Assert.False(driver.VerifyWebhookSignature(forged));
        Assert.False(driver.VerifyWebhookSignature(unsigned));
        Assert.Equal("delivery-9", driver.WebhookDeliveryId(signed));
        Assert.Null(driver.WebhookTriggeredAt(signed));
        Assert.Equal("501", Assert.Single(await driver.HandleWebhookAsync(signed, default)).RemoteId);
        Assert.Empty(await driver.HandleWebhookAsync(ping, default));
        Assert.False(Woo(new StubShopHandler(), secret: null).VerifyWebhookSignature(signed));
    }

    [Fact]
    public async Task Shopify_TestsTheConnectionAndReadsOrders()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, /*lang=json,strict*/ "{\"shop\":{}}").Reply(HttpStatusCode.OK, /*lang=json,strict*/ "{\"orders\":[]}");
        var driver = Shopify(stub);

        Assert.True(await driver.TestConnectionAsync(default));
        Assert.Empty(await driver.PullOrdersAsync(null, default));
        Assert.Equal("https://demo.myshopify.com/admin/api/2025-01/shop.json", stub.Calls[0].Uri!.ToString());
        Assert.Equal("token", stub.Calls[0].Request.Headers.GetValues("X-Shopify-Access-Token").Single());
        Assert.Contains("status=any", stub.Calls[1].Uri!.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Shopify_FollowsTheNextPageLink()
    {
        const string next = "<https://demo.myshopify.com/admin/api/2025-01/orders.json?page_info=abc>; rel=\"next\"";
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ "{\"orders\":[]}", ("Link", next))
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ "{\"orders\":[]}");

        _ = await Shopify(stub).PullOrdersAsync(null, default);

        Assert.Equal(2, stub.Calls.Count);
        Assert.Contains("page_info=abc", stub.Calls[1].Uri!.Query, StringComparison.Ordinal);
    }

    [Fact]
    public void Shopify_VerifiesTheHmacOfTheDelivery()
    {
        var driver = Shopify(new StubShopHandler());
        const string body = /*lang=json,strict*/ "{\"id\":1}";
        var signature = Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(body)));

        var signed = Call(body, ("X-Shopify-Hmac-Sha256", signature), ("X-Shopify-Webhook-Id", "wh-1"), ("X-Shopify-Triggered-At", "2026-03-01T10:00:00Z"));

        Assert.True(driver.VerifyWebhookSignature(signed));
        Assert.False(driver.VerifyWebhookSignature(Call(body, ("X-Shopify-Hmac-Sha256", "nope"))));
        Assert.Equal("wh-1", driver.WebhookDeliveryId(signed));
        Assert.Equal(new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc), driver.WebhookTriggeredAt(signed)?.ToUniversalTime());
        Assert.Null(driver.WebhookTriggeredAt(Call(body)));
    }

    [Fact]
    public async Task Shopify_IgnoresTopicsThatAreNotOrders()
    {
        var driver = Shopify(new StubShopHandler());

        var orders = await driver.HandleWebhookAsync(Call(/*lang=json,strict*/ "{\"id\":1}", ("X-Shopify-Topic", "products/update")), default);

        Assert.Empty(orders);
    }

    [Fact]
    public async Task PrestaShop_TestsTheConnectionWithTheKeyAsUserName()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "{}").Reply(HttpStatusCode.Forbidden, "{}");
        var driver = Presta(stub);

        Assert.True(await driver.TestConnectionAsync(default));
        Assert.False(await driver.TestConnectionAsync(default));
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("key:")), stub.Calls[0].Authorization);
        Assert.Equal("https://shop.test/api?output_format=JSON", stub.Calls[0].Uri!.ToString());
    }

    [Fact]
    public async Task PrestaShop_ReadsAnOrderWithItsCustomerAddressAndCurrency()
    {
        const string order = /*lang=json,strict*/ """{"orders":[{"id":9,"reference":"ABCD","current_state":"2","date_add":"2026-03-04 09:00:00","id_customer":3,"id_address_invoice":4,"id_currency":1, "total_shipping_tax_excl":"5.000000","total_shipping_tax_incl":"6.100000", "associations":{"order_rows":[{"product_id":"11","product_attribute_id":"0","product_reference":"P-1","product_name":"Widget","product_quantity":"2","unit_price_tax_excl":"50.000000","unit_price_tax_incl":"61.000000"}]}}]} """;
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.OK, order)
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"customer":{"id":3,"email":"Cust@Shop.test","firstname":"Ada","lastname":"L"}}""")
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"address":{"id_country":10,"address1":"Rue 1","address2":"","postcode":"1000","city":"Lausanne","phone":"021"}}""")
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"country":{"iso_code":"ch"}}""")
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"currency":{"iso_code":"chf"}}""");

        var orders = await Presta(stub).PullOrdersAsync(null, default);

        var remote = Assert.Single(orders);
        Assert.Equal(("9", "ABCD", "2", CanonicalOrderStatuses.Processing, "CHF"), (remote.RemoteId, remote.Number, remote.Status, remote.CanonicalStatus, remote.Currency));
        Assert.Equal("cust@shop.test", remote.Customer.Email);
        Assert.Equal(("Lausanne", "CH"), (remote.Customer.Address.City, remote.Customer.Address.Country));
        Assert.Equal(2, remote.Lines.Count);
        Assert.Equal((2m, 50m, 22m), (remote.Lines[0].Quantity, remote.Lines[0].UnitPrice, remote.Lines[0].TaxRate));
        Assert.NotNull(remote.Lines[1].ShippingMethod);
    }

    [Fact]
    public async Task PrestaShop_LooksUpAndUpdatesTheStockRecord()
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"stock_availables":[{"id":77}]}""")
            .Reply(HttpStatusCode.OK, "<prestashop/>");
        var target = new StockTarget(EcommerceEntityTypes.Product, "11", new Dictionary<string, string?>(StringComparer.Ordinal));

        var outcome = await Presta(stub).PushStockAsync(target, 5m, default);

        Assert.True(outcome.Accepted);
        Assert.Equal("77", outcome.LearnedExtra["stock_available_id"]);
        Assert.Equal(HttpMethod.Put, stub.Calls[1].Method);
        Assert.EndsWith("/api/stock_availables/77", stub.Calls[1].Uri!.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains("<quantity>5</quantity>", stub.Calls[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PrestaShop_ReusesAKnownStockRecord_AndFailsWhenNoneExists()
    {
        var known = new StubShopHandler().Reply(HttpStatusCode.OK, "<prestashop/>");
        var target = new StockTarget(EcommerceEntityTypes.Product, "11", new Dictionary<string, string?>(StringComparer.Ordinal) { ["stock_available_id"] = "77", ["product_id"] = "11" });

        var outcome = await Presta(known).PushStockAsync(target, 1m, default);
        var missing = await Assert.ThrowsAsync<EcommerceException>(() => Presta(new StubShopHandler().Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"stock_availables":[]}""")).PushStockAsync(
            new StockTarget(EcommerceEntityTypes.Product, "11", new Dictionary<string, string?>(StringComparer.Ordinal)), 1m, default));

        Assert.Empty(outcome.LearnedExtra);
        Assert.Single(known.Calls);
        Assert.Equal(EcommerceException.InvalidResponse, missing.Reason);
    }

    [Fact]
    public async Task PrestaShop_VerifiesTheHexSignature_AndReadsTheAnnouncedOrder()
    {
        const string body = /*lang=json,strict*/ """{"event":"order.created","id_order":9}""";
        var signature = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(body)));
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"order":{"id":9,"reference":"R","current_state":"4","date_add":"2026-03-04 09:00:00","id_customer":0,"id_address_invoice":0,"id_currency":0,"associations":{"order_rows":[]}}}""");
        var driver = Presta(stub);

        var signed = Call(body, ("X-Presta-Signature", signature));
        var ignored = Call(/*lang=json,strict*/ """{"event":"cart.updated","id_order":9}""");

        Assert.True(driver.VerifyWebhookSignature(signed));
        Assert.False(driver.VerifyWebhookSignature(Call(body, ("X-Presta-Signature", "00"))));
        var order = Assert.Single(await driver.HandleWebhookAsync(signed, default));
        Assert.Equal(CanonicalOrderStatuses.Completed, order.CanonicalStatus);
        Assert.Empty(await driver.HandleWebhookAsync(ignored, default));
    }

    [Fact]
    public async Task ApiRoots_RequireTheirSettings()
    {
        var woo = new WooCommerceDriver(new HttpClient(new StubShopHandler()), Context(EcommerceDrivers.WooCommerce, apiUrl: null, new Dictionary<string, string>(StringComparer.Ordinal)), TimeProvider.System);

        var error = await Assert.ThrowsAsync<EcommerceException>(() => woo.TestConnectionAsync(default));

        Assert.Equal(EcommerceException.MissingConfiguration, error.Reason);
    }

    [Fact]
    public void Factory_CreatesTheDriverOfThePlatform()
    {
        var clients = new SingleClientFactory();
        var factory = new EcommerceDriverFactory(clients, TimeProvider.System);

        Assert.IsType<WooCommerceDriver>(factory.Create(Context(EcommerceDrivers.WooCommerce, "https://shop.test", Credentials())));
        Assert.IsType<ShopifyDriver>(factory.Create(Context(EcommerceDrivers.Shopify, "https://shop.test", Credentials())));
        Assert.IsType<PrestaShopDriver>(factory.Create(Context(EcommerceDrivers.PrestaShop, "https://shop.test", Credentials())));
        var unknown = Assert.Throws<EcommerceException>(() => factory.Create(Context("magento", "https://shop.test", Credentials())));
        Assert.Equal(EcommerceException.UnsupportedDriver, unknown.Reason);
    }

    private static Dictionary<string, string> Credentials() => new(StringComparer.Ordinal)
    {
        ["consumer_key"] = "ck",
        ["consumer_secret"] = "cs",
        ["access_token"] = "token",
        ["shop_domain"] = "demo.myshopify.com",
        ["api_key"] = "key",
    };

    private static EcommerceChannelContext Context(string driver, string? apiUrl, IReadOnlyDictionary<string, string> credentials, string? secret = Secret) =>
        new(Guid.NewGuid(), driver, apiUrl, credentials, new Dictionary<string, JsonElement>(StringComparer.Ordinal), secret);

    private static EcommerceWebhookCall Call(string body, params (string Name, string Value)[] headers) =>
        new(Encoding.UTF8.GetBytes(body), headers.ToDictionary(h => h.Name, h => h.Value, StringComparer.Ordinal));

    private static WooCommerceDriver Woo(StubShopHandler stub, string? secret = Secret) =>
        new(new HttpClient(stub), Context(EcommerceDrivers.WooCommerce, "https://shop.test", Credentials(), secret), TimeProvider.System);

    private static ShopifyDriver Shopify(StubShopHandler stub) =>
        new(new HttpClient(stub), Context(EcommerceDrivers.Shopify, apiUrl: null, Credentials()) with { Settings = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["api_version"] = JsonSerializer.SerializeToElement("2025-01") } }, TimeProvider.System);

    private static PrestaShopDriver Presta(StubShopHandler stub) =>
        new(new HttpClient(stub), Context(EcommerceDrivers.PrestaShop, "https://shop.test", Credentials()), TimeProvider.System);

    private sealed class SingleClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(new StubShopHandler());
    }
}
