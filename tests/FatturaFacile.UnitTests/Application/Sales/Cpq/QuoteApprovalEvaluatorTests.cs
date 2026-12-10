// <copyright file="QuoteApprovalEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteApprovalEvaluatorTests
{
    private readonly CpqHarness _cpq = new();

    [Fact]
    public async Task Evaluate_ReportsEveryBreachedTierAndTheHighestLevel()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m, cost: 50m);
        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddTier(2, maxLine: 20m, maxGlobal: 5m);
        _ = _cpq.AddTier(3, minMargin: 50m);
        _ = _cpq.AddTier(4, maxLine: 0m, active: false);

        var evaluation = await _cpq.Evaluator.EvaluateAsync(quote, CancellationToken.None);

        Assert.Equal(3, evaluation.RequiredLevel);
        Assert.Equal([1, 2, 3], evaluation.Breaches.Select(b => b.Level));
        var first = Assert.Single(evaluation.Breaches[0].Triggers);
        Assert.Equal(new QuoteApprovalTrigger(QuoteApprovalTrigger.MaxLineDiscount, "10.00", "15.00"), first);
        Assert.Equal(new QuoteApprovalTrigger(QuoteApprovalTrigger.MaxGlobalDiscount, "5.00", "15.00"), Assert.Single(evaluation.Breaches[1].Triggers));
        Assert.Equal(new QuoteApprovalTrigger(QuoteApprovalTrigger.MinMargin, "50.00", "41.18"), Assert.Single(evaluation.Breaches[2].Triggers));
        Assert.Equal(85m, evaluation.Figures.NetTotal);
        Assert.Equal("sales_manager", evaluation.Breaches[0].Role);
    }

    [Fact]
    public async Task Evaluate_AQuoteWithinTheLimitsNeedsNoApproval()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 5m, cost: 10m);
        _ = _cpq.AddTier(1, maxLine: 10m, maxGlobal: 10m, minMargin: 20m);

        var evaluation = await _cpq.Evaluator.EvaluateAsync(quote, CancellationToken.None);

        Assert.Equal(0, evaluation.RequiredLevel);
        Assert.Empty(evaluation.Breaches);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _cpq.Evaluator.EvaluateAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Evaluate_AQuoteWithoutLinesHasNoDiscountAndNoMargin()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddTier(1, maxLine: 1m, maxGlobal: 1m, minMargin: 10m);

        var evaluation = await _cpq.Evaluator.EvaluateAsync(quote, CancellationToken.None);

        Assert.Equal(0, evaluation.RequiredLevel);
        Assert.Null(evaluation.Figures.MarginPercent);
    }

    [Fact]
    public async Task Evaluate_IgnoresAnOptionalLineThatWasNotTaken()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, position: 0);
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 50m, optional: true, selected: false, position: 1);
        _ = _cpq.AddTier(1, maxLine: 10m);

        var evaluation = await _cpq.Evaluator.EvaluateAsync(quote, CancellationToken.None);

        Assert.Equal(0, evaluation.RequiredLevel);
    }

    [Fact]
    public async Task IsCleared_IsTrueWithoutBreachesAndFalseUntilEveryLevelApproved()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m);

        Assert.True(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));

        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddTier(2, maxLine: 12m);
        Assert.False(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));

        _ = _cpq.AddApproval(quote, 1, approved: true);
        Assert.False(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));

        _ = _cpq.AddApproval(quote, 2, approved: true);
        Assert.True(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _cpq.Evaluator.IsClearedAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task IsCleared_IsFalseWhileARequestIsPendingOrRejected()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m);
        _ = _cpq.AddTier(1, maxLine: 10m);
        var request = _cpq.AddApproval(quote, 1, approved: false);

        Assert.False(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));

        request.Reject(_cpq.Sales.UserId, SalesFixtures.Now, "No");
        Assert.False(await _cpq.Evaluator.IsClearedAsync(quote, CancellationToken.None));
    }

    [Fact]
    public void Format_ShowsTwoDecimals()
    {
        Assert.Equal("10.00", QuoteApprovalEvaluator.Format(10m));
        Assert.Equal("0.13", QuoteApprovalEvaluator.Format(0.125m));
    }
}
