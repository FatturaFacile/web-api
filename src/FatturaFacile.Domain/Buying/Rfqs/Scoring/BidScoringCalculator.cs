// <copyright file="BidScoringCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// Scores the bids of an RFQ line by line and as a whole (Laravel "BidScoringDomainService"): the price score compares the
/// normalized net unit price with the best one, the lead time score with the fastest, the payment score with the longest
/// payment terms; the supplier rating comes from outside. The overall price score of a bid that quotes every line uses its
/// total cost of ownership.
/// </summary>
public static class BidScoringCalculator
{
    private const decimal Full = 100m;

    /// <summary>
    /// Scores the bids.
    /// </summary>
    /// <param name="rfqLineIds">The lines of the RFQ.</param>
    /// <param name="bids">The evaluatable bids.</param>
    /// <param name="weights">The evaluation weights.</param>
    /// <returns>The scores (empty when there is no bid or no line).</returns>
    public static ScoringMatrixResult Score(IReadOnlyList<Guid> rfqLineIds, IReadOnlyList<BidHeaderInput> bids, EvaluationWeights weights)
    {
        ArgumentNullException.ThrowIfNull(rfqLineIds);
        ArgumentNullException.ThrowIfNull(bids);
        ArgumentNullException.ThrowIfNull(weights);
        if (bids.Count == 0 || rfqLineIds.Count == 0)
        {
            return ScoringMatrixResult.Empty;
        }

        var lineSet = rfqLineIds.ToHashSet();
        var prepared = bids.Select(bid => Prepare(bid, lineSet, rfqLineIds.Count)).ToList();
        var minPrice = new Dictionary<Guid, decimal>();
        var minLead = new Dictionary<Guid, int>();
        foreach (var line in prepared.SelectMany(p => p.Lines).Where(l => !l.Input.IsNoBid))
        {
            minPrice[line.Input.RfqLineId] = minPrice.TryGetValue(line.Input.RfqLineId, out var price) ? Math.Min(price, line.NormalizedNetUnitPrice) : line.NormalizedNetUnitPrice;
            minLead[line.Input.RfqLineId] = minLead.TryGetValue(line.Input.RfqLineId, out var lead) ? Math.Min(lead, line.LeadTimeDays) : line.LeadTimeDays;
        }

        var maxPaymentDays = prepared.Max(p => Math.Max(0, p.Bid.PaymentTermsDays));
        var scores = new Dictionary<(Guid Bid, Guid Line), LineScores>();
        var maxLineScore = new Dictionary<Guid, decimal>();
        foreach (var bid in prepared)
        {
            var rating = ScoreMath.Round(Math.Clamp(bid.Bid.SupplierRatingScore, 0m, Full), 2);
            var payment = PaymentTermsScore(maxPaymentDays, bid.Bid.PaymentTermsDays);
            foreach (var line in bid.Lines)
            {
                var key = (bid.Bid.BidId, line.Input.RfqLineId);
                if (line.Input.IsNoBid)
                {
                    scores[key] = new LineScores(0m, 0m, rating, 0m);
                    continue;
                }

                var price = PriceScore(minPrice[line.Input.RfqLineId], line.NormalizedNetUnitPrice);
                var leadTime = LeadTimeScore(minLead[line.Input.RfqLineId], line.LeadTimeDays);
                var weighted = Combine(price, leadTime, rating, payment, weights);
                scores[key] = new LineScores(price, leadTime, rating, weighted);
                maxLineScore[line.Input.RfqLineId] = maxLineScore.TryGetValue(line.Input.RfqLineId, out var best) ? Math.Max(best, weighted) : weighted;
            }
        }

        var minFullCost = prepared.Where(p => p.CoversAllLines).Min(p => (decimal?)p.NormalizedTco);
        return Assemble(prepared, new Aggregates(scores, minPrice, minLead, maxLineScore, minFullCost, maxPaymentDays, rfqLineIds.Count), weights);
    }

    private static ScoringMatrixResult Assemble(List<PreparedBid> prepared, Aggregates totals, EvaluationWeights weights)
    {
        var (scores, minPrice, minLead, maxLineScore, minFullCost, maxPaymentDays, totalLines) = totals;
        var results = new Dictionary<Guid, BidScoreResult>();
        var winners = new Winners();
        foreach (var bid in prepared)
        {
            var rating = ScoreMath.Round(Math.Clamp(bid.Bid.SupplierRatingScore, 0m, Full), 2);
            var payment = PaymentTermsScore(maxPaymentDays, bid.Bid.PaymentTermsDays);
            var lineResults = new Dictionary<Guid, LineScoreResult>();
            var sumPrice = 0m;
            var sumLead = 0m;
            foreach (var line in bid.Lines)
            {
                var id = line.Input.RfqLineId;
                var score = scores[(bid.Bid.BidId, id)];
                var quoted = !line.Input.IsNoBid;
                if (quoted)
                {
                    sumPrice += score.Price;
                    sumLead += score.LeadTime;
                }

                lineResults[id] = new LineScoreResult(
                    bid.Bid.BidId,
                    line.Input.BidLineId,
                    id,
                    line.Input.IsNoBid,
                    line.NetUnitPrice,
                    line.LineTotalNet,
                    line.NormalizedNetUnitPrice,
                    line.NormalizedLineTotalNet,
                    line.LeadTimeDays,
                    score.Price,
                    score.LeadTime,
                    score.Rating,
                    score.Weighted,
                    quoted && minPrice.TryGetValue(id, out var price) && line.NormalizedNetUnitPrice == price,
                    quoted && minLead.TryGetValue(id, out var lead) && line.LeadTimeDays == lead,
                    quoted && maxLineScore.TryGetValue(id, out var best) && score.Weighted == best);
            }

            var overall = bid.QuotedLineCount == 0
                ? 0m
                : OverallScore(bid, minFullCost, (sumPrice, sumLead), totalLines, (rating, payment), weights);
            var result = new BidScoreResult(
                bid.Bid.BidId,
                bid.Bid.SupplierId,
                bid.TotalNet,
                bid.Breakdown.LandedCost,
                bid.NormalizedLanded,
                overall,
                bid.QuotedLineCount,
                bid.CoversAllLines,
                lineResults,
                bid.Breakdown,
                bid.NormalizedTco,
                payment);
            results[bid.Bid.BidId] = result;
            winners.Consider(result, results);
        }

        return new ScoringMatrixResult(results, winners.LowestFullCost ?? winners.LowestAnyCost, winners.HighestFullScore ?? winners.HighestAnyScore);
    }

    private static decimal OverallScore(PreparedBid bid, decimal? minFullCost, (decimal Price, decimal Lead) sums, int totalLines, (decimal Rating, decimal Payment) terms, EvaluationWeights weights)
    {
        var price = bid.CoversAllLines && minFullCost is { } minimum
            ? PriceScore(minimum, bid.NormalizedTco)
            : ScoreMath.Div(sums.Price, totalLines, 2);
        var lead = ScoreMath.Div(sums.Lead, totalLines, 2);
        return Combine(price, lead, terms.Rating, terms.Payment, weights);
    }

    private static PreparedBid Prepare(BidHeaderInput bid, HashSet<Guid> lineSet, int totalLines)
    {
        var rate = bid.ExchangeRateToRfq > 0m ? ScoreMath.Round(bid.ExchangeRateToRfq, 6) : 1m;
        var lines = new List<PreparedLine>();
        var totalNet = 0m;
        var quoted = 0;
        foreach (var line in bid.Lines.Where(l => lineSet.Contains(l.RfqLineId)))
        {
            if (line.IsNoBid)
            {
                lines.Add(new PreparedLine(line, 0m, 0m, 0m, 0m, Math.Max(0, line.LeadTimeDays)));
                continue;
            }

            quoted++;
            var factor = 1m - ScoreMath.Div(ScoreMath.Round(line.DiscountPercent, 2), 100m, 8);
            var netUnit = ScoreMath.Mul(ScoreMath.Round(line.UnitPrice, 4), factor, 4);
            var lineNet = ScoreMath.Mul(netUnit, ScoreMath.Round(line.QuotedQuantity, 4), 4);
            totalNet += lineNet;
            lines.Add(new PreparedLine(line, netUnit, lineNet, ScoreMath.Mul(netUnit, rate, 4), ScoreMath.Mul(lineNet, rate, 4), Math.Max(0, line.LeadTimeDays)));
        }

        var breakdown = BidCostCalculator.Calculate(bid, totalNet);
        return new PreparedBid(bid, lines, ScoreMath.Round(totalNet, 4), breakdown, ScoreMath.Mul(breakdown.LandedCost, rate, 4), ScoreMath.Mul(breakdown.TotalCostOfOwnership, rate, 4), quoted, quoted == totalLines);
    }

    private static decimal PriceScore(decimal min, decimal supplier) =>
        (min <= 0m, supplier <= 0m) switch
        {
            (true, true) => Full,
            (true, false) or (false, true) => 0m,
            _ => ScoreMath.Cap(ScoreMath.Div(min * Full, supplier, 2)),
        };

    private static decimal LeadTimeScore(int min, int supplier)
    {
        if (supplier <= 0)
        {
            return Full;
        }

        var score = min <= 0 ? ScoreMath.Div(Full, supplier + 1, 2) : ScoreMath.Div(min * Full, supplier, 2);
        return ScoreMath.Cap(score);
    }

    private static decimal PaymentTermsScore(int maxDays, int supplierDays) =>
        maxDays <= 0 ? Full : ScoreMath.Cap(ScoreMath.Div(Math.Max(0, supplierDays) * Full, maxDays, 2));

    private static decimal Combine(decimal price, decimal leadTime, decimal rating, decimal payment, EvaluationWeights weights)
    {
        var sum = ScoreMath.Round(price * weights.PriceWeight, 6)
            + ScoreMath.Round(leadTime * weights.LeadTimeWeight, 6)
            + ScoreMath.Round(rating * weights.SupplierRatingWeight, 6)
            + ScoreMath.Round(payment * weights.PaymentTermsWeight, 6);
        return ScoreMath.Div(sum, Full, 2);
    }

    private sealed record Aggregates(Dictionary<(Guid Bid, Guid Line), LineScores> Scores, Dictionary<Guid, decimal> MinPrice, Dictionary<Guid, int> MinLead, Dictionary<Guid, decimal> MaxLineScore, decimal? MinFullCost, int MaxPaymentDays, int TotalLines);

    private sealed record LineScores(decimal Price, decimal LeadTime, decimal Rating, decimal Weighted);

    private sealed record PreparedLine(BidLineInput Input, decimal NetUnitPrice, decimal LineTotalNet, decimal NormalizedNetUnitPrice, decimal NormalizedLineTotalNet, int LeadTimeDays);

    private sealed record PreparedBid(BidHeaderInput Bid, List<PreparedLine> Lines, decimal TotalNet, BidCostBreakdown Breakdown, decimal NormalizedLanded, decimal NormalizedTco, int QuotedLineCount, bool CoversAllLines);

    private sealed class Winners
    {
        public decimal? LowestAnyCostValue { get; private set; }

        public Guid? LowestAnyCost { get; private set; }

        public decimal? LowestFullCostValue { get; private set; }

        public Guid? LowestFullCost { get; private set; }

        public decimal? HighestAnyScoreValue { get; private set; }

        public Guid? HighestAnyScore { get; private set; }

        public decimal? HighestFullScoreValue { get; private set; }

        public Guid? HighestFullScore { get; private set; }

        public void Consider(BidScoreResult result, Dictionary<Guid, BidScoreResult> known)
        {
            if (result.QuotedLineCount == 0)
            {
                return;
            }

            var cost = result.NormalizedTotalCostOfOwnership;
            if (result.CoversAllLines)
            {
                if (LowestFullCostValue is null || cost < LowestFullCostValue)
                {
                    (LowestFullCostValue, LowestFullCost) = (cost, result.BidId);
                }

                if (HighestFullScoreValue is null
                    || result.WeightedOverallScore > HighestFullScoreValue
                    || (result.WeightedOverallScore == HighestFullScoreValue && cost < known[HighestFullScore!.Value].NormalizedTotalCostOfOwnership))
                {
                    (HighestFullScoreValue, HighestFullScore) = (result.WeightedOverallScore, result.BidId);
                }
            }

            if (LowestAnyCostValue is null || cost < LowestAnyCostValue)
            {
                (LowestAnyCostValue, LowestAnyCost) = (cost, result.BidId);
            }

            if (HighestAnyScoreValue is null || result.WeightedOverallScore > HighestAnyScoreValue)
            {
                (HighestAnyScoreValue, HighestAnyScore) = (result.WeightedOverallScore, result.BidId);
            }
        }
    }
}
