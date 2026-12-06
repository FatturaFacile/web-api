// <copyright file="PurchaseOrderResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Ties a supplier invoice to a purchase order of its supplier (Laravel "PurchaseOrderResolver"): the order named by the caller,
/// the order the invoice is already linked to, an order number quoted in the invoice, an open order whose number appears in the
/// invoice text and finally the open order whose lines the invoice recognises.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The purchase order lines.</param>
public sealed class PurchaseOrderResolver(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderLine> orderLines)
{
    private const double FallbackThreshold = 0.75d;

    private const double RecognitionScore = 80d;

    private static readonly string[] OpenStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
        PurchaseOrderStatus.Received,
        PurchaseOrderStatus.Closed,
    ];

    /// <summary>
    /// Resolves the purchase order of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="lines">The lines of the invoice.</param>
    /// <param name="purchaseOrderId">The order the caller named, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order and how it was found.</returns>
    public Task<PurchaseOrderResolution> ResolveAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, Guid? purchaseOrderId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return ResolveCoreAsync(invoice, lines, purchaseOrderId, cancellationToken);
    }

    private static string NumberOf(PurchaseOrder order) => order.PoNumber ?? order.OrderNumber;

    private static PurchaseOrder? ByHeaderAmount(PassiveInvoice invoice, IReadOnlyList<PurchaseOrder> open)
    {
        var net = MatchAmounts.Round(invoice.TotalNet, 2);
        if (net <= 0m)
        {
            return null;
        }

        var candidates = open.Where(o => MatchAmounts.Compare(o.NetAmount, net, 2) == 0).Take(2).ToList();
        return candidates.Count == 1 ? candidates[0] : null;
    }

    private static bool Recognises(PassiveInvoiceLine line, IEnumerable<PurchaseOrderLine> orderLines)
    {
        var text = line.Description.Trim().ToLowerInvariant();
        var price = MatchAmounts.Round(line.UnitPrice, 6);
        return orderLines.Any(orderLine =>
            TextSimilarity.Percent(text, orderLine.Description.Trim().ToLowerInvariant()) >= RecognitionScore
            && MatchAmounts.Compare(orderLine.UnitPrice, price, 6) == 0);
    }

    private async Task<PurchaseOrderResolution> ResolveCoreAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, Guid? purchaseOrderId, CancellationToken cancellationToken)
    {
        var supplierId = invoice.SupplierId;
        if (purchaseOrderId is { } named)
        {
            var explicitOrder = await FindAsync(supplierId, named, cancellationToken).ConfigureAwait(false);
            return explicitOrder is null ? PurchaseOrderResolution.None : PurchaseOrderResolution.Found(explicitOrder, "explicit");
        }

        if (invoice.PurchaseOrderId is { } linkedId && await FindAsync(supplierId, linkedId, cancellationToken).ConfigureAwait(false) is { } linked)
        {
            return PurchaseOrderResolution.Found(linked, "linked");
        }

        foreach (var reference in PurchaseOrderReferenceExtractor.Extract(invoice))
        {
            var value = reference.Value;
            var matches = await orders.ListAsync(o => o.SupplierId == supplierId && (o.PoNumber == value || o.OrderNumber == value), cancellationToken).ConfigureAwait(false);
            if (matches.OrderBy(o => o.Date).ThenBy(o => o.Id).FirstOrDefault() is { } byReference)
            {
                return PurchaseOrderResolution.Found(byReference, reference.Source, value);
            }
        }

        var open = (await orders.ListAsync(o => o.SupplierId == supplierId && OpenStatuses.Contains(o.Status), cancellationToken).ConfigureAwait(false))
            .OrderBy(o => o.Date)
            .ThenBy(o => o.Id)
            .ToList();
        foreach (var haystack in PurchaseOrderReferenceExtractor.Haystacks(invoice))
        {
            var order = open.Find(o => OrderReferenceText.Normalize(NumberOf(o)) is { Length: > 0 } number && haystack.Text.Contains(number, StringComparison.Ordinal));
            if (order is not null)
            {
                return PurchaseOrderResolution.Found(order, haystack.Source);
            }
        }

        var fallback = await ByLinesAsync(invoice, lines, open, cancellationToken).ConfigureAwait(false);
        return fallback is null ? PurchaseOrderResolution.None : PurchaseOrderResolution.Found(fallback, "fallback", fallback.PoNumber);
    }

    private async Task<PurchaseOrder?> FindAsync(Guid supplierId, Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return order is not null && order.SupplierId == supplierId ? order : null;
    }

    private async Task<PurchaseOrder?> ByLinesAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, IReadOnlyList<PurchaseOrder> open, CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            return ByHeaderAmount(invoice, open);
        }

        var ids = open.Select(o => o.Id).ToList();
        var allLines = (await orderLines.ListAsync(l => ids.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.PurchaseOrderId);
        var scores = open
            .Select(order => (Order: order, Score: (double)lines.Count(line => Recognises(line, allLines[order.Id])) / lines.Count))
            .OrderByDescending(entry => entry.Score)
            .ToList();
        var best = scores.Count > 0 ? scores[0].Score : 0d;
        var tied = scores.Count > 1 && scores[1].Score >= best;
        return best < FallbackThreshold || tied ? null : scores[0].Order;
    }
}
