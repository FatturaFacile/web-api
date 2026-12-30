// <copyright file="ShopifyDriverBranchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Infrastructure.Ecommerce;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// The Shopify driver: order normalisation, stock levels, product publication, webhooks and the API root.
/// </summary>
public sealed class ShopifyDriverBranchTests
{
    private const string Orders = /*lang=json,strict*/ """
        {"orders":[
          {"id":1,"name":"#1001","currency":"chf","created_at":"2026-03-02T23:30:00+01:00","taxes_included":true,
           "financial_status":"paid","fulfillment_status":"fulfilled",
           "customer":{"id":55,"email":" Ada@Shop.TEST ","first_name":"Ada","last_name":"Lovelace","phone":"+41 1"},
           "billing_address":{"first_name":"B","last_name":"C","company":"Acme","phone":"+41 2","address1":"Main 1","address2":"Floor 2","zip":"8000","city":"Zurich","province_code":"ZH","province":"Zurich","country_code":"ch"},
           "line_items":[{"product_id":11,"variant_id":22,"sku":"S-1","name":"Widget","quantity":2,"price":"61.00",
             "discount_allocations":[{"amount":"20.00"},{"amount":"2.00"}],"tax_lines":[{"rate":0.22}]}],
           "shipping_lines":[{"title":"Post","price":"24.40","discounted_price":"12.20","tax_lines":[{"rate":0.22}]}]},
          {"id":2,"order_number":1002,"financial_status":"authorized","email":"order@shop.test","created_at":"soon",
           "customer":{"id":0},
           "billing_address":{"first_name":"Grace","last_name":"Hopper","phone":"+1 2","province":"Vaud"},
           "line_items":[{"product_id":null,"variant_id":0,"sku":"","name":"","title":"  Gift card  ","quantity":0,"price":"10.00"}],
           "shipping_lines":[{"title":"Courier","price":"8.00"}]},
          {"id":3,"financial_status":"paid","cancelled_at":"2026-03-03T00:00:00Z","contact_email":"contact@shop.test"},
          {"id":4,"financial_status":"refunded"},
          {"id":5,"financial_status":"voided","fulfillment_status":"fulfilled"},
          {"id":6}
        ]}
        """;

    [Fact]
    public async Task PullOrders_NormalisesTotalsCustomerAndStatuses()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, Orders);

        var orders = await Driver(stub).PullOrdersAsync(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), default);

        Assert.Contains("created_at_min=2026-03-01T00%3A00%3A00%2B00%3A00", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        Assert.Contains("limit=250", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        Assert.Equal(6, orders.Count);

        var first = orders[0];
        Assert.Equal(("1", "#1001", "paid+fulfilled", CanonicalOrderStatuses.Completed, "CHF"), (first.RemoteId, first.Number, first.Status, first.CanonicalStatus, first.Currency));
        Assert.Equal(new DateOnly(2026, 3, 2), first.Date);
        Assert.Equal(new RemoteCustomer("55", "ada@shop.test", "Ada", "Lovelace", "Acme", "+41 1", new RemoteAddress("Main 1 Floor 2", "8000", "Zurich", "ZH", "CH")), first.Customer);
        var goods = first.Lines[0];
        Assert.Equal(("11", "22", "S-1", "Widget"), (goods.RemoteProductId, goods.RemoteVariantId, goods.Sku, goods.Name));
        Assert.Equal((2m, 40.9836m, 22m), (goods.Quantity, goods.UnitPrice, goods.TaxRate));
        Assert.Equal((10m, 22m, "Post"), (first.Lines[1].UnitPrice, first.Lines[1].TaxRate, first.Lines[1].ShippingMethod));

        var second = orders[1];
        Assert.Equal(("1002", "authorized", CanonicalOrderStatuses.Processing, "EUR"), (second.Number, second.Status, second.CanonicalStatus, second.Currency));
        Assert.Equal(new DateOnly(2026, 5, 6), second.Date);
        Assert.Null(second.Customer.RemoteId);
        Assert.Equal(("order@shop.test", "Grace", "Hopper", "+1 2"), (second.Customer.Email, second.Customer.FirstName, second.Customer.LastName, second.Customer.Phone));
        Assert.Equal("Vaud", second.Customer.Address.State);
        var card = second.Lines[0];
        Assert.Null(card.RemoteProductId);
        Assert.Null(card.RemoteVariantId);
        Assert.Null(card.Sku);
        Assert.Equal(("Gift card", 0m, 0m), (card.Name, card.Quantity, card.UnitPrice));
        Assert.Equal((8m, 0m), (second.Lines[1].UnitPrice, second.Lines[1].TaxRate));

        Assert.Equal(("cancelled", CanonicalOrderStatuses.Cancelled), (orders[2].Status, orders[2].CanonicalStatus));
        Assert.Equal("contact@shop.test", orders[2].Customer.Email);
        Assert.Equal(("refunded", CanonicalOrderStatuses.Cancelled), (orders[3].Status, orders[3].CanonicalStatus));
        Assert.Equal(("voided+fulfilled", CanonicalOrderStatuses.Cancelled), (orders[4].Status, orders[4].CanonicalStatus));
        Assert.Equal(("6", "pending", CanonicalOrderStatuses.Pending), (orders[5].Number, orders[5].Status, orders[5].CanonicalStatus));
        Assert.Empty(orders[5].Lines);
    }

    [Fact]
    public async Task PullOrders_StopsAfterTheLargestNumberOfPages()
    {
        const string next = "<https://demo.myshopify.com/admin/api/2024-10/orders.json?page_info=n>; rel=\"next\"";
        var stub = new StubShopHandler();
        for (var page = 0; page < 21; page++)
        {
            _ = stub.Reply(HttpStatusCode.OK, /*lang=json,strict*/ "{\"orders\":[]}", ("Link", next));
        }

        var orders = await Driver(stub).PullOrdersAsync(null, default);

        Assert.Empty(orders);
        Assert.Equal(20, stub.Calls.Count);
        Assert.Equal("?page_info=n", stub.Calls[1].Uri!.Query);
    }

    [Fact]
    public async Task PullOrders_IgnoresALinkHeaderWithoutANextPage()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "{}", ("Link", "<https://demo.myshopify.com/x>; rel=\"previous\""));

        Assert.Empty(await Driver(stub).PullOrdersAsync(null, default));
        Assert.Single(stub.Calls);
    }

    [Fact]
    public async Task PushStock_SkipsUnknownItems_AndNeedsALocation()
    {
        var stub = new StubShopHandler();
        var driver = Driver(stub);

        var unknown = await driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.Product, "1", ShopFixtures.Extra()), 1m, default);
        var empty = await driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.Product, "1", ShopFixtures.Extra(("inventory_item_id", string.Empty))), 1m, default);
        var noLocation = await Assert.ThrowsAsync<EcommerceException>(() => driver.PushStockAsync(new StockTarget(EcommerceEntityTypes.Product, "1", ShopFixtures.Extra(("inventory_item_id", "9"))), 1m, default));

        Assert.False(unknown.Accepted);
        Assert.False(empty.Accepted);
        Assert.Equal(EcommerceException.MissingConfiguration, noLocation.Reason);
        Assert.Equal("settings.location_id", noLocation.Context["field"]);
        Assert.Empty(stub.Calls);
    }

    [Fact]
    public async Task PushStock_SetsTheLevelAtTheLocationOfTheChannel()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, "{}").Reply(HttpStatusCode.UnprocessableEntity, "{}");
        var driver = Driver(stub, ("location_id", "5"));
        var target = new StockTarget(EcommerceEntityTypes.Product, "1", ShopFixtures.Extra(("inventory_item_id", "9")));

        var outcome = await driver.PushStockAsync(target, 2.5m, default);
        var refused = await Assert.ThrowsAsync<EcommerceException>(() => driver.PushStockAsync(target, 2m, default));

        Assert.True(outcome.Accepted);
        Assert.EndsWith("/inventory_levels/set.json", stub.Calls[0].Uri!.AbsolutePath, StringComparison.Ordinal);
        var body = JsonNode.Parse(stub.Calls[0].Body)!;
        Assert.Equal((5L, 9L, 3), (body["location_id"]!.GetValue<long>(), body["inventory_item_id"]!.GetValue<long>(), body["available"]!.GetValue<int>()));
        Assert.Equal(EcommerceException.HttpError, refused.Reason);
        Assert.Equal(422, refused.Context["status"]);
    }

    [Fact]
    public async Task PushProducts_PublishesVariantsWithOptionsAndStock()
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ """{"product":{"id":900,"variants":[{"id":1,"sku":"V-1","inventory_item_id":11},{"id":2,"sku":"V-2","inventory_item_id":12}]}}""")
            .Reply(HttpStatusCode.OK, "{}")
            .Reply(HttpStatusCode.OK, "{}");
        var product = ShopFixtures.Product(
            "P",
            10m,
            0m,
            ShopFixtures.Variant("V-1", 11m, 3m, ("Size", "S"), ("Color", "Red")),
            ShopFixtures.Variant("V-2", 12.5m, 4m, ("Size", "M")),
            ShopFixtures.Variant("V-3", 13m, 5m, ("Size", "L"), ("Color", "Blue")));

        var result = Assert.Single(await Driver(stub, ("location_id", "5")).PushProductsAsync([product], default));

        Assert.Equal((product.LocalId, "900"), (result.LocalId, result.RemoteId));
        Assert.Empty(result.Extra);
        Assert.Equal(["1", "2", string.Empty], result.Variants.Select(v => v.RemoteId));
        Assert.Equal(["11", "12", null], result.Variants.Select(v => v.Extra["inventory_item_id"]));
        Assert.All(result.Variants, v => Assert.Equal("900", v.Extra["parent_remote_id"]));
        Assert.Equal(3, stub.Calls.Count);
        var sent = JsonNode.Parse(stub.Calls[0].Body)!["product"]!;
        Assert.Equal(["Size", "Color"], sent["options"]!.AsArray().Select(o => o!["name"]!.GetValue<string>()));
        Assert.Equal("Red", sent["variants"]![0]!["option2"]!.GetValue<string>());
        Assert.Equal(string.Empty, sent["variants"]![1]!["option2"]!.GetValue<string>());
        Assert.Equal("12.50", sent["variants"]![1]!["price"]!.GetValue<string>());
    }

    [Fact]
    public async Task PushProducts_PublishesSimpleProducts_WithAndWithoutRemoteIds()
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ """{"product":{"id":901,"variants":[{"id":7,"sku":"A","inventory_item_id":70}]}}""")
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ """{"product":{"id":902,"variants":[{"sku":"B"}]}}""")
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ """{"product":[]}""");

        var results = await Driver(stub).PushProductsAsync(
            [ShopFixtures.Product("A", 1m, 2m), ShopFixtures.Product("B", 1m, 2m), ShopFixtures.Product("C", 1m, 2m)],
            default);

        Assert.Equal(["901", "902", string.Empty], results.Select(r => r.RemoteId));
        Assert.Equal(("7", "70"), (results[0].Extra["variant_id"], results[0].Extra["inventory_item_id"]));
        Assert.Null(results[1].Extra["variant_id"]);
        Assert.Null(results[1].Extra["inventory_item_id"]);
        Assert.Null(results[2].Extra["variant_id"]);
        Assert.All(results, r => Assert.Empty(r.Variants));
        Assert.Equal(3, stub.Calls.Count);
        Assert.Null(JsonNode.Parse(stub.Calls[0].Body)!["product"]!["options"]);
    }

    [Fact]
    public async Task HandleWebhook_ReadsOnlyOrdersThatCarryAnId()
    {
        var driver = Driver(new StubShopHandler());

        var order = await driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ """{"id":42}""", ("x-shopify-topic", "orders/create")), default);
        var withoutId = await driver.HandleWebhookAsync(ShopFixtures.Call("{}", ("X-Shopify-Topic", "orders/create")), default);
        var notJson = await driver.HandleWebhookAsync(ShopFixtures.Call("<xml/>", ("X-Shopify-Topic", "orders/create")), default);
        var noTopic = await driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ """{"id":42}"""), default);

        Assert.Equal("42", Assert.Single(order).RemoteId);
        Assert.Empty(withoutId);
        Assert.Empty(notJson);
        Assert.Empty(noTopic);
    }

    [Fact]
    public void Deliveries_AreIdentifiedAndTimedFromTheirHeaders()
    {
        var driver = Driver(new StubShopHandler());

        Assert.Null(driver.WebhookDeliveryId(ShopFixtures.Call("{}")));
        Assert.Equal(200, driver.WebhookDeliveryId(ShopFixtures.Call("{}", ("X-Shopify-Webhook-Id", new string('w', 250))))!.Length);
        Assert.Null(driver.WebhookTriggeredAt(ShopFixtures.Call("{}", ("X-Shopify-Triggered-At", "yesterday"))));
        Assert.False(driver.VerifyWebhookSignature(ShopFixtures.Call("{}")));
        Assert.False(driver.VerifyWebhookSignature(ShopFixtures.Call("{}", ("X-Shopify-Hmac-Sha256", string.Empty))));
    }

    [Fact]
    public async Task ApiRoot_PrefersTheApiUrlAndRefusesDomainsThatAreNotBareHosts()
    {
        var direct = new StubShopHandler().Reply(HttpStatusCode.OK, "{}");
        var credentials = ShopFixtures.Credentials();
        credentials["shop_domain"] = "evil.test/path";
        var unsafeDomain = new ShopifyDriver(new HttpClient(new StubShopHandler()), ShopFixtures.Context(EcommerceDrivers.Shopify, apiUrl: null, credentials), TimeProvider.System);
        var noToken = new ShopifyDriver(new HttpClient(new StubShopHandler()), ShopFixtures.Context(EcommerceDrivers.Shopify, "https://shop.test/", new Dictionary<string, string>(StringComparer.Ordinal)), TimeProvider.System);

        Assert.True(await new ShopifyDriver(new HttpClient(direct), ShopFixtures.Context(EcommerceDrivers.Shopify, "https://shop.test/"), TimeProvider.System).TestConnectionAsync(default));
        var refused = await Assert.ThrowsAsync<EcommerceException>(() => unsafeDomain.TestConnectionAsync(default));

        Assert.Equal("https://shop.test/admin/api/2024-10/shop.json", direct.Calls[0].Uri!.ToString());
        Assert.Equal(EcommerceException.InvalidUrl, refused.Reason);
        Assert.False(await noToken.TestConnectionAsync(default));
    }

    private static ShopifyDriver Driver(StubShopHandler stub, params (string Name, string Value)[] settings) =>
        new(new HttpClient(stub), ShopFixtures.Context(EcommerceDrivers.Shopify, apiUrl: null, credentials: null, settings), new FixedTimeProvider(ShopFixtures.Now));
}
