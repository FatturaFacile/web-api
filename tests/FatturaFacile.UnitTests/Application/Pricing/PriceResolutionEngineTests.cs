// <copyright file="PriceResolutionEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PriceResolutionEngineTests
{
    private readonly PricingEngineHarness _world = new();

    [Fact]
    public async Task WithoutAnyList_TheCataloguePriceApplies()
    {
        var product = _world.AddProduct(cost: 8m, sale: 20m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 2m), CancellationToken.None);

        var line = Assert.Single(result.Lines);
        Assert.Equal(("EUR", "DEFAULT", "2026-06-15"), (result.Currency, result.Channel, result.Date));
        Assert.Equal(("20.0000", "base_price", null, "20.0000", "40.0000", "0.00", "NONE", "0.0000"), (line.BasePrice, line.PriceSource, line.PriceListId, line.NetUnitPrice, line.LineTotal, line.DiscountPercentage, line.RoundingMode, line.RoundingDelta));
        Assert.Equal(("2.0000", "8.0000", "60.00", "OK", null), (line.Quantity, line.Cost, line.MarginPercent, line.MarginStatus, line.MarginThresholdPercent));
        Assert.Equal(("source", "product"), (line.Trace[0].Keys.ElementAt(1), line.Trace[0]["source"]));
        Assert.Equal(("40.0000", "40.0000", "0.0000", "60.00"), (result.Subtotal, result.Total, result.DocumentDiscount, result.Margin.DocumentMarginPercent));
        Assert.Equal(("OK", "60.00", null), (result.Margin.Status, result.Margin.MarginPercent, result.Margin.ThresholdPercent));
        Assert.Empty(result.Gifts);
        Assert.Empty(result.AppliedPromotions);
    }

    [Fact]
    public async Task ADefaultListPrice_BeatsTheCataloguePrice()
    {
        var product = _world.AddProduct(cost: 8m, sale: 20m);
        var list = _world.AddList(isDefault: true, channel: "RETAIL");
        var item = _world.AddItem(list, product.Id, 15m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        var line = result.Lines[0];
        Assert.Equal(("15.0000", "base_price", list.Id), (line.NetUnitPrice, line.PriceSource, line.PriceListId));
        Assert.Equal(item.Id, line.Trace[0]["price_list_item_id"]);
    }

    [Fact]
    public async Task TheTiersAreTriedInOrder_DocumentThenCustomerThenChannelThenDefault()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var defaults = _world.AddList(isDefault: true, channel: "RETAIL");
        var channel = _world.AddList(channel: "B2B", priority: 1);
        var customer = _world.AddList(channel: "ECOMMERCE");
        var document = _world.AddList(channel: "ECOMMERCE");
        _ = _world.AddItem(defaults, product.Id, 50m);
        _ = _world.AddItem(channel, product.Id, 40m);
        _ = _world.AddItem(customer, product.Id, 30m);
        _ = _world.AddItem(document, product.Id, 20m);

        var asDocument = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, channel: "B2B") with { CustomerPriceListId = customer.Id, DocumentPriceListId = document.Id }, CancellationToken.None);
        var asCustomer = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, channel: "B2B") with { CustomerPriceListId = customer.Id }, CancellationToken.None);
        var asChannel = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, channel: "B2B"), CancellationToken.None);
        var asDefault = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Equal(("document_price_list", "20.0000"), (asDocument.Lines[0].PriceSource, asDocument.Lines[0].NetUnitPrice));
        Assert.Equal(("customer_price_list", "30.0000"), (asCustomer.Lines[0].PriceSource, asCustomer.Lines[0].NetUnitPrice));
        Assert.Equal(("channel_price_list", "40.0000"), (asChannel.Lines[0].PriceSource, asChannel.Lines[0].NetUnitPrice));
        Assert.Equal(("base_price", "50.0000"), (asDefault.Lines[0].PriceSource, asDefault.Lines[0].NetUnitPrice));
    }

    [Fact]
    public async Task AListWithoutAnItemForTheProduct_FallsThroughToTheNextTier()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var customer = _world.AddList();
        var defaults = _world.AddList(isDefault: true, channel: "RETAIL");
        _ = _world.AddItem(customer, Guid.NewGuid(), 1m);
        _ = _world.AddItem(defaults, product.Id, 50m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m) with { CustomerPriceListId = customer.Id, DocumentPriceListId = Guid.NewGuid() }, CancellationToken.None);

        Assert.Equal(("base_price", "50.0000"), (result.Lines[0].PriceSource, result.Lines[0].NetUnitPrice));
    }

    [Fact]
    public async Task TheQuantityBandAndTheValidityWindowPickTheItem()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var list = _world.AddList(isDefault: true);
        _ = _world.AddItem(list, product.Id, 10m, min: 1m, max: 9m);
        _ = _world.AddItem(list, product.Id, 8m, min: 10m);
        var expired = _world.AddItem(list, product.Id, 1m, min: 10m);
        expired.SetValidity(new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        var open = _world.AddItem(list, product.Id, 7m, min: 10m);
        open.SetValidity(new DateOnly(2026, 6, 1), null);

        var small = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 5m), CancellationToken.None);
        var large = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 12m), CancellationToken.None);

        Assert.Equal("10.0000", small.Lines[0].NetUnitPrice);
        Assert.Equal(("7.0000", "84.0000"), (large.Lines[0].NetUnitPrice, large.Lines[0].LineTotal));
    }

    [Fact]
    public async Task AChildList_InheritsTheParentItemMovedByItsAdjustment()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var root = _world.AddList(channel: "ECOMMERCE");
        var middle = _world.AddList(channel: "ECOMMERCE");
        var child = _world.AddList(isDefault: true);
        middle.SetParent(root.Id, 10m);
        child.SetParent(middle.Id, -50m);
        _ = _world.AddItem(root, product.Id, 100m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Equal(("55.0000", child.Id), (result.Lines[0].NetUnitPrice, result.Lines[0].PriceListId));
    }

    [Fact]
    public async Task AListWithoutItemsAndWithoutAParent_FallsBackToTheCatalogue_AndAParentCycleEnds()
    {
        var product = _world.AddProduct(cost: 1m, sale: 12m);
        var first = _world.AddList(isDefault: true);
        var second = _world.AddList();
        first.SetParent(second.Id, 5m);
        second.SetParent(first.Id, 5m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Equal(("12.0000", null), (result.Lines[0].NetUnitPrice, result.Lines[0].PriceListId));
    }

    [Fact]
    public async Task InactiveExpiredAndForeignCurrencyListsAreIgnored()
    {
        var product = _world.AddProduct(cost: 1m, sale: 30m);
        var inactive = _world.AddList(isDefault: true);
        inactive.SetActive(false);
        var expired = _world.AddList(isDefault: true);
        expired.SetValidity(new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        var chf = _world.AddList("CHF", isDefault: true);
        foreach (var list in new[] { inactive, expired, chf })
        {
            _ = _world.AddItem(list, product.Id, 1m);
        }

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Equal("30.0000", result.Lines[0].NetUnitPrice);
    }

    [Fact]
    public async Task ASpecialPriceWithAFixedPrice_BeatsEveryList_AndKeepsItsOwnCascade()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var customer = Guid.NewGuid();
        var defaults = _world.AddList(isDefault: true);
        _ = _world.AddItem(defaults, product.Id, 50m, cascade: "50");
        _ = _world.AddSpecial(customer, product.Id, 90m, cascade: "10");

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, customer: customer), CancellationToken.None);

        var line = result.Lines[0];
        Assert.Equal(("customer_special_price", "90.0000", "81.0000", "10", "10.00"), (line.PriceSource, line.BasePrice, line.NetUnitPrice, line.DiscountCascade, line.DiscountPercentage));
        Assert.Equal(["customer_special_price", "discount_cascade"], [.. line.Trace.Select(t => (string)t["rule"]!)]);
    }

    [Fact]
    public async Task ASpecialPriceWithOnlyACascade_ReplacesTheCascadeOfTheItem()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var customer = Guid.NewGuid();
        var defaults = _world.AddList(isDefault: true, channel: "RETAIL");
        _ = _world.AddItem(defaults, product.Id, 100m, cascade: "50");
        _ = _world.AddSpecial(customer, product.Id, fixedPrice: null, cascade: "20");

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, customer: customer), CancellationToken.None);

        Assert.Equal(("base_price", "100.0000", "80.0000"), (result.Lines[0].PriceSource, result.Lines[0].BasePrice, result.Lines[0].NetUnitPrice));
    }

    [Fact]
    public async Task ASpecialPriceOutsideItsWindowOrOfAnotherCustomerOrCurrency_IsIgnored()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var customer = Guid.NewGuid();
        _ = _world.AddSpecial(customer, product.Id, 1m, to: new DateOnly(2026, 6, 14));
        _ = _world.AddSpecial(customer, product.Id, 2m, from: new DateOnly(2026, 6, 16));
        _ = _world.AddSpecial(customer, product.Id, 3m, currency: "CHF");
        _ = _world.AddSpecial(Guid.NewGuid(), product.Id, 4m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, customer: customer), CancellationToken.None);
        var anonymous = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Equal("99.0000", result.Lines[0].NetUnitPrice);
        Assert.Equal("99.0000", anonymous.Lines[0].NetUnitPrice);
    }

    [Fact]
    public async Task TheMostRecentSpecialPrice_WinsOverAnOpenEndedOne()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var customer = Guid.NewGuid();
        _ = _world.AddSpecial(customer, product.Id, 10m);
        _ = _world.AddSpecial(customer, product.Id, 20m, from: new DateOnly(2026, 1, 1));
        _ = _world.AddSpecial(customer, product.Id, 30m, from: new DateOnly(2026, 6, 1));

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, customer: customer), CancellationToken.None);

        Assert.Equal("30.0000", result.Lines[0].NetUnitPrice);
    }

    [Fact]
    public async Task TheManualCascade_AndTheRounding_AreAppliedAndTraced()
    {
        var product = _world.AddProduct(cost: 1m, sale: 99m);
        var list = _world.AddList("CHF", isDefault: true, rounding: "SWISS_005");
        _ = _world.AddItem(list, product.Id, 100m, cascade: "3.27");

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 2m, currency: "CHF"), CancellationToken.None);

        var line = result.Lines[0];
        Assert.Equal(("96.7500", "0.0200", "SWISS_005", "193.5000"), (line.NetUnitPrice, line.RoundingDelta, line.RoundingMode, line.LineTotal));
        Assert.Equal(["channel_price_list", "discount_cascade", "rounding"], [.. line.Trace.Select(t => (string)t["rule"]!)]);

        var manual = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, manual: "10+10", currency: "CHF"), CancellationToken.None);

        Assert.Equal(("10+10", "78.3500", "78.3500"), (manual.Lines[0].ManualDiscountCascade, manual.Lines[0].NetUnitPrice, manual.Lines[0].LineNetTotal));
        Assert.Equal(["channel_price_list", "discount_cascade", "manual_discount_cascade", "rounding"], [.. manual.Lines[0].Trace.Select(t => (string)t["rule"]!)]);
    }

    [Fact]
    public async Task WithoutAList_TheRoundingOfTheChannelListApplies()
    {
        var product = _world.AddProduct(cost: 1m, sale: 10.123m);
        _ = _world.AddList(channel: "RETAIL", rounding: "HALF_UP_001", priority: 3);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m, channel: "RETAIL"), CancellationToken.None);

        Assert.Equal(("10.1200", "HALF_UP_001"), (result.Lines[0].NetUnitPrice, result.Lines[0].RoundingMode));
    }

    [Fact]
    public async Task ThePromotionsAndTheMarginGuardrail_JudgeTheCart()
    {
        var product = _world.AddProduct(cost: 7m, sale: 10m);
        _ = _world.AddPolicy("GLOBAL", null, 25m, role: "sales_manager");
        _ = _world.AddPromotion("3X2", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":3,"pay_qty":2}""", stackable: true);
        _ = _world.AddPromotion("TIER", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[{"min_amount":10,"discount_percent":10}]}""", stackable: true);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 3m), CancellationToken.None);

        var line = result.Lines[0];
        Assert.Equal(("30.0000", "10.0000", "20.0000", "6.6666"), (line.LineTotal, line.PromotionDiscount, line.LineNetTotal, line.EffectiveUnitPrice));
        Assert.Equal(("6.6666", "BLOCKED", "25.00", "sales_manager"), (line.EffectiveUnitPrice, line.MarginStatus, line.MarginThresholdPercent, line.RequiresApprovalRole));
        Assert.Equal(["3X2", "TIER"], [.. result.AppliedPromotions.Select(p => p.Code)]);
        Assert.Equal(("20.0000", "2.0000", "18.0000"), (result.Subtotal, result.DocumentDiscount, result.Total));
        Assert.Equal(("BLOCKED", "-5.00", "25.00"), (result.Margin.Status, result.Margin.MarginPercent, result.Margin.ThresholdPercent));
        Assert.Equal("-16.66", result.Margin.DocumentMarginPercent);
    }

    [Fact]
    public async Task ACartWithoutAPositiveTotal_HasNoDocumentMargin()
    {
        var product = _world.AddProduct(cost: 1m, sale: 0m);

        var result = await _world.Engine.ResolveAsync(PricingEngineHarness.Request(product.Id, 1m), CancellationToken.None);

        Assert.Null(result.Margin.DocumentMarginPercent);
    }

    [Fact]
    public async Task AnUnknownProduct_IsNotFound_AndTheRequestIsRequired()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _world.Engine.ResolveAsync(PricingEngineHarness.Request(Guid.NewGuid(), 1m), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Engine.ResolveAsync(null!, CancellationToken.None));
    }
}
