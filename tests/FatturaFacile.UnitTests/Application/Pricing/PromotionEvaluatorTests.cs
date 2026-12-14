// <copyright file="PromotionEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PromotionEvaluatorTests
{
    private static readonly DateOnly Day = PricingEngineHarness.Day;
    private readonly PricingEngineHarness _world = new();

    [Fact]
    public async Task BuyXGetY_GivesTheFreeUnitsOfTheMatchingLine()
    {
        var product = _world.AddProduct(5m, 10m);
        var other = _world.AddProduct(5m, 10m);
        _ = _world.AddPromotion("3X2", "BUY_X_GET_Y", $$"""{"product_id":"{{product.Id}}","buy_qty":3,"pay_qty":2}""");
        var lines = new[] { Line(product.Id, 7m, 10m), Line(other.Id, 9m, 10m) };

        var outcome = await _world.Evaluator.EvaluateAsync(lines, Day, CancellationToken.None);

        var applied = Assert.Single(outcome.Applied);
        Assert.Equal(("3X2", "BUY_X_GET_Y", "20.0000", false), (applied.Code, applied.Type, applied.DiscountAmount, applied.Stackable));
        Assert.Equal((20m, 0m), (lines[0].PromotionDiscount, lines[1].PromotionDiscount));
        Assert.Equal(0m, outcome.DocumentDiscount);
    }

    [Fact]
    public async Task BuyXGetY_WithoutAProduct_AppliesToEveryLine_AndIgnoresInvalidRatios()
    {
        _ = _world.AddPromotion("ALL", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":1}""", stackable: true);
        _ = _world.AddPromotion("BAD", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":2}""", stackable: true);
        var lines = new[] { Line(Guid.NewGuid(), 4m, 10m), Line(Guid.NewGuid(), 2m, 5m) };

        var outcome = await _world.Evaluator.EvaluateAsync(lines, Day, CancellationToken.None);

        Assert.Equal("25.0000", Assert.Single(outcome.Applied).DiscountAmount);
        Assert.Equal((20m, 5m), (lines[0].PromotionDiscount, lines[1].PromotionDiscount));
    }

    [Fact]
    public async Task Bundle_DiscountsTheUnitsOfEveryCompleteBundle()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        _ = _world.AddPromotion("BUNDLE", "BUNDLE_DISCOUNT", $$"""{"product_ids":["{{first}}","{{second}}"],"min_each":1,"discount_percent":10}""");
        var lines = new[] { Line(first, 2m, 10m), Line(second, 1m, 20m), Line(Guid.NewGuid(), 5m, 99m) };

        var outcome = await _world.Evaluator.EvaluateAsync(lines, Day, CancellationToken.None);

        Assert.Equal("3.0000", Assert.Single(outcome.Applied).DiscountAmount);
        Assert.Equal((1.5m, 1.5m, 0m), (lines[0].PromotionDiscount, lines[1].PromotionDiscount, lines[2].PromotionDiscount));
    }

    [Fact]
    public async Task Bundle_NeedsEveryProductAndTheList()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        _ = _world.AddPromotion("INCOMPLETE", "BUNDLE_DISCOUNT", $$"""{"product_ids":["{{first}}","{{second}}"],"discount_percent":10}""");
        _ = _world.AddPromotion("EMPTY", "BUNDLE_DISCOUNT", /*lang=json,strict*/ """{"discount_percent":10}""", stackable: true);

        var outcome = await _world.Evaluator.EvaluateAsync([Line(first, 3m, 10m)], Day, CancellationToken.None);

        Assert.Empty(outcome.Applied);
    }

    [Theory]
    [InlineData("WITH_VAT_RECOURSE", "1.7600")]
    [InlineData("WITHOUT_VAT_RECOURSE", "0.0000")]
    [InlineData(null, "0.0000")]
    public async Task FreeGift_AddsTheGiftWithTheVatOfItsTreatment(string? treatment, string recourse)
    {
        var gift = _world.AddProduct(2m, 8m, tax: 22m);
        var extra = treatment is null ? string.Empty : ",\"vat_treatment\":\"" + treatment + "\"";
        var rules = "{\"gift_product_id\":\"" + gift.Id + "\",\"trigger_min_amount\":50,\"gift_quantity\":1" + extra + "}";
        _ = _world.AddPromotion("GIFT", "FREE_GIFT", rules);

        var outcome = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 10m, 10m)], Day, CancellationToken.None);

        var given = Assert.Single(outcome.Gifts);
        Assert.Equal((gift.Id, "1.0000", "0.0000", true, "8.0000", recourse, "GIFT"), (given.ProductId, given.Quantity, given.UnitPrice, given.IsGift, given.GiftValue, given.VatRecourseAmount, given.PromotionCode));
        Assert.Equal(treatment ?? "WITHOUT_VAT_RECOURSE", given.VatTreatment);
        Assert.Equal("0.0000", Assert.Single(outcome.Applied).DiscountAmount);
    }

    [Fact]
    public async Task FreeGift_NeedsTheTriggerTheGiftProductAndAnythingInTheCart()
    {
        var gift = _world.AddProduct(2m, 8m);
        var trigger = Guid.NewGuid();
        _ = _world.AddPromotion("QTY", "FREE_GIFT", $$"""{"gift_product_id":"{{gift.Id}}","trigger_product_id":"{{trigger}}","trigger_min_quantity":5}""");
        _ = _world.AddPromotion("MISSING", "FREE_GIFT", $$"""{"gift_product_id":"{{Guid.NewGuid()}}"}""", stackable: true);
        _ = _world.AddPromotion("NOGIFT", "FREE_GIFT", /*lang=json,strict*/ """{"trigger_min_amount":1}""", stackable: true);

        var below = await _world.Evaluator.EvaluateAsync([Line(trigger, 4m, 10m)], Day, CancellationToken.None);
        var empty = await _world.Evaluator.EvaluateAsync([], Day, CancellationToken.None);
        var elsewhere = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 50m, 10m)], Day, CancellationToken.None);
        var reached = await _world.Evaluator.EvaluateAsync([Line(trigger, 5m, 10m)], Day, CancellationToken.None);

        Assert.Empty(below.Gifts);
        Assert.Empty(empty.Gifts);
        Assert.Empty(elsewhere.Gifts);
        Assert.Equal("QTY", Assert.Single(reached.Gifts).PromotionCode);
    }

    [Theory]
    [InlineData("600", "60.0000")]
    [InlineData("150", "7.5000")]
    public async Task CartValueTier_DiscountsTheWholeCartWithTheBestTier(string total, string discount)
    {
        _ = _world.AddPromotion("TIER", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[{"min_amount":100,"discount_percent":5},{"min_amount":500,"discount_percent":10}]}""");
        var line = Line(Guid.NewGuid(), 1m, decimal.Parse(total, System.Globalization.CultureInfo.InvariantCulture));

        var outcome = await _world.Evaluator.EvaluateAsync([line], Day, CancellationToken.None);

        Assert.Equal(decimal.Parse(discount, System.Globalization.CultureInfo.InvariantCulture), outcome.DocumentDiscount);
        Assert.Equal(discount, Assert.Single(outcome.Applied).DiscountAmount);
        Assert.Equal(0m, line.PromotionDiscount);
    }

    [Fact]
    public async Task CartValueTier_BelowEveryTier_DoesNothing()
    {
        _ = _world.AddPromotion("TIER", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[{"min_amount":100,"discount_percent":5}]}""");

        var outcome = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 1m, 99m)], Day, CancellationToken.None);

        Assert.Empty(outcome.Applied);
        Assert.Equal(0m, outcome.DocumentDiscount);
    }

    [Fact]
    public async Task ANonStackablePromotion_AppliesOnlyWhenNothingAppliedBefore()
    {
        var product = _world.AddProduct(1m, 10m);
        _ = _world.AddPromotion("A-TIER", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[{"min_amount":10,"discount_percent":10}]}""", stackable: true);
        _ = _world.AddPromotion("B-3X2", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":3,"pay_qty":2}""");
        _ = _world.AddPromotion("C-BUNDLE", "BUNDLE_DISCOUNT", $$"""{"product_ids":["{{product.Id}}"],"discount_percent":50}""", stackable: true);
        var line = Line(product.Id, 3m, 10m);

        var outcome = await _world.Evaluator.EvaluateAsync([line], Day, CancellationToken.None);

        Assert.Equal(["A-TIER", "C-BUNDLE"], [.. outcome.Applied.Select(a => a.Code)]);
        Assert.Equal(3m, outcome.DocumentDiscount);
        Assert.Equal(15m, line.PromotionDiscount);
    }

    [Fact]
    public async Task ANonStackablePromotion_StopsTheRestOnceApplied()
    {
        _ = _world.AddPromotion("A-3X2", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":3,"pay_qty":2}""");
        _ = _world.AddPromotion("B-TIER", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[{"min_amount":10,"discount_percent":10}]}""", stackable: true);

        var outcome = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 3m, 10m)], Day, CancellationToken.None);

        Assert.Equal("A-3X2", Assert.Single(outcome.Applied).Code);
        Assert.Equal(0m, outcome.DocumentDiscount);
    }

    [Fact]
    public async Task APromotionOutsideItsWindowOrInactive_IsIgnored()
    {
        _ = _world.AddPromotion("PAST", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":1}""", from: new DateOnly(2026, 1, 1), to: new DateOnly(2026, 6, 14));
        _ = _world.AddPromotion("FUTURE", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":1}""", from: new DateOnly(2026, 6, 16));
        _ = _world.AddPromotion("OFF", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":1}""", active: false);
        _ = _world.AddPromotion("TODAY", "BUY_X_GET_Y", /*lang=json,strict*/ """{"buy_qty":2,"pay_qty":1}""", from: Day, to: Day);

        var outcome = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 2m, 10m)], Day, CancellationToken.None);

        Assert.Equal("TODAY", Assert.Single(outcome.Applied).Code);
    }

    [Fact]
    public async Task APromotionWithBrokenRules_AppliesNothing()
    {
        _ = _world.AddPromotion("BROKEN", "BUY_X_GET_Y", "not json");
        _ = _world.AddPromotion("LIST", "BUY_X_GET_Y", "[1,2]", stackable: true);

        var outcome = await _world.Evaluator.EvaluateAsync([Line(Guid.NewGuid(), 6m, 10m)], Day, CancellationToken.None);

        Assert.Empty(outcome.Applied);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Evaluator.EvaluateAsync(null!, Day, CancellationToken.None));
    }

    private static PromotionCartLine Line(Guid product, decimal quantity, decimal unitPrice) =>
        new(product, quantity, quantity * unitPrice, unitPrice);
}
