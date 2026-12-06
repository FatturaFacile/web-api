// <copyright file="RfqScoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqScoringTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void InputOf_CopiesTheTermsOfTheBidAndTheScoringConstants()
    {
        var bid = Bid(rate: 1.25m, lead: 7, payment: 45, shipping: 5m);
        var plain = BidLine(bid, lead: null);
        var quick = BidLine(bid, lead: 3);
        var negative = BidLine(bid, lead: -2);

        var input = RfqScoring.InputOf(bid, [plain, quick, negative], 66.5m);

        Assert.Equal((bid.Id, bid.SupplierId, 1.25m, 5m, 66.5m), (input.BidId, input.SupplierId, input.ExchangeRateToRfq, input.ShippingCost, input.SupplierRatingScore));
        Assert.Equal((2m, 1m, 3m, 45), (input.CustomsDutyPercent, input.InsuranceCost, input.OtherLandedCharges, input.PaymentTermsDays));
        Assert.Equal((RfqScoring.CostOfCapitalAnnualPercent, RfqScoring.ReferencePaymentTermsDays), (input.CostOfCapitalAnnualPercent, input.ReferencePaymentTermsDays));
        Assert.Equal((8m, 30), (RfqScoring.CostOfCapitalAnnualPercent, RfqScoring.ReferencePaymentTermsDays));
        Assert.Equal([7, 3, 0], input.Lines.Select(l => l.LeadTimeDays));
        Assert.Equal([plain.Id, quick.Id, negative.Id], input.Lines.Select(l => l.BidLineId));
        Assert.Equal((plain.RfqLineId, false, 5m, 10m, 0m), (input.Lines[0].RfqLineId, input.Lines[0].IsNoBid, input.Lines[0].QuotedQuantity, input.Lines[0].UnitPrice, input.Lines[0].DiscountPercent));
    }

    [Fact]
    public void InputOf_FallsBackToAnExchangeRateOfOneAndALeadTimeOfZero()
    {
        var bid = Bid(rate: 0m, lead: null, payment: 0, shipping: 0m);
        var line = BidLine(bid, lead: null);

        var input = RfqScoring.InputOf(bid, [line], 75m);

        Assert.Equal(1m, input.ExchangeRateToRfq);
        Assert.Equal(0, input.PaymentTermsDays);
        Assert.Equal(0, Assert.Single(input.Lines).LeadTimeDays);
    }

    [Fact]
    public void InputOf_RejectsMissingArguments()
    {
        var bid = Bid(rate: 1m, lead: null, payment: 30, shipping: 0m);

        Assert.Throws<ArgumentNullException>(() => RfqScoring.InputOf(null!, [], 75m));
        Assert.Throws<ArgumentNullException>(() => RfqScoring.InputOf(bid, null!, 75m));
    }

    [Fact]
    public async Task ScoreAsync_ScoresOnlyTheEvaluatableBids()
    {
        var (rfq, a, b, line) = await SeedAsync();
        var submitted = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 90m, 5));
        _ = _harness.AddBid(rfq, b, InvitationStatuses.BidDraft, new RfqQuote(line, 80m, 3));

        var context = await Scoring().ScoreAsync(rfq, [], CancellationToken.None);

        Assert.Equal([submitted.Id], context.Bids.Select(x => x.Id));
        Assert.Equal([line.Id], context.Lines.Select(x => x.Id));
        Assert.Equal([submitted.Id], context.BidLines.Keys);
        Assert.Equal([submitted.Id], context.Matrix.BidsById.Keys);
        Assert.Equal(submitted.Id, context.Matrix.LowestTotalCostBidId);
        Assert.Equal(submitted.Id, context.Matrix.HighestScoreBidId);
        Assert.Equal(82.5m, context.Ratings[a.Id]);
        Assert.False(context.Ratings.ContainsKey(b.Id));
    }

    [Fact]
    public async Task ScoreAsync_RatesTheExtraSuppliersToo()
    {
        var (rfq, a, b, _) = await SeedAsync();

        var context = await Scoring().ScoreAsync(rfq, [a.Id, b.Id, Guid.NewGuid()], CancellationToken.None);

        Assert.Empty(context.Bids);
        Assert.Empty(context.Matrix.BidsById);
        Assert.Null(context.Matrix.HighestScoreBidId);
        Assert.Equal(2, context.Ratings.Count);
        Assert.Equal((82.5m, 82.5m), (context.Ratings[a.Id], context.Ratings[b.Id]));
    }

    [Fact]
    public async Task ScoreAsync_ScoresRevisedBidsToo()
    {
        var (rfq, a, b, line) = await SeedAsync();
        var first = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 90m, 5));
        var second = _harness.AddBid(rfq, b, InvitationStatuses.BidRevised, new RfqQuote(line, 80m, 3));

        var context = await Scoring().ScoreAsync(rfq, [], CancellationToken.None);

        Assert.Equal(new[] { first.Id, second.Id }.Order(), context.Bids.Select(x => x.Id).Order());
        Assert.Equal(2, context.Matrix.BidsById.Count);
        Assert.Equal(second.Id, context.Matrix.LowestTotalCostBidId);
    }

    [Fact]
    public async Task ScoreAsync_RejectsMissingArguments()
    {
        var (rfq, _, _, _) = await SeedAsync();
        var scoring = Scoring();

        await Assert.ThrowsAsync<ArgumentNullException>(() => scoring.ScoreAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => scoring.ScoreAsync(rfq, null!, CancellationToken.None));
    }

    [Fact]
    public async Task SynchronizeAsync_StoresTheTotalsAndTheScoresOnTheBidsAndTheirLines()
    {
        var (rfq, a, b, line) = await SeedAsync();
        var winner = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 90m, 5));
        var loser = _harness.AddBid(rfq, b, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 100m, 10));
        var winnerLine = _harness.Repository<RfqBidLine>().Items.Single(l => l.SupplierQuoteId == winner.Id);
        var orphan = new RfqBidLine(loser.Id, Guid.NewGuid(), isNoBid: false, 1m, 5m, 0m);
        _harness.Repository<RfqBidLine>().Items.Add(orphan);

        var context = await Scoring().SynchronizeAsync(rfq, CancellationToken.None);

        var result = context.Matrix.BidsById[winner.Id];
        Assert.Equal(result.WeightedOverallScore, winner.WeightedOverallScore);
        Assert.Equal((result.TotalNetAmount, result.TotalLandedCost), (winner.TotalNetAmount, winner.TotalLandedCost));
        Assert.Equal(result.CostBreakdown.TotalCostOfOwnership, winner.TotalCostOfOwnership);
        Assert.True(winner.WeightedOverallScore > loser.WeightedOverallScore);
        Assert.Equal(result.LinesByRfqLineId[line.Id].LineWeightedScore, winnerLine.LineWeightedScore);
        Assert.Equal((90m, 450m, 22m, 5), (winnerLine.NetUnitPrice, winnerLine.LineTotalNet, winnerLine.TaxRate, winnerLine.LeadTimeDays));
        Assert.Null(orphan.LineWeightedScore);
    }

    [Fact]
    public async Task SynchronizeAsync_LeavesTheBidsAloneWhenTheRfqHasNoLinesToScoreAgainst()
    {
        var (rfq, a, _, line) = await SeedAsync();
        var bid = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 90m, 5));
        _ = _harness.Repository<RfqLine>().Items.Remove(line);

        var context = await Scoring().SynchronizeAsync(rfq, CancellationToken.None);

        Assert.Empty(context.Matrix.BidsById);
        Assert.Null(bid.WeightedOverallScore);
    }

    [Fact]
    public Task SynchronizeAsync_RejectsAMissingRfq() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Scoring().SynchronizeAsync(null!, CancellationToken.None));

    private static RfqBid Bid(decimal rate, int? lead, int payment, decimal shipping)
    {
        var bid = new RfqBid(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        bid.Revise(new RfqBidHeader(null, new DateOnly(2026, 12, 1), null, "EUR", rate, payment, null, shipping, 2m, 1m, 3m, lead, InvitationStatuses.BidSubmittedStatus, null, null, null, null));
        return bid;
    }

    private static RfqBidLine BidLine(RfqBid bid, int? lead)
    {
        var line = new RfqBidLine(bid.Id, Guid.NewGuid(), isNoBid: false, 5m, 10m, 0m);
        line.SetPricing(10m, 50m, 22m, lead, null, null);
        return line;
    }

    private RfqScoring Scoring() => _harness.Service<RfqScoring>();

    private async Task<(Rfq Rfq, Supplier A, Supplier B, RfqLine Line)> SeedAsync()
    {
        var a = _harness.AddOrderableSupplier("SUP-A");
        var b = _harness.AddOrderableSupplier("SUP-B");
        var rfq = await _harness.PublishRfqAsync(a, b);
        return (rfq, a, b, _harness.Repository<RfqLine>().Items.Single());
    }
}
