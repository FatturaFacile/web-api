// <copyright file="PrestaShopDriverBranchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Infrastructure.Ecommerce;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// The PrestaShop driver: paging, order fallbacks, product and combination publication, stock records and failures.
/// </summary>
public sealed class PrestaShopDriverBranchTests
{
    private const string StockRecord = /*lang=json,strict*/ """{"stock_availables":[{"id":70}]}""";

    [Fact]
    public async Task PullOrders_FiltersBySinceAndAppliesTheFallbacksOfMissingValues()
    {
        const string orders = /*lang=json,strict*/ """
            {"orders":[
              {"id":1,"current_state":"5","id_customer":3,"id_address_invoice":4,
               "total_shipping_tax_excl":"4.00",
               "associations":{"order_rows":[{"product_attribute_id":"8","product_quantity":"1","unit_price_tax_excl":"0","unit_price_tax_incl":"0"}]}},
              {"id":2,"current_state":"6","id_customer":3,"id_address_invoice":4,"total_shipping_tax_excl":"0"},
              {"id":3}
            ]}
            """;
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.OK, orders)
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"customer":{"email":"","company":"Customer Co"}}""")
            .Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"address":{"firstname":"Addr","lastname":"Name","phone_mobile":"079","address1":"A","address2":"B"}}""");

        var remote = await Driver(stub, ("currency", "chf")).PullOrdersAsync(new DateTime(2026, 3, 1, 10, 20, 30, DateTimeKind.Utc), default);

        // The customer and the address are read once and reused for the second order.
        Assert.Equal(3, stub.Calls.Count);
        Assert.Contains("date=1", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        Assert.Contains("10%3A20%3A30", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        var first = remote[0];
        Assert.Equal(("1", CanonicalOrderStatuses.Completed, "CHF"), (first.Number, first.CanonicalStatus, first.Currency));
        Assert.Equal(new DateOnly(2026, 5, 6), first.Date);
        Assert.Null(first.Customer.RemoteId);
        Assert.Equal(("Addr", "Name", "Customer Co", "079"), (first.Customer.FirstName, first.Customer.LastName, first.Customer.Company, first.Customer.Phone));
        Assert.Equal("A B", first.Customer.Address.Street);
        Assert.Equal((null, "8", null), (first.Lines[0].RemoteProductId, first.Lines[0].RemoteVariantId, first.Lines[0].Sku));
        Assert.Equal((4m, 0m), (first.Lines[1].UnitPrice, first.Lines[1].TaxRate));
        Assert.Equal(CanonicalOrderStatuses.Cancelled, remote[1].CanonicalStatus);
        Assert.Empty(remote[1].Lines);
        Assert.Equal(("1", CanonicalOrderStatuses.Pending), (remote[2].Status, remote[2].CanonicalStatus));
    }

    [Fact]
    public async Task PullOrders_PagesUntilTheLargestNumberOfPages()
    {
        var page = "{\"orders\":[" + string.Join(',', Enumerable.Repeat(/*lang=json,strict*/ "{\"id\":1}", 100)) + "]}";
        var stub = new StubShopHandler();
        for (var index = 0; index < 21; index++)
        {
            _ = stub.Reply(HttpStatusCode.OK, page);
        }

        var orders = await Driver(stub).PullOrdersAsync(null, default);

        Assert.Equal(2000, orders.Count);
        Assert.Equal(20, stub.Calls.Count);
        Assert.Contains("limit=1900%2C100", stub.Calls[19].Uri!.Query, StringComparison.Ordinal);
        Assert.Equal("EUR", orders[0].Currency);
    }

    [Fact]
    public async Task PushStock_AddressesACombinationThroughItsParent()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.OK, StockRecord).Reply(HttpStatusCode.OK, "<prestashop/>");
        var target = new StockTarget(EcommerceEntityTypes.ProductVariant, "12", ShopFixtures.Extra(("parent_remote_id", "11"), ("stock_available_id", "none")));

        var outcome = await Driver(stub).PushStockAsync(target, 2m, default);

        Assert.Equal(("70", "11", "12"), (outcome.LearnedExtra["stock_available_id"], outcome.LearnedExtra["product_id"], outcome.LearnedExtra["attribute_id"]));
        Assert.Contains("filter%5Bid_product_attribute%5D=12", stub.Calls[0].Uri!.Query, StringComparison.Ordinal);
        Assert.Contains("<id_product_attribute>12</id_product_attribute>", stub.Calls[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PushStock_PrefersTheLearnedIds_AndReportsRefusals()
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.BadRequest, "<prestashop/>");
        var target = new StockTarget(EcommerceEntityTypes.ProductVariant, "12", ShopFixtures.Extra(("product_id", "11"), ("attribute_id", "13"), ("stock_available_id", "70")));

        var refused = await Assert.ThrowsAsync<EcommerceException>(() => Driver(stub).PushStockAsync(target, 2m, default));
        var zeroId = await Assert.ThrowsAsync<EcommerceException>(() => Driver(new StubShopHandler().Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"stock_availables":[{"id":0}]}"""))
            .PushStockAsync(new StockTarget(EcommerceEntityTypes.Product, "not-a-number", ShopFixtures.Extra()), 1m, default));

        Assert.Equal(EcommerceException.HttpError, refused.Reason);
        Assert.Contains("<id_product>11</id_product>", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.Contains("<id_product_attribute>13</id_product_attribute>", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.Equal(EcommerceException.InvalidResponse, zeroId.Reason);
    }

    [Theory]
    [InlineData("3", "7", "3", "7")]
    [InlineData("0", "none", "1", "2")]
    public async Task PushProducts_PublishesASimpleProductWithTheLanguageAndCategoryOfTheChannel(string language, string category, string usedLanguage, string usedCategory)
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.Created, "<prestashop><product><id> 50 </id></product></prestashop>")
            .Reply(HttpStatusCode.OK, StockRecord)
            .Reply(HttpStatusCode.OK, "<prestashop/>");
        var product = ShopFixtures.Product("P-1", 12.5m, 3m);

        var result = Assert.Single(await Driver(stub, ("language_id", language), ("category_id", category)).PushProductsAsync([product], default));

        Assert.Equal("50", result.RemoteId);
        Assert.Equal(("50", "0", "70"), (result.Extra["product_id"], result.Extra["attribute_id"], result.Extra["stock_available_id"]));
        Assert.Empty(result.Variants);
        Assert.Contains($"<language id=\"{usedLanguage}\">Name P-1</language>", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.Contains($"<id_category_default>{usedCategory}</id_category_default>", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.Contains("<price>12.500000</price>", stub.Calls[0].Body, StringComparison.Ordinal);
        Assert.Contains("<quantity>3</quantity>", stub.Calls[2].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PushProducts_PublishesOneCombinationPerVariant()
    {
        var stub = new StubShopHandler()
            .Reply(HttpStatusCode.Created, "<prestashop><product><id>50</id></product></prestashop>")
            .Reply(HttpStatusCode.Created, "<prestashop><combination><id>61</id></combination></prestashop>")
            .Reply(HttpStatusCode.OK, StockRecord)
            .Reply(HttpStatusCode.OK, "<prestashop/>");
        var product = ShopFixtures.Product("P-2", 10m, 0m, ShopFixtures.Variant("V-1", 12m, 4m, ("Size", "S")));

        var result = Assert.Single(await Driver(stub).PushProductsAsync([product], default));

        Assert.False(result.Extra.ContainsKey("stock_available_id"));
        var variant = Assert.Single(result.Variants);
        Assert.Equal("61", variant.RemoteId);
        Assert.Equal(("50", "50", "61", "70"), (variant.Extra["parent_remote_id"], variant.Extra["product_id"], variant.Extra["attribute_id"], variant.Extra["stock_available_id"]));
        Assert.Contains("<price>2.000000</price>", stub.Calls[1].Body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("not xml")]
    [InlineData("<prestashop/>")]
    [InlineData("<prestashop><product/></prestashop>")]
    [InlineData("<prestashop><product><id>abc</id></product></prestashop>")]
    public async Task PushProducts_FailsWhenTheShopReturnsNoIdentifier(string reply)
    {
        var stub = new StubShopHandler().Reply(HttpStatusCode.Created, reply);

        var error = await Assert.ThrowsAsync<EcommerceException>(() => Driver(stub).PushProductsAsync([ShopFixtures.Product("P", 1m, 1m)], default));

        Assert.Equal(EcommerceException.InvalidResponse, error.Reason);
        Assert.Equal("product creation", error.Context["operation"]);
    }

    [Fact]
    public async Task HandleWebhook_IgnoresOtherEventsAndRefusesAMissingOrder()
    {
        var driver = Driver(new StubShopHandler().Reply(HttpStatusCode.OK, /*lang=json,strict*/ """{"order":[]}"""));

        var noId = await driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ """{"event":"order.created","id_order":0}"""), default);
        var notJson = await driver.HandleWebhookAsync(ShopFixtures.Call("id_order=9"), default);
        var missing = await Assert.ThrowsAsync<EcommerceException>(() => driver.HandleWebhookAsync(ShopFixtures.Call(/*lang=json,strict*/ """{"event":"order.updated","id_order":"9"}"""), default));

        Assert.Empty(noId);
        Assert.Empty(notJson);
        Assert.Equal(EcommerceException.InvalidResponse, missing.Reason);
        Assert.False(driver.VerifyWebhookSignature(ShopFixtures.Call("{}")));
    }

    private static PrestaShopDriver Driver(StubShopHandler stub, params (string Name, string Value)[] settings) =>
        new(new HttpClient(stub), ShopFixtures.Context(EcommerceDrivers.PrestaShop, "https://shop.test", credentials: null, settings), new FixedTimeProvider(ShopFixtures.Now));
}
