// <copyright file="FxPricingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Pricing;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The valuation of FX derivatives and the split of the change in fair value.</summary>
public sealed class FxPricingTests
{
    private static readonly DateOnly Valuation = new(2030, 1, 1);
    private static readonly DateOnly ValueDate = new(2030, 1, 3);
    private static readonly DateOnly Maturity = new(2030, 4, 1);

    [Fact]
    public void DiscountFactor_IsOne_WithoutRateOrDays()
    {
        Assert.Equal(1m, FxForwardPricer.DiscountFactor(0m, 100));
        Assert.Equal(1m, FxForwardPricer.DiscountFactor(5m, 0));
        Assert.Equal(1m / 1.05m, FxForwardPricer.DiscountFactor(5m, 365));
    }

    [Fact]
    public void Forward_IsValued_OnTheDiscountedDifferenceBetweenTheForwardAndTheStrike()
    {
        var terms = Terms(FxInstrumentTypes.ForwardOutright);
        var market = new FxMarketSnapshot(0.94m, 0.95m, 0m, 1m, Observable: true);

        var value = FxForwardPricer.Value(terms, market, Valuation);

        Assert.Equal(1_000m, value.FairValueSellCurrency);
        Assert.Equal(1_000m, value.FairValueReporting);
        Assert.Equal(1_000m, value.HypotheticalFairValueReporting);
        Assert.Equal(1m, value.DiscountFactor);
        Assert.Equal((0.95m, 0.94m, 90, true), (value.ForwardRate, value.SpotRate, value.DaysToMaturity, value.Observable));
    }

    [Fact]
    public void Forward_MeasuresTheHypotheticalDerivative_AgainstTheInceptionForward()
    {
        var terms = Terms(FxInstrumentTypes.ForwardOutright) with { Strike = 0.94m };
        var market = new FxMarketSnapshot(0.94m, 0.96m, 4m, 2m, Observable: false);

        var value = FxForwardPricer.Value(terms, market, Valuation);

        Assert.True(value.FairValueSellCurrency > 0m);
        // Converted before it is rounded to cents
        var fairValue = 100_000m * (0.96m - 0.94m) * FxForwardPricer.DiscountFactor(4m, value.DaysToMaturity);
        Assert.Equal(Math.Round(fairValue * 2m, 2, MidpointRounding.AwayFromZero), value.FairValueReporting);
        Assert.False(value.Observable);
        Assert.Equal(value.FairValueReporting, value.HypotheticalFairValueReporting);
    }

    [Fact]
    public void Forward_FallsBackToTheStrike_WhenNoInceptionSpotIsKnown_AndNeverCountsNegativeDays()
    {
        var terms = Terms(FxInstrumentTypes.ForwardOutright) with { SpotAtInception = null };
        var market = new FxMarketSnapshot(0.94m, 0.95m, 3m, 1m, Observable: true);

        var value = FxForwardPricer.Value(terms, market, new DateOnly(2031, 1, 1));

        Assert.Equal(0, value.DaysToMaturity);
        Assert.Equal(1_000m, value.HypotheticalFairValueReporting);
        Assert.Equal(1_000m, value.FairValueSellCurrency);
    }

    [Fact]
    public void Swap_AddsTheNearLegWhileTheValueDateIsAhead()
    {
        var terms = Terms(FxInstrumentTypes.Swap);
        var market = new FxMarketSnapshot(0.96m, 0.95m, 0m, 1m, Observable: true);

        var before = FxForwardPricer.Value(terms, market, Valuation);
        var after = FxForwardPricer.Value(terms, market, ValueDate);

        Assert.Equal(1_000m - 3_000m, before.FairValueSellCurrency);
        Assert.Equal(1_000m, after.FairValueSellCurrency);
    }

    [Fact]
    public void Swap_HasNoNearLeg_WithoutAnInceptionSpot()
    {
        var terms = Terms(FxInstrumentTypes.Swap) with { SpotAtInception = null };
        var market = new FxMarketSnapshot(0.96m, 0.95m, 0m, 1m, Observable: true);

        Assert.Equal(1_000m, FxForwardPricer.Value(terms, market, Valuation).FairValueSellCurrency);
    }

    [Theory]
    [InlineData(1.05, 5_000)]
    [InlineData(0.85, -5_000)]
    [InlineData(0.95, 0)]
    public void Collar_IsWorthTheBreachOfItsBounds(double forward, int expected)
    {
        var terms = Terms(FxInstrumentTypes.OptionCollar) with { OptionCap = 1m, OptionFloor = 0.9m };
        var market = new FxMarketSnapshot(0.95m, Math.Round((decimal)forward, 8, MidpointRounding.ToEven), 0m, 1m, Observable: true);

        var value = FxForwardPricer.Value(terms, market, Valuation);

        Assert.Equal(expected, value.FairValueSellCurrency);
        Assert.Equal(value.FairValueReporting, value.HypotheticalFairValueReporting);
    }

    [Fact]
    public void Collar_WithoutBounds_IsWorthNothing()
    {
        var terms = Terms(FxInstrumentTypes.OptionCollar) with { OptionCap = null, OptionFloor = null };
        var market = new FxMarketSnapshot(0.95m, 1.5m, 0m, 1m, Observable: true);

        Assert.Equal(0m, FxForwardPricer.Value(terms, market, Valuation).FairValueSellCurrency);
    }

    [Fact]
    public void Pricer_RejectsMissingArguments()
    {
        var market = new FxMarketSnapshot(1m, 1m, 0m, 1m, Observable: true);

        _ = Assert.Throws<ArgumentNullException>(() => FxForwardPricer.Value(null!, market, Valuation));
        _ = Assert.Throws<ArgumentNullException>(() => FxForwardPricer.Value(Terms(FxInstrumentTypes.Swap), null!, Valuation));
    }

    [Fact]
    public void Speculative_DerivativesHaveNoEffectivePortion()
    {
        var split = FxHedgeEffectiveness.Split(FxHedgePurposes.SpeculativeNonHedge, 123.456m, 100m);

        Assert.Equal((0m, 123.46m), (split.Effective, split.Ineffective));
        Assert.Null(split.OffsetRatio);
        Assert.Null(split.WithinCorridor);
    }

    [Theory]
    [InlineData(80, 100, 80, 0, 80, true)]
    [InlineData(120, 100, 100, 20, 120, true)]
    [InlineData(-90, -100, -90, 0, 90, true)]
    [InlineData(50, -100, 0, 50, 50, false)]
    [InlineData(10, 0, 0, 10, null, null)]
    public void Hedge_SplitsTheChange_AtTheLesserOfTheTwoDerivatives(int fair, int hypothetical, int effective, int ineffective, int? ratioOrNull, bool? within)
    {
        var split = FxHedgeEffectiveness.Split(FxHedgePurposes.CashFlowHedge, fair, hypothetical);

        Assert.Equal(effective, split.Effective);
        Assert.Equal(ineffective, split.Ineffective);
        Assert.Equal(within, split.WithinCorridor);
        Assert.Equal(ratioOrNull is null ? null : Math.Round(Math.Abs((decimal)fair) / Math.Abs((decimal)hypothetical) * 100m, 2, MidpointRounding.AwayFromZero), split.OffsetRatio);
    }

    private static FxDerivativeTerms Terms(string instrument) =>
        new(instrument, 100_000m, 0.94m, 0.93m, 0.01m, null, null, ValueDate, Maturity);
}
