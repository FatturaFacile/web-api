// <copyright file="DocumentFlowQuantityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Reads the ordered, received, invoiced and returned quantities of the orders of a flow. The document rows are the source of
/// truth; the counters kept on the order line cover legacy data (Laravel "DocumentFlowService::quantities").
/// </summary>
/// <param name="lines">The purchase order lines.</param>
/// <param name="receiptLines">The goods receipt lines.</param>
/// <param name="matchLines">The matching lines.</param>
/// <param name="runs">The matching runs.</param>
public sealed class DocumentFlowQuantityReader(
    IRepository<PurchaseOrderLine> lines,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<InvoiceMatchLine> matchLines,
    IRepository<InvoiceMatchingRun> runs)
{
    private const int Scale = 4;

    /// <summary>
    /// Reads the quantities of the orders.
    /// </summary>
    /// <param name="orders">The orders of the flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals and the quantities of each order.</returns>
    public Task<(DocumentFlowQuantitiesDto Total, IReadOnlyList<DocumentFlowOrderDto> Orders)> ReadAsync(IReadOnlyList<PurchaseOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return ReadCoreAsync(orders, cancellationToken);
    }

    private static string Text(decimal value) => ProcurementDecimal.Text(value, Scale);

    private static DocumentFlowQuantitiesDto Totals(IEnumerable<(decimal Ordered, decimal Received, decimal Invoiced, decimal Returned, decimal Remaining)> rows)
    {
        var all = rows.ToList();
        return new DocumentFlowQuantitiesDto(
            Text(all.Sum(r => r.Ordered)),
            Text(all.Sum(r => r.Received)),
            Text(all.Sum(r => r.Invoiced)),
            Text(all.Sum(r => r.Returned)),
            Text(all.Sum(r => r.Remaining)));
    }

    private async Task<(DocumentFlowQuantitiesDto Total, IReadOnlyList<DocumentFlowOrderDto> Orders)> ReadCoreAsync(IReadOnlyList<PurchaseOrder> orders, CancellationToken cancellationToken)
    {
        if (orders.Count == 0)
        {
            return (Totals([]), []);
        }

        var orderIds = orders.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var lineIds = rows.Select(l => l.Id).ToList();
        var receipts = lineIds.Count == 0
            ? []
            : (await receiptLines.ListAsync(l => lineIds.Contains(l.PurchaseOrderLineId), cancellationToken).ConfigureAwait(false))
                .GroupBy(l => l.PurchaseOrderLineId)
                .ToDictionary(g => g.Key, g => (Received: g.Sum(l => l.QuantityReceived), Returned: g.Sum(l => l.QuantityReturned)));
        var invoiced = await InvoicedAsync(lineIds, cancellationToken).ConfigureAwait(false);

        var perOrder = new List<(PurchaseOrder Order, (decimal Ordered, decimal Received, decimal Invoiced, decimal Returned, decimal Remaining) Row)>();
        foreach (var order in orders)
        {
            var row = (Ordered: 0m, Received: 0m, Invoiced: 0m, Returned: 0m, Remaining: 0m);
            foreach (var line in rows.Where(l => l.PurchaseOrderId == order.Id))
            {
                var ordered = line.QuantityOrdered - line.QuantityCancelled;
                var received = Math.Max(line.QuantityReceived, receipts.TryGetValue(line.Id, out var receipt) ? receipt.Received : 0m);
                var billed = Math.Max(line.QuantityInvoiced, invoiced.GetValueOrDefault(line.Id));
                var returned = Math.Max(line.QuantityReturned, receipts.TryGetValue(line.Id, out var back) ? back.Returned : 0m);
                row = (row.Ordered + ordered, row.Received + received, row.Invoiced + billed, row.Returned + returned, row.Remaining + Math.Max(0m, ordered - received));
            }

            perOrder.Add((order, row));
        }

        return (
            Totals(perOrder.Select(p => p.Row)),
            [.. perOrder.Select(p => new DocumentFlowOrderDto(p.Order.Id, p.Order.PoNumber ?? p.Order.OrderNumber, Text(p.Row.Ordered), Text(p.Row.Received), Text(p.Row.Invoiced), Text(p.Row.Returned), Text(p.Row.Remaining)))]);
    }

    private async Task<Dictionary<Guid, decimal>> InvoicedAsync(List<Guid> lineIds, CancellationToken cancellationToken)
    {
        if (lineIds.Count == 0)
        {
            return [];
        }

        var matched = await matchLines.ListAsync(l => l.PurchaseOrderLineId != null && lineIds.Contains(l.PurchaseOrderLineId.Value), cancellationToken).ConfigureAwait(false);
        var runIds = matched.Select(l => l.RunId).Distinct().ToList();
        var currentRuns = runIds.Count == 0
            ? []
            : (await runs.ListAsync(r => runIds.Contains(r.Id) && r.IsCurrent, cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToHashSet();
        return matched
            .Where(l => currentRuns.Contains(l.RunId))
            .GroupBy(l => l.PurchaseOrderLineId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.InvoicedQuantity));
    }
}
