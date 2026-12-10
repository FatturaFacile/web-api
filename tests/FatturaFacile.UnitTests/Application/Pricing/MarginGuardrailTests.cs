// <copyright file="MarginGuardrailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class MarginGuardrailTests
{
    private readonly PricingEngineHarness _world = new();

    [Theory]
    [InlineData("100", "60", "40.00")]
    [InlineData("80", "100", "-25.00")]
    [InlineData("3", "2", "33.33")]
    public void MarginPercent_IsTheShareOfThePriceAboveTheCost(string net, string cost, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), MarginGuardrail.MarginPercent(decimal.Parse(net, System.Globalization.CultureInfo.InvariantCulture), decimal.Parse(cost, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void MarginPercent_OfAFreeLine_IsUndefined()
    {
        Assert.Null(MarginGuardrail.MarginPercent(0m, 5m));
        Assert.Null(MarginGuardrail.MarginPercent(-1m, 5m));
    }

    [Fact]
    public async Task Evaluate_WithoutAPolicy_IsOkWithoutAThreshold()
    {
        var product = _world.AddProduct(cost: 60m, sale: 100m);

        var result = await _world.Guardrail.EvaluateAsync(product, 100m, null, null, CancellationToken.None);

        Assert.Equal((40m, "OK", null, 60m, false, null), (result.MarginPercent, result.Status, result.ThresholdPercent, result.Cost, result.BlockOnViolation, result.RequiresApprovalRole));
    }

    [Theory]
    [InlineData("100", "60", "OK")]
    [InlineData("100", "68", "WARNING")]
    [InlineData("100", "75", "BLOCKED")]
    public async Task Evaluate_JudgesTheMarginAgainstTheMinimumAndTheWarningBand(string net, string cost, string expected)
    {
        var product = _world.AddProduct(cost: 1m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m, role: "sales_manager");

        var result = await _world.Guardrail.EvaluateAsync(product, decimal.Parse(net, System.Globalization.CultureInfo.InvariantCulture), null, decimal.Parse(cost, System.Globalization.CultureInfo.InvariantCulture), CancellationToken.None);

        Assert.Equal((expected, 30m, true, "sales_manager"), (result.Status, result.ThresholdPercent, result.BlockOnViolation, result.RequiresApprovalRole));
    }

    [Fact]
    public async Task Evaluate_BelowAPolicyThatDoesNotBlock_OnlyWarns()
    {
        var product = _world.AddProduct(cost: 90m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m, block: false);

        var result = await _world.Guardrail.EvaluateAsync(product, 100m, null, null, CancellationToken.None);

        Assert.Equal(("WARNING", 10m), (result.Status, result.MarginPercent));
    }

    [Fact]
    public async Task Evaluate_AFreeLineAgainstARealCost_IsBelowAnyMinimum()
    {
        var costly = _world.AddProduct(cost: 5m, sale: 10m);
        var free = _world.AddProduct(cost: 0m, sale: 10m);
        _ = _world.AddPolicy("GLOBAL", null, 10m);
        var guardrail = _world.Guardrail;

        var against = await guardrail.EvaluateAsync(costly, 0m, null, null, CancellationToken.None);
        var without = await guardrail.EvaluateAsync(free, 0m, null, null, CancellationToken.None);

        Assert.Equal(("BLOCKED", null), (against.Status, against.MarginPercent));
        Assert.Equal(("OK", null), (without.Status, without.MarginPercent));
    }

    [Fact]
    public async Task Policy_IsTheMostSpecificOne()
    {
        var category = Guid.NewGuid();
        var list = Guid.NewGuid();
        var product = _world.AddProduct(cost: 1m, sale: 10m, category: category);
        var sameCategory = _world.AddProduct(cost: 1m, sale: 10m, category: category);
        var other = _world.AddProduct(cost: 1m, sale: 10m);
        var global = _world.AddPolicy("GLOBAL", null, 10m);
        var byCategory = _world.AddPolicy("CATEGORY", category, 20m);
        var byList = _world.AddPolicy("PRICE_LIST", list, 30m);
        var byProduct = _world.AddPolicy("PRODUCT", product.Id, 40m);
        var guardrail = _world.Guardrail;

        Assert.Equal(byProduct.Id, (await guardrail.PolicyForAsync(product, list, CancellationToken.None))!.Id);
        Assert.Equal(byList.Id, (await guardrail.PolicyForAsync(sameCategory, list, CancellationToken.None))!.Id);
        Assert.Equal(byCategory.Id, (await guardrail.PolicyForAsync(sameCategory, null, CancellationToken.None))!.Id);
        Assert.Equal(global.Id, (await guardrail.PolicyForAsync(other, null, CancellationToken.None))!.Id);

        _ = _world.Policies.Items.Remove(global);
        Assert.NotNull(await _world.Guardrail.PolicyForAsync(other, list, CancellationToken.None));
        Assert.Null(await _world.Guardrail.PolicyForAsync(other, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => guardrail.PolicyForAsync(null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task ReferenceCost_UsesTheAverageCostOfTheStockItemWhenAskedAndPositive()
    {
        var product = _world.AddProduct(cost: 8m, sale: 20m, sku: "AVG-1");
        var stock = new StockItem(Guid.NewGuid(), "AVG-1", "Average");
        stock.SetCostAndSize(7m, 12.5m, null, null);
        _world.Stock.Items.Add(stock);
        var empty = new StockItem(Guid.NewGuid(), "AVG-2", "No average");
        _world.Stock.Items.Add(empty);
        var noAverage = _world.AddProduct(cost: 9m, sale: 20m, sku: "AVG-2");
        var guardrail = _world.Guardrail;

        Assert.Equal(12.5m, await guardrail.ReferenceCostAsync(product, MarginCostBases.AverageCost, CancellationToken.None));
        Assert.Equal(8m, await guardrail.ReferenceCostAsync(product, MarginCostBases.LastPurchaseCost, CancellationToken.None));
        Assert.Equal(9m, await guardrail.ReferenceCostAsync(noAverage, MarginCostBases.AverageCost, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => guardrail.ReferenceCostAsync(null!, MarginCostBases.AverageCost, CancellationToken.None));
    }

    [Fact]
    public async Task Evaluate_TheCostBasisOfThePolicyChoosesTheCost()
    {
        var product = _world.AddProduct(cost: 8m, sale: 20m, sku: "AVG-3");
        var stock = new StockItem(Guid.NewGuid(), "AVG-3", "Average");
        stock.SetCostAndSize(7m, 12m, null, null);
        _world.Stock.Items.Add(stock);
        _ = _world.AddPolicy("GLOBAL", null, 10m, basis: "AVERAGE_COST");

        var result = await _world.Guardrail.EvaluateAsync(product, 20m, null, 0m, CancellationToken.None);

        Assert.Equal((12m, 40m), (result.Cost, result.MarginPercent));
    }

    [Fact]
    public void Summarize_PicksTheWorstVerdictAndItsLowestMargin()
    {
        static MarginEvaluation Line(decimal? margin, string status, decimal? threshold) => new(margin, status, threshold, 1m, true, null);

        var empty = MarginGuardrail.Summarize([]);
        var warning = MarginGuardrail.Summarize([Line(50m, "OK", 10m), Line(12m, "WARNING", 10m)]);
        var blocked = MarginGuardrail.Summarize([Line(12m, "WARNING", 10m), Line(8m, "BLOCKED", 30m), Line(3m, "BLOCKED", 25m), Line(null, "BLOCKED", 40m)]);
        var free = MarginGuardrail.Summarize([Line(null, "BLOCKED", 40m)]);

        Assert.Equal(("OK", null, null), (empty.Status, empty.MarginPercent, empty.ThresholdPercent));
        Assert.Equal(("WARNING", 12m, 10m), (warning.Status, warning.MarginPercent, warning.ThresholdPercent));
        Assert.Equal(("BLOCKED", 3m, 25m), (blocked.Status, blocked.MarginPercent, blocked.ThresholdPercent));
        Assert.Equal(("BLOCKED", null, 40m), (free.Status, free.MarginPercent, free.ThresholdPercent));
        Assert.Throws<ArgumentNullException>(() => MarginGuardrail.Summarize(null!));
    }

    [Fact]
    public async Task EvaluateDocument_JudgesTheKnownProductsAfterTheLineDiscount()
    {
        var product = _world.AddProduct(cost: 60m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);
        var document = new MarginDocument(Guid.NewGuid(), null, [
            new MarginDocumentLine(product.Id, 100m, 20m, 0m),
            new MarginDocumentLine(null, 5m, 0m, 0m),
            new MarginDocumentLine(Guid.NewGuid(), 5m, 0m, 0m),
        ]);

        var result = await _world.Guardrail.EvaluateDocumentAsync(document, CancellationToken.None);

        var line = Assert.Single(result);
        Assert.Equal((25m, "BLOCKED", 60m), (line.MarginPercent, line.Status, line.Cost));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Guardrail.EvaluateDocumentAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task HasApproval_FindsTheApprovalOfTheDocument()
    {
        var document = Guid.NewGuid();
        AddApproval(document, 20m);

        Assert.True(await _world.Guardrail.HasApprovalAsync("sales_quote", document, CancellationToken.None));
        Assert.False(await _world.Guardrail.HasApprovalAsync("sales_order", document, CancellationToken.None));
        Assert.False(await _world.Guardrail.HasApprovalAsync("sales_quote", Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task AssertDocumentAllowed_LetsADocumentThatMeetsItsMarginThrough()
    {
        var product = _world.AddProduct(cost: 60m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);

        await _world.Guardrail.AssertDocumentAllowedAsync("sales_quote", PricingEngineHarness.Document(product, 100m), CancellationToken.None);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Guardrail.AssertDocumentAllowedAsync("sales_quote", null!, CancellationToken.None));
    }

    [Fact]
    public async Task AssertDocumentAllowed_RefusesABlockedDocumentWithoutAnApproval()
    {
        var product = _world.AddProduct(cost: 80m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Guardrail.AssertDocumentAllowedAsync("sales_quote", PricingEngineHarness.Document(product, 100m), CancellationToken.None));

        Assert.Equal(PricingErrors.MarginOverrideRequired, error.Code);
        Assert.Contains("Margin 20.00% is below the minimum 30.00%", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AssertDocumentAllowed_AcceptsAnApprovalThatStillCoversTheMargin()
    {
        var product = _world.AddProduct(cost: 80m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);
        var document = PricingEngineHarness.Document(product, 100m);
        AddApproval(document.Id, 20m);

        await _world.Guardrail.AssertDocumentAllowedAsync("sales_quote", document, CancellationToken.None);

        var worse = PricingEngineHarness.Document(product, 90m);
        AddApproval(worse.Id, 20m);
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Guardrail.AssertDocumentAllowedAsync("sales_quote", worse, CancellationToken.None));
    }

    private void AddApproval(Guid document, decimal margin)
    {
        var approval = new MarginOverrideApproval("sales_quote", document, margin, 30m, Guid.NewGuid(), new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc));
        approval.AssignTenant(PricingEngineHarness.Tenant);
        _world.Approvals.Items.Add(approval);
    }
}
