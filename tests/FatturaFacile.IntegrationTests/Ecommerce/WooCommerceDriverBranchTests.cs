// <copyright file="WooCommerceDriverBranchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Infrastructure.Ecommerce;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// The WooCommerce driver: product publication, order statuses and fallbacks, page limit and webhooks.
/// </summary>
public sealed class WooCommerceDriverBranchTests
{
    private const string Orders = /*lang=json,strict*/ """
        [
          {"id":1,"status":"completed","date_created":"2026-02-03T08:00:00","customer_id":0,
           "line_items":[{"variation_id":5,"name":"Free","quantity":0,"total":"0"},{"product_id":2,"sku":"","quantity":3,"total":"10.00","total_tax":"0"}]},
          {"id":2,"status":"cancelled","number":"A-2","currency":"chf"},
          {"id":3,"status":"refunded"},
          {"id":4,"status":"failed"},
          {"id":5,"status":"on-hold"},
          {"id":6}
        ]
        """;

    [Fact]
    public async Task PullOrders_AppliesTheFallbacksOfMissingValues()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, Orders);

        var orders = await Driver(stub).PullOrdersAsync(null, default);

        Assert.DoesNotContain("after=", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        var first = orders[0];
        Assert.Equal(("1", CanonicalOrderStatuses.Completed, "EUR"), (first.Number, first.CanonicalStatus, first.Currency));
        Assert.Equal(new DateOnly(2026, 2, 3), first.Date);
        Assert.Null(first.Customer.RemoteId);
        Assert.Equal((null, "5", 0m), (first.Lines[0].RemoteProductId, first.Lines[0].RemoteVariantId, first.Lines[0].UnitPrice));
        Assert.Equal(("2", null, null), (first.Lines[1].RemoteProductId, first.Lines[1].RemoteVariantId, first.Lines[1].Sku));
        Assert.Equal((3.3333m, 0m), (first.Lines[1].UnitPrice, first.Lines[1].TaxRate));
        Assert.Equal(("A-2", "CHF", CanonicalOrderStatuses.Cancelled), (orders[1].Number, orders[1].Currency, orders[1].CanonicalStatus));
        Assert.Equal(CanonicalOrderStatuses.Cancelled, orders[2].CanonicalStatus);
        Assert.Equal(CanonicalOrderStatuses.Cancelled, orders[3].CanonicalStatus);
        Assert.Equal(CanonicalOrderStatuses.Pending, orders[4].CanonicalStatus);
        Assert.Equal(("pending", CanonicalOrderStatuses.Pending), (orders[5].Status, orders[5].CanonicalStatus));
        Assert.Equal(new DateOnly(2026, 5, 6), orders[5].Date);
    }

    [Fact]
    public async Task PullOrders_StopsAfterTheLargestNumberOfPages()
    {
        var page = "[" + string.Join(',', Enumerable.Repeat(/*lang=json,strict*/ "{\"id\":1}", 100)) + "]";
        var stub = new StubShopHandler();
        for (var index = 0; index < 21; index++)
        {
            _ = stub.Reply(HttpStatusCode.OK, page);
        }

        var orders = await Driver(stub).PullOrdersAsync(null, default);

        Assert.Equal(2000, orders.Count);
        Assert.Equal(20, stub.Calls.Count);
    }

    [Fact]
    public async Task PushProducts_PublishesASimpleProductWithItsStock()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.Created, /*lang=json,strict*/ "{\"id\":33}");
        var product = ShopFixtures.Product("P-1", 9.5m, 4.4m);

        var result = Assert.Single(await Driver(stub).PushProductsAsync([product], default));

        Assert.Equal((product.LocalId, "33"), (result.LocalId, result.RemoteId));
        Assert.Empty(result.Variants);
        var sent = JsonNode.Parse(stub.Calls[0].Body)!;
        Assert.Equal(("simple", "9.50", 4), (sent["type"]!.GetValue<string>(), sent["regular_price"]!.GetValue<string>(), sent["stock_quantity"]!.GetValue<int>()));
        Assert.True(sent["manage_stock"]!.GetValue<bool>());
        Assert.Null(sent["attributes"]);
    }

    [Fact]
    public async Task PushProducts_PublishesAVariableProductAndItsVariations()
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ "{\"id\":44}")
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ "{\"id\":45}")
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ "{\"id\":46}")
            .Reply(HttpStatusCode.Created, /*lang=json,strict*/ "{\"id\":47}");
        var product = ShopFixtures.Product(
            "P-2",
            10m,
            0m,
            ShopFixtures.Variant("V-1", 11m, 1m, ("Size", "S"), ("Color", "Red")),
            ShopFixtures.Variant("V-2", 11m, -1m, ("Size", "S"), ("Color", "Blue")),
            ShopFixtures.Variant("V-3", 12m, 2m, ("Size", "M")));

        var result = Assert.Single(await Driver(stub).PushProductsAsync([product], default));

        Assert.Equal("44", result.RemoteId);
        Assert.Equal(["45", "46", "47"], result.Variants.Select(v => v.RemoteId));
        Assert.All(result.Variants, v => Assert.Equal("44", v.Extra["parent_remote_id"]));
        var parent = JsonNode.Parse(stub.Calls[0].Body)!;
        Assert.Equal("variable", parent["type"]!.GetValue<string>());
        Assert.Null(parent["stock_quantity"]);
        var attributes = parent["attributes"]!.AsArray();
        Assert.Equal(["Size", "Color"], attributes.Select(a => a!["name"]!.GetValue<string>()));
        Assert.Equal(["S", "M"], attributes[0]!["options"]!.AsArray().Select(o => o!.GetValue<string>()));
        Assert.Equal(["Red", "Blue"], attributes[1]!["options"]!.AsArray().Select(o => o!.GetValue<string>()));
        Assert.EndsWith("/products/44/variations", stub.Calls[2].Uri!.AbsolutePath, StringComparison.Ordinal);
        var variation = JsonNode.Parse(stub.Calls[2].Body)!;
        Assert.Equal(0, variation["stock_quantity"]!.GetValue<int>());
        Assert.Equal("Blue", variation["attributes"]![1]!["option"]!.GetValue<string>());
    }

    [Fact]
    public async Task HandleWebhook_ReadsOnlyOrderTopicsWithAnId()
    {
        var driver = Driver(new StubShopHandler());

        var noTopic = await driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ "{\"id\":1}"), default);
        var otherTopic = await driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ "{\"id\":1}", ("X-WC-Webhook-Topic", "product.created")), default);
        var noId = await driver.HandleWebhookAsync(ShopFixtures.Call("[]", ("X-WC-Webhook-Topic", "order.updated")), default);
        var notJson = await driver.HandleWebhookAsync(ShopFixtures.Call("webhook_id=1", ("X-WC-Webhook-Topic", "order.updated")), default);

        Assert.Empty(noTopic);
        Assert.Empty(otherTopic);
        Assert.Empty(noId);
        Assert.Empty(notJson);
        Assert.Null(driver.WebhookDeliveryId(ShopFixtures.Call("{}")));
    }

    private static WooCommerceDriver Driver(StubShopHandler stub) =>
        new(new HttpClient(stub), ShopFixtures.Context(EcommerceDrivers.WooCommerce, "https://shop.test/"), new FixedTimeProvider(ShopFixtures.Now));
}
