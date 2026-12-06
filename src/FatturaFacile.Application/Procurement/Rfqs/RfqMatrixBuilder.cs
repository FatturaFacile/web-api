// <copyright file="RfqMatrixBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs.Scoring;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the side-by-side bid comparison matrix of an RFQ (Laravel "GetBidComparisonMatrixHandler"): the bids as columns
/// ranked by score, the RFQ lines as rows with one cell per bid, and the recommended awards. While the bids are sealed only the
/// invitations show, without any price.
/// </summary>
public static class RfqMatrixBuilder
{
    private const string DefaultCurrency = "EUR";

    /// <summary>
    /// Builds the matrix.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="now">The current instant (bids are sealed until the deadline).</param>
    /// <param name="scoring">The scored bids.</param>
    /// <param name="invitations">The invitations.</param>
    /// <param name="suppliers">The suppliers by identifier.</param>
    /// <returns>The matrix.</returns>
    public static IReadOnlyDictionary<string, object?> Build(
        Rfq rfq,
        DateTime now,
        RfqScoringContext scoring,
        IReadOnlyList<RfqInvitation> invitations,
        IReadOnlyDictionary<Guid, Supplier> suppliers)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(scoring);
        ArgumentNullException.ThrowIfNull(invitations);
        ArgumentNullException.ThrowIfNull(suppliers);
        var sealedNow = rfq.IsSealedAt(now);
        var columns = sealedNow ? SealedColumns(scoring, invitations, suppliers) : OpenColumns(scoring, suppliers);
        Dictionary<Guid, Dictionary<string, object?>> bestPrice = [];
        Dictionary<Guid, Dictionary<string, object?>> bestScore = [];
        var rows = sealedNow ? SealedRows(scoring) : OpenRows(scoring, columns, out bestPrice, out bestScore);
        var splits = SplitsOf(scoring, bestPrice, bestScore);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["rfq_id"] = rfq.Id,
            ["rfq_number"] = rfq.RfqNumber,
            ["title"] = rfq.Title,
            ["status"] = rfq.Status,
            ["currency_code"] = string.IsNullOrEmpty(rfq.Currency) ? DefaultCurrency : rfq.Currency.ToUpperInvariant(),
            ["submission_deadline"] = rfq.EffectiveDeadline(),
            ["sealed_bidding"] = sealedNow || rfq.SealedBidding,
            ["is_sealed"] = sealedNow,
            ["can_award"] = !sealedNow && RfqStatuses.CanBeAwarded(rfq.Status) && columns.Count > 0,
            ["evaluation_weights"] = rfq.Weights().ToMap(),
            ["invitations"] = Invitations(invitations, suppliers, scoring.Ratings),
            ["columns"] = columns,
            ["rows"] = rows,
            ["recommendations"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["lowest_total_cost_bid_id"] = sealedNow ? null : scoring.Matrix.LowestTotalCostBidId,
                ["highest_score_bid_id"] = sealedNow ? null : scoring.Matrix.HighestScoreBidId,
                ["optimal_split_line_awards"] = splits.Optimal,
                ["lowest_price_split_line_awards"] = splits.LowestPrice,
            },
        };
    }

    private static string? Text(decimal? value, int scale) => ProcurementDecimal.Text(value, scale);

    private static decimal RatingOf(IReadOnlyDictionary<Guid, decimal> ratings, Guid supplierId) =>
        ratings.GetValueOrDefault(supplierId, SupplierRatingResolver.DefaultScore);

    private static List<Dictionary<string, object?>> Invitations(
        IReadOnlyList<RfqInvitation> rows,
        IReadOnlyDictionary<Guid, Supplier> suppliers,
        IReadOnlyDictionary<Guid, decimal> ratings)
    {
        var ordered = rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id);
        return [.. ordered.Select(i => InvitationRow(i, suppliers.GetValueOrDefault(i.SupplierId), RatingOf(ratings, i.SupplierId)))];
    }

    private static Dictionary<string, object?> InvitationRow(RfqInvitation invitation, Supplier? supplier, decimal rating) => new(StringComparer.Ordinal)
    {
        ["id"] = invitation.Id,
        ["supplier_id"] = invitation.SupplierId,
        ["supplier_name"] = supplier?.CompanyName ?? string.Empty,
        ["supplier_rating_score"] = Text(rating, 2),
        ["status"] = invitation.Status,
        ["invited_at"] = invitation.InvitedAt,
        ["first_viewed_at"] = invitation.FirstViewedAt,
        ["submitted_at"] = invitation.SubmittedAt,
        ["declined_reason"] = invitation.DeclinedReason,
        ["notified_outcome_at"] = invitation.NotifiedOutcomeAt,
    };

    private static List<Dictionary<string, object?>> OpenColumns(RfqScoringContext scoring, IReadOnlyDictionary<Guid, Supplier> suppliers)
    {
        var bids = scoring.Bids.ToDictionary(b => b.Id);
        var ranked = scoring.Matrix.BidsById.Values.OrderByDescending(r => r.WeightedOverallScore).ThenBy(r => r.NormalizedTotalCostOfOwnership);
        return [.. ranked.Select(r => OpenColumn(bids[r.BidId], r, suppliers.GetValueOrDefault(r.SupplierId), scoring))];
    }

    private static Dictionary<string, object?> OpenColumn(RfqBid bid, BidScoreResult result, Supplier? supplier, RfqScoringContext scoring) =>
        new(StringComparer.Ordinal)
        {
            ["bid_id"] = bid.Id,
            ["supplier_id"] = bid.SupplierId,
            ["supplier_name"] = supplier?.CompanyName ?? string.Empty,
            ["supplier_code"] = supplier?.SupplierCode ?? string.Empty,
            ["supplier_rating_grade"] = supplier?.Rating,
            ["supplier_rating_score"] = Text(RatingOf(scoring.Ratings, bid.SupplierId), 2),
            ["quote_reference"] = bid.QuoteReference,
            ["currency_code"] = bid.Currency,
            ["exchange_rate_to_rfq"] = Text(bid.ExchangeRateToRfq, 6),
            ["payment_terms_days"] = bid.PaymentTermsDays,
            ["incoterms"] = bid.Incoterms,
            ["shipping_cost"] = Text(bid.ShippingCost, 4),
            ["customs_duty_percent"] = Text(bid.CustomsDutyPercent, 4),
            ["insurance_cost"] = Text(bid.InsuranceCost, 4),
            ["other_landed_charges"] = Text(bid.OtherLandedCharges, 4),
            ["valid_until"] = bid.ValidUntil,
            ["general_notes"] = bid.Notes,
            ["total_net_amount"] = Text(result.TotalNetAmount, 4),
            ["total_landed_cost"] = Text(result.TotalLandedCost, 4),
            ["normalized_landed_cost"] = Text(result.NormalizedLandedCost, 4),
            ["financing_cost"] = Text(result.CostBreakdown.FinancingCost, 4),
            ["total_cost_of_ownership"] = Text(result.CostBreakdown.TotalCostOfOwnership, 4),
            ["normalized_total_cost_of_ownership"] = Text(result.NormalizedTotalCostOfOwnership, 4),
            ["payment_terms_score"] = Text(result.PaymentTermsScore, 2),
            ["cost_breakdown"] = Breakdown(result.CostBreakdown),
            ["weighted_overall_score"] = Text(result.WeightedOverallScore, 2),
            ["quoted_line_count"] = result.QuotedLineCount,
            ["covers_all_lines"] = result.CoversAllLines,
            ["is_lowest_total_cost"] = scoring.Matrix.LowestTotalCostBidId == bid.Id,
            ["is_highest_score"] = scoring.Matrix.HighestScoreBidId == bid.Id,
            ["status"] = bid.Status,
            ["submitted_at"] = bid.SubmittedAt,
        };

    private static Dictionary<string, object?> Breakdown(BidCostBreakdown costs) => new(StringComparer.Ordinal)
    {
        ["net_amount"] = Text(costs.NetAmount, 4),
        ["shipping_cost"] = Text(costs.ShippingCost, 4),
        ["insurance_cost"] = Text(costs.InsuranceCost, 4),
        ["customs_duty"] = Text(costs.CustomsDuty, 4),
        ["other_landed_charges"] = Text(costs.OtherLandedCharges, 4),
        ["landed_cost"] = Text(costs.LandedCost, 4),
        ["financing_cost"] = Text(costs.FinancingCost, 4),
        ["total_cost_of_ownership"] = Text(costs.TotalCostOfOwnership, 4),
    };

    private static List<Dictionary<string, object?>> SealedColumns(
        RfqScoringContext scoring,
        IReadOnlyList<RfqInvitation> rows,
        IReadOnlyDictionary<Guid, Supplier> suppliers)
    {
        var bySupplier = scoring.Bids.GroupBy(b => b.SupplierId).ToDictionary(g => g.Key, g => g.Last());
        var ordered = rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id);
        return [.. ordered.Select(i => SealedColumn(i, bySupplier.GetValueOrDefault(i.SupplierId), suppliers.GetValueOrDefault(i.SupplierId), scoring))];
    }

    private static Dictionary<string, object?> SealedColumn(RfqInvitation invitation, RfqBid? bid, Supplier? supplier, RfqScoringContext scoring) => new(StringComparer.Ordinal)
    {
        ["bid_id"] = bid?.Id,
        ["supplier_id"] = invitation.SupplierId,
        ["supplier_name"] = supplier?.CompanyName ?? string.Empty,
        ["supplier_code"] = supplier?.SupplierCode ?? string.Empty,
        ["supplier_rating_grade"] = supplier?.Rating,
        ["supplier_rating_score"] = Text(RatingOf(scoring.Ratings, invitation.SupplierId), 2),
        ["quote_reference"] = null,
        ["currency_code"] = null,
        ["exchange_rate_to_rfq"] = null,
        ["payment_terms_days"] = null,
        ["incoterms"] = null,
        ["shipping_cost"] = null,
        ["valid_until"] = null,
        ["general_notes"] = null,
        ["total_net_amount"] = null,
        ["total_landed_cost"] = null,
        ["normalized_landed_cost"] = null,
        ["customs_duty_percent"] = null,
        ["insurance_cost"] = null,
        ["other_landed_charges"] = null,
        ["financing_cost"] = null,
        ["total_cost_of_ownership"] = null,
        ["normalized_total_cost_of_ownership"] = null,
        ["payment_terms_score"] = null,
        ["cost_breakdown"] = null,
        ["weighted_overall_score"] = null,
        ["quoted_line_count"] = bid is null ? 0 : scoring.BidLines.GetValueOrDefault(bid.Id, []).Count(l => !l.IsNoBid),
        ["covers_all_lines"] = false,
        ["is_lowest_total_cost"] = false,
        ["is_highest_score"] = false,
        ["status"] = invitation.Status,
        ["submitted_at"] = bid?.SubmittedAt,
        ["is_redacted"] = true,
    };

    private static List<Dictionary<string, object?>> SealedRows(RfqScoringContext scoring) =>
        [.. scoring.Lines.OrderBy(l => l.LineNumber).Select(SealedRow)];

    private static Dictionary<string, object?> SealedRow(RfqLine line)
    {
        var row = LineFields(line);
        row["awarded_supplier_id"] = null;
        row["awarded_bid_line_id"] = null;
        row["generated_purchase_order_id"] = null;
        row["best_unit_price"] = null;
        row["recommended_bid_line_id"] = null;
        row["cells"] = new List<Dictionary<string, object?>>();
        return row;
    }

    private static Dictionary<string, object?> LineFields(RfqLine line) => new(StringComparer.Ordinal)
    {
        ["rfq_line_id"] = line.Id,
        ["line_number"] = line.LineNumber,
        ["item_id"] = line.ItemId,
        ["custom_item_code"] = line.CustomItemCode ?? line.InternalSku,
        ["description"] = line.Description,
        ["technical_specifications"] = line.TechnicalSpecifications,
        ["quantity"] = Text(line.Quantity, 4),
        ["unit_of_measure"] = line.Uom,
        ["target_unit_price"] = Text(line.TargetUnitPrice, 4),
        ["requested_delivery_date"] = line.RequiredByDate,
    };

    private static List<Dictionary<string, object?>> OpenRows(
        RfqScoringContext scoring,
        IReadOnlyList<Dictionary<string, object?>> columns,
        out Dictionary<Guid, Dictionary<string, object?>> bestPrice,
        out Dictionary<Guid, Dictionary<string, object?>> bestScore)
    {
        bestPrice = [];
        bestScore = [];
        var rows = new List<Dictionary<string, object?>>();
        foreach (var line in scoring.Lines.OrderBy(l => l.LineNumber))
        {
            var cells = new List<Dictionary<string, object?>>();
            Dictionary<string, object?>? priceCell = null;
            Dictionary<string, object?>? scoreCell = null;
            foreach (var column in columns)
            {
                var bidId = (Guid)column["bid_id"]!;
                var cell = Cell(scoring, bidId, (Guid)column["supplier_id"]!, line.Id, out var scored);
                cells.Add(cell);
                if (scored is { IsNoBid: false })
                {
                    priceCell ??= scored.IsLowestPrice ? cell : null;
                    scoreCell ??= scored.IsHighestScore ? cell : null;
                }
            }

            var row = LineFields(line);
            row["awarded_supplier_id"] = line.AwardedSupplierId;
            row["awarded_bid_line_id"] = line.AwardedBidLineId;
            row["generated_purchase_order_id"] = line.GeneratedPurchaseOrderId;
            row["best_unit_price"] = priceCell?["normalized_net_unit_price"];
            row["recommended_bid_line_id"] = scoreCell?["supplier_bid_line_id"];
            row["cells"] = cells;
            rows.Add(row);
            if (priceCell is not null)
            {
                bestPrice[line.Id] = priceCell;
            }

            if (scoreCell is not null)
            {
                bestScore[line.Id] = scoreCell;
            }
        }

        return rows;
    }

    private static Dictionary<string, object?> Cell(RfqScoringContext scoring, Guid bidId, Guid supplierId, Guid rfqLineId, out LineScoreResult? scored)
    {
        scored = scoring.Matrix.BidsById.GetValueOrDefault(bidId)?.LinesByRfqLineId.GetValueOrDefault(rfqLineId);
        var bidLine = scoring.BidLines.GetValueOrDefault(bidId)?.FirstOrDefault(l => l.RfqLineId == rfqLineId);
        return scored is null || bidLine is null ? NoBidCell(bidId, supplierId) : QuotedCell(bidId, supplierId, bidLine, scored);
    }

    private static Dictionary<string, object?> QuotedCell(Guid bidId, Guid supplierId, RfqBidLine bidLine, LineScoreResult scored) => new(StringComparer.Ordinal)
    {
        ["bid_id"] = bidId,
        ["supplier_id"] = supplierId,
        ["supplier_bid_line_id"] = bidLine.Id,
        ["is_no_bid"] = scored.IsNoBid,
        ["quoted_quantity"] = Text(bidLine.Quantity, 4),
        ["unit_price"] = Text(bidLine.UnitPrice, 4),
        ["discount_percent"] = Text(bidLine.DiscountPercent, 2),
        ["net_unit_price"] = Text(scored.NetUnitPrice, 4),
        ["line_total_net"] = Text(scored.LineTotalNet, 4),
        ["normalized_net_unit_price"] = Text(scored.NormalizedNetUnitPrice, 4),
        ["normalized_line_total_net"] = Text(scored.NormalizedLineTotalNet, 4),
        ["lead_time_days"] = scored.LeadTimeDays,
        ["promised_delivery_date"] = bidLine.PromisedDeliveryDate,
        ["supplier_notes"] = bidLine.SupplierNotes,
        ["price_score"] = Text(scored.PriceScore, 2),
        ["lead_time_score"] = Text(scored.LeadTimeScore, 2),
        ["supplier_rating_score"] = Text(scored.SupplierRatingScore, 2),
        ["line_weighted_score"] = Text(scored.LineWeightedScore, 2),
        ["is_lowest_price"] = scored.IsLowestPrice,
        ["is_fastest_delivery"] = scored.IsFastestDelivery,
        ["is_highest_score"] = scored.IsHighestScore,
        ["is_awarded"] = bidLine.IsAwarded,
    };

    private static Dictionary<string, object?> NoBidCell(Guid bidId, Guid supplierId) => new(StringComparer.Ordinal)
    {
        ["bid_id"] = bidId,
        ["supplier_id"] = supplierId,
        ["supplier_bid_line_id"] = null,
        ["is_no_bid"] = true,
        ["quoted_quantity"] = null,
        ["unit_price"] = null,
        ["discount_percent"] = null,
        ["net_unit_price"] = null,
        ["line_total_net"] = null,
        ["normalized_net_unit_price"] = null,
        ["normalized_line_total_net"] = null,
        ["lead_time_days"] = null,
        ["promised_delivery_date"] = null,
        ["supplier_notes"] = null,
        ["price_score"] = null,
        ["lead_time_score"] = null,
        ["supplier_rating_score"] = null,
        ["line_weighted_score"] = null,
        ["is_lowest_price"] = false,
        ["is_fastest_delivery"] = false,
        ["is_highest_score"] = false,
        ["is_awarded"] = false,
    };

    private static Splits SplitsOf(
        RfqScoringContext scoring,
        Dictionary<Guid, Dictionary<string, object?>> bestPrice,
        Dictionary<Guid, Dictionary<string, object?>> bestScore)
    {
        var optimal = new List<Dictionary<string, object?>>();
        var lowest = new List<Dictionary<string, object?>>();
        foreach (var line in scoring.Lines.OrderBy(l => l.LineNumber))
        {
            if (bestScore.TryGetValue(line.Id, out var score))
            {
                optimal.Add(Allocation(line.Id, score));
            }

            if (bestPrice.TryGetValue(line.Id, out var price))
            {
                lowest.Add(Allocation(line.Id, price));
            }
        }

        return new Splits(optimal, lowest);
    }

    private static Dictionary<string, object?> Allocation(Guid rfqLineId, Dictionary<string, object?> cell) => new(StringComparer.Ordinal)
    {
        ["rfq_line_id"] = rfqLineId,
        ["supplier_bid_line_id"] = cell["supplier_bid_line_id"],
        ["supplier_id"] = cell["supplier_id"],
        ["bid_id"] = cell["bid_id"],
    };

    private sealed record Splits(List<Dictionary<string, object?>> Optimal, List<Dictionary<string, object?>> LowestPrice);
}
