// <copyright file="BidScoringCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs.Scoring;

namespace FatturaFacile.UnitTests.Domain.Buying.Rfqs;

public sealed class BidScoringCalculatorTests
{
    private readonly Guid _line = Guid.NewGuid();

    [Fact]
    public void Score_ReturnsTheEmptyResultWithoutBidsOrLines()
    {
        var noBids = BidScoringCalculator.Score([_line], [], EvaluationWeights.Default);
        var noLines = BidScoringCalculator.Score([], [Bid(10m, 5, 80m)], EvaluationWeights.Default);

        Assert.Same(ScoringMatrixResult.Empty, noBids);
        Assert.Same(ScoringMatrixResult.Empty, noLines);
    }

    [Fact]
    public void Score_RanksTheCheaperAndFasterBidFirst()
    {
        var cheap = Bid(10m, 5, 80m);
        var dear = Bid(20m, 10, 60m);

        var result = BidScoringCalculator.Score([_line], [cheap, dear], EvaluationWeights.Default);

        Assert.Equal(97m, result.BidsById[cheap.BidId].WeightedOverallScore);
        Assert.Equal(51.5m, result.BidsById[dear.BidId].WeightedOverallScore);
        Assert.Equal(cheap.BidId, result.HighestScoreBidId);
        Assert.Equal(cheap.BidId, result.LowestTotalCostBidId);
        var cheapLine = result.BidsById[cheap.BidId].LinesByRfqLineId[_line];
        Assert.True(cheapLine.IsLowestPrice);
        Assert.True(cheapLine.IsFastestDelivery);
        Assert.True(cheapLine.IsHighestScore);
        Assert.Equal(50m, result.BidsById[dear.BidId].LinesByRfqLineId[_line].PriceScore);
        Assert.False(result.BidsById[dear.BidId].LinesByRfqLineId[_line].IsLowestPrice);
    }

    [Fact]
    public void Score_AppliesTheDiscountAndTheExchangeRate()
    {
        var bid = Bid(100m, 5, 75m) with
        {
            ExchangeRateToRfq = 2m,
            Lines = [new BidLineInput(Guid.NewGuid(), _line, IsNoBid: false, QuotedQuantity: 3m, UnitPrice: 100m, DiscountPercent: 10m, LeadTimeDays: 5)],
        };

        var result = BidScoringCalculator.Score([_line], [bid], EvaluationWeights.Default).BidsById[bid.BidId];

        Assert.Equal(270m, result.TotalNetAmount);
        var line = result.LinesByRfqLineId[_line];
        Assert.Equal(90m, line.NetUnitPrice);
        Assert.Equal(180m, line.NormalizedNetUnitPrice);
        Assert.Equal(540m, line.NormalizedLineTotalNet);
        Assert.Equal(540m, result.NormalizedLandedCost);
    }

    [Fact]
    public void Score_IgnoresABidThatQuotedNothing()
    {
        var quoted = Bid(10m, 5, 80m);
        var passed = Bid(10m, 5, 80m) with
        {
            Lines = [new BidLineInput(Guid.NewGuid(), _line, IsNoBid: true, QuotedQuantity: 0m, UnitPrice: 0m, DiscountPercent: 0m, LeadTimeDays: 0)],
        };

        var result = BidScoringCalculator.Score([_line], [passed, quoted], EvaluationWeights.Default);

        Assert.Equal(0m, result.BidsById[passed.BidId].WeightedOverallScore);
        Assert.Equal(0, result.BidsById[passed.BidId].QuotedLineCount);
        Assert.Equal(quoted.BidId, result.HighestScoreBidId);
        Assert.True(result.BidsById[passed.BidId].LinesByRfqLineId[_line].IsNoBid);
    }

    [Fact]
    public void Score_ScoresZeroPricesAndZeroLeadTimes()
    {
        var free = Bid(0m, 0, 75m);
        var paid = Bid(10m, 4, 75m);

        var result = BidScoringCalculator.Score([_line], [free, paid], EvaluationWeights.Default);

        Assert.Equal(100m, result.BidsById[free.BidId].LinesByRfqLineId[_line].PriceScore);
        Assert.Equal(0m, result.BidsById[paid.BidId].LinesByRfqLineId[_line].PriceScore);
        Assert.Equal(100m, result.BidsById[free.BidId].LinesByRfqLineId[_line].LeadTimeScore);
        Assert.Equal(20m, result.BidsById[paid.BidId].LinesByRfqLineId[_line].LeadTimeScore);
    }

    [Fact]
    public void Score_CountsThePaymentTermsWhenTheyAreWeighted()
    {
        var net30 = Bid(10m, 5, 100m) with { PaymentTermsDays = 30 };
        var net60 = Bid(10m, 5, 100m) with { PaymentTermsDays = 60 };
        var weights = EvaluationWeights.Create(40, 20, 10, 30);

        var result = BidScoringCalculator.Score([_line], [net30, net60], weights);

        Assert.Equal(50m, result.BidsById[net30.BidId].PaymentTermsScore);
        Assert.Equal(100m, result.BidsById[net60.BidId].PaymentTermsScore);
        Assert.Equal(net60.BidId, result.HighestScoreBidId);
    }

    [Fact]
    public void Score_PrefersTheLowerCostWhenTheScoresTie()
    {
        var first = Bid(10m, 5, 75m);
        var second = Bid(10m, 5, 75m) with { ShippingCost = 0m, OtherLandedCharges = 0m };
        var weights = EvaluationWeights.Create(0, 0, 100, 0);

        var result = BidScoringCalculator.Score([_line], [first, second], weights);

        Assert.Equal(result.BidsById[first.BidId].WeightedOverallScore, result.BidsById[second.BidId].WeightedOverallScore);
        Assert.NotNull(result.HighestScoreBidId);
    }

    [Fact]
    public void Score_FallsBackToPartialBidsWhenNobodyCoversEveryLine()
    {
        var other = Guid.NewGuid();
        var bid = Bid(10m, 5, 80m);

        var result = BidScoringCalculator.Score([_line, other], [bid], EvaluationWeights.Default);

        Assert.False(result.BidsById[bid.BidId].CoversAllLines);
        Assert.Equal(bid.BidId, result.LowestTotalCostBidId);
        Assert.Equal(bid.BidId, result.HighestScoreBidId);
        Assert.Equal(54.5m, result.BidsById[bid.BidId].WeightedOverallScore);
    }

    [Fact]
    public void Score_UsesAnExchangeRateOfOneWhenItIsNotPositive()
    {
        var bid = Bid(10m, 5, 75m) with { ExchangeRateToRfq = 0m };

        var result = BidScoringCalculator.Score([_line], [bid], EvaluationWeights.Default).BidsById[bid.BidId];

        Assert.Equal(10m, result.NormalizedLandedCost);
    }

    private BidHeaderInput Bid(decimal unitPrice, int leadTime, decimal rating) => new()
    {
        BidId = Guid.NewGuid(),
        SupplierId = Guid.NewGuid(),
        SupplierRatingScore = rating,
        Lines = [new BidLineInput(Guid.NewGuid(), _line, IsNoBid: false, QuotedQuantity: 1m, UnitPrice: unitPrice, DiscountPercent: 0m, LeadTimeDays: leadTime)],
    };
}
