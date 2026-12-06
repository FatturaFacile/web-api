// <copyright file="RfqScoring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs.Scoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Scores the bids of an RFQ and stores the scores (Laravel "BidScoringInputFactory" and "RfqScoreSynchronizer").
/// </summary>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
/// <param name="ratings">The supplier rating resolver.</param>
public sealed class RfqScoring(
    IRepository<RfqLine> lines,
    IRepository<RfqBid> bids,
    IRepository<RfqBidLine> bidLines,
    SupplierRatingResolver ratings)
{
    /// <summary>
    /// The annual cost of capital (percent) that prices the payment terms ("RFQ_COST_OF_CAPITAL_ANNUAL_PERCENT" of Laravel).
    /// </summary>
    public const decimal CostOfCapitalAnnualPercent = 8m;

    /// <summary>
    /// The payment terms (days) the bids are compared against ("RFQ_REFERENCE_PAYMENT_TERMS_DAYS" of Laravel).
    /// </summary>
    public const int ReferencePaymentTermsDays = 30;

    /// <summary>
    /// Builds the scoring input of a bid.
    /// </summary>
    /// <param name="bid">The bid.</param>
    /// <param name="lines">The bid lines.</param>
    /// <param name="ratingScore">The rating score of the supplier.</param>
    /// <returns>The input.</returns>
    public static BidHeaderInput InputOf(RfqBid bid, IReadOnlyList<RfqBidLine> lines, decimal ratingScore)
    {
        ArgumentNullException.ThrowIfNull(bid);
        ArgumentNullException.ThrowIfNull(lines);
        return new BidHeaderInput
        {
            BidId = bid.Id,
            SupplierId = bid.SupplierId,
            ExchangeRateToRfq = bid.ExchangeRateToRfq > 0m ? bid.ExchangeRateToRfq : 1m,
            ShippingCost = bid.ShippingCost,
            SupplierRatingScore = ratingScore,
            Lines = [.. lines.Select(l => new BidLineInput(l.Id, l.RfqLineId, l.IsNoBid, l.Quantity, l.UnitPrice, l.DiscountPercent, Math.Max(0, l.LeadTimeDays ?? bid.LeadTimeDays ?? 0)))],
            CustomsDutyPercent = bid.CustomsDutyPercent,
            InsuranceCost = bid.InsuranceCost,
            OtherLandedCharges = bid.OtherLandedCharges,
            PaymentTermsDays = Math.Max(0, bid.PaymentTermsDays),
            CostOfCapitalAnnualPercent = CostOfCapitalAnnualPercent,
            ReferencePaymentTermsDays = ReferencePaymentTermsDays,
        };
    }

    /// <summary>
    /// Scores the evaluatable bids of an RFQ without storing anything.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="extraSupplierIds">Suppliers whose rating is needed besides the bidders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bids, the ratings and the scores.</returns>
    public Task<RfqScoringContext> ScoreAsync(Rfq rfq, IEnumerable<Guid> extraSupplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(extraSupplierIds);
        return ScoreCoreAsync(rfq, [.. extraSupplierIds], cancellationToken);
    }

    /// <summary>
    /// Scores the evaluatable bids and stores the totals and the scores on the bids and their lines.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scores.</returns>
    public Task<RfqScoringContext> SynchronizeAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        return SynchronizeCoreAsync(rfq, cancellationToken);
    }

    private async Task<RfqScoringContext> SynchronizeCoreAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        var context = await ScoreCoreAsync(rfq, [], cancellationToken).ConfigureAwait(false);
        var trackedBids = await TrackedEntities.LoadAsync(bids, context.Bids.Select(b => b.Id), cancellationToken).ConfigureAwait(false);
        foreach (var bid in trackedBids)
        {
            if (!context.Matrix.BidsById.TryGetValue(bid.Id, out var result))
            {
                continue;
            }

            bid.SetTotals(result.TotalNetAmount, result.TotalLandedCost, result.CostBreakdown.FinancingCost, result.CostBreakdown.TotalCostOfOwnership);
            bid.SetScore(result.WeightedOverallScore);
            bids.Update(bid);
            var ids = context.BidLines.GetValueOrDefault(bid.Id, []).Select(l => l.Id);
            foreach (var line in await TrackedEntities.LoadAsync(bidLines, ids, cancellationToken).ConfigureAwait(false))
            {
                if (result.LinesByRfqLineId.TryGetValue(line.RfqLineId, out var scored))
                {
                    line.SetPricing(scored.NetUnitPrice, scored.LineTotalNet, line.TaxRate, line.LeadTimeDays, line.PromisedDeliveryDate, line.SupplierNotes);
                    line.SetScore(scored.LineWeightedScore);
                    bidLines.Update(line);
                }
            }
        }

        return context;
    }

    private async Task<RfqScoringContext> ScoreCoreAsync(Rfq rfq, List<Guid> extraSupplierIds, CancellationToken cancellationToken)
    {
        var rfqLines = await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        var evaluatable = (await bids.ListAsync(b => b.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false))
            .Where(b => InvitationStatuses.IsEvaluatableBid(b.Status))
            .OrderBy(b => b.CreatedAt)
            .ThenBy(b => b.Id)
            .ToList();
        List<Guid> bidIds = [.. evaluatable.Select(b => b.Id)];
        var lineRows = (await bidLines.ListAsync(l => bidIds.Contains(l.SupplierQuoteId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.SupplierQuoteId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<RfqBidLine>)[.. g.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)]);
        var supplierIds = evaluatable.Select(b => b.SupplierId).Concat(extraSupplierIds).Distinct().ToList();
        var scores = await ratings.ResolveAsync(supplierIds, cancellationToken).ConfigureAwait(false);
        List<BidHeaderInput> inputs = [.. evaluatable.Select(b => InputOf(b, lineRows.GetValueOrDefault(b.Id, []), scores.GetValueOrDefault(b.SupplierId, SupplierRatingResolver.DefaultScore)))];
        var matrix = BidScoringCalculator.Score([.. rfqLines.Select(l => l.Id)], inputs, rfq.Weights());
        return new RfqScoringContext(rfqLines, evaluatable, lineRows, scores, matrix);
    }
}
