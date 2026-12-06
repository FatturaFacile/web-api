// <copyright file="RfqBidAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the bid resources (Laravel "SupplierBidResource" and "SupplierBidLineResource").
/// </summary>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
/// <param name="lookups">The supplier lookups.</param>
public sealed class RfqBidAssembler(IRepository<RfqBid> bids, IRepository<RfqBidLine> bidLines, RfqLookups lookups)
{
    /// <summary>
    /// Maps a bid line.
    /// </summary>
    /// <param name="line">The bid line.</param>
    /// <returns>The resource.</returns>
    public static RfqBidLineDto MapLine(RfqBidLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RfqBidLineDto(
            line.Id,
            line.SupplierQuoteId,
            line.RfqLineId,
            line.IsNoBid,
            ProcurementDecimal.Text(line.Quantity, 4),
            ProcurementDecimal.Text(line.Quantity, 4),
            ProcurementDecimal.Text(line.UnitPrice, 4),
            ProcurementDecimal.Text(line.DiscountPercent, 2),
            ProcurementDecimal.Text(line.NetUnitPrice, 4),
            ProcurementDecimal.Text(line.TaxRate, 2),
            ProcurementDecimal.Text(line.LineTotal, 2),
            ProcurementDecimal.Text(line.LineTotalNet, 4),
            line.LeadTimeDays,
            line.PromisedDeliveryDate,
            line.SupplierNotes,
            ProcurementDecimal.Text(line.LineWeightedScore, 2),
            line.IsAwarded);
    }

    /// <summary>
    /// Maps a bid with its lines.
    /// </summary>
    /// <param name="bid">The bid.</param>
    /// <param name="supplierName">The supplier name.</param>
    /// <param name="lines">The bid lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The resource.</returns>
    public static RfqBidDto Map(RfqBid bid, string? supplierName, IReadOnlyList<RfqBidLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(bid);
        return new RfqBidDto(
            bid.Id,
            bid.RfqId,
            bid.InvitationId,
            bid.SupplierId,
            supplierName,
            bid.QuoteReference,
            bid.QuoteReference,
            bid.QuoteDate,
            bid.ValidUntil,
            bid.Currency,
            bid.Currency,
            ProcurementDecimal.Text(bid.ExchangeRateToRfq, 6),
            bid.PaymentTermsDays,
            bid.Incoterms,
            ProcurementDecimal.Text(bid.ShippingCost, 4),
            ProcurementDecimal.Text(bid.CustomsDutyPercent, 4),
            ProcurementDecimal.Text(bid.InsuranceCost, 4),
            ProcurementDecimal.Text(bid.OtherLandedCharges, 4),
            ProcurementDecimal.Text(bid.FinancingCost, 4),
            ProcurementDecimal.Text(bid.TotalCostOfOwnership, 4),
            bid.LeadTimeDays,
            bid.Status,
            ProcurementDecimal.Text(bid.TotalAmount, 2),
            ProcurementDecimal.Text(bid.TotalNetAmount, 4),
            ProcurementDecimal.Text(bid.TotalLandedCost, 4),
            ProcurementDecimal.Text(bid.WeightedOverallScore, 2),
            bid.Notes,
            bid.QuoteAttachmentFileName,
            bid.SubmittedAt,
            IsRedacted: false,
            lines is null ? null : [.. lines.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Select(MapLine)]);
    }

    /// <summary>
    /// Maps a bid without its prices (the shape of a sealed bidding).
    /// </summary>
    /// <param name="bid">The bid.</param>
    /// <param name="supplierName">The supplier name.</param>
    /// <returns>The resource.</returns>
    public static RfqRedactedBidDto Redact(RfqBid bid, string? supplierName)
    {
        ArgumentNullException.ThrowIfNull(bid);
        return new RfqRedactedBidDto(bid.Id, bid.RfqId, bid.InvitationId, bid.SupplierId, supplierName, bid.Status, bid.SubmittedAt, IsRedacted: true);
    }

    /// <summary>
    /// Loads and maps one bid with its lines and supplier.
    /// </summary>
    /// <param name="bid">The bid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<RfqBidDto> PresentAsync(RfqBid bid, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bid);
        return PresentCoreAsync(bid, cancellationToken);
    }

    /// <summary>
    /// Loads and maps the bids of RFQs, hiding the prices of the RFQs whose bidding is sealed.
    /// </summary>
    /// <param name="rfqs">The RFQs.</param>
    /// <param name="now">The instant the sealing is judged at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bid resources of each RFQ.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<object>>> ByRfqAsync(IReadOnlyList<Rfq> rfqs, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfqs);
        return ByRfqCoreAsync(rfqs, now, cancellationToken);
    }

    /// <summary>
    /// Counts the bids received (submitted, revised, received, awarded or rejected) of RFQs.
    /// </summary>
    /// <param name="rfqIds">The RFQ identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count of each RFQ that has bids.</returns>
    public Task<IReadOnlyDictionary<Guid, int>> CountReceivedAsync(IReadOnlyList<Guid> rfqIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfqIds);
        return CountReceivedCoreAsync(rfqIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, int>> CountReceivedCoreAsync(IReadOnlyList<Guid> rfqIds, CancellationToken cancellationToken)
    {
        var rows = await bids.ListAsync(b => rfqIds.Contains(b.RfqId), cancellationToken).ConfigureAwait(false);
        return rows
            .Where(b => InvitationStatuses.IsEvaluatableBid(b.Status))
            .GroupBy(b => b.RfqId)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    private async Task<RfqBidDto> PresentCoreAsync(RfqBid bid, CancellationToken cancellationToken)
    {
        var lines = await bidLines.ListAsync(l => l.SupplierQuoteId == bid.Id, cancellationToken).ConfigureAwait(false);
        var supplier = (await lookups.SuppliersAsync([bid.SupplierId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(bid.SupplierId);
        return Map(bid, supplier?.CompanyName, lines);
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<object>>> ByRfqCoreAsync(IReadOnlyList<Rfq> rfqs, DateTime now, CancellationToken cancellationToken)
    {
        var rfqIds = rfqs.Select(r => r.Id).ToList();
        var rows = await bids.ListAsync(b => rfqIds.Contains(b.RfqId), cancellationToken).ConfigureAwait(false);
        var bidIds = rows.Select(b => b.Id).ToList();
        var lines = (await bidLines.ListAsync(l => bidIds.Contains(l.SupplierQuoteId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.SupplierQuoteId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<RfqBidLine>)[.. g]);
        var names = (await lookups.SuppliersAsync(rows.Select(b => b.SupplierId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => s.Key, s => s.Value.CompanyName);
        var result = new Dictionary<Guid, IReadOnlyList<object>>();
        foreach (var rfq in rfqs)
        {
            var hidden = rfq.IsSealedAt(now);
            var ordered = rows.Where(b => b.RfqId == rfq.Id).OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);
            result[rfq.Id] = [.. ordered.Select(b => hidden ? Redact(b, names.GetValueOrDefault(b.SupplierId)) : (object)Map(b, names.GetValueOrDefault(b.SupplierId), lines.GetValueOrDefault(b.Id, [])))];
        }

        return result;
    }
}
