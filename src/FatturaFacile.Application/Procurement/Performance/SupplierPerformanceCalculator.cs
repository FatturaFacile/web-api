// <copyright file="SupplierPerformanceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Computes the delivery, quality and price figures of a supplier from its goods receipts and purchase orders (Laravel
/// "SupplierPerformanceService::metrics"). The purchasing model of this API has no inspection result, return or list price on
/// the lines, so every received quantity counts as kept and the price score has no data (Laravel needs those fields).
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptItems">The lines of the goods receipts.</param>
/// <param name="orders">The purchase orders.</param>
public sealed class SupplierPerformanceCalculator(IRepository<GoodsReceipt> receipts, IRepository<GoodsReceiptItem> receiptItems, IRepository<PurchaseOrder> orders)
{
    /// <summary>
    /// Computes the figures of a supplier over a period.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SupplierMetrics> MetricsAsync(Supplier supplier, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(period);
        return MetricsCoreAsync(supplier, period, cancellationToken);
    }

    private static decimal Average(IReadOnlyList<decimal> values) => ProcurementDecimal.Round(values.Sum() / values.Count);

    private async Task<SupplierMetrics> MetricsCoreAsync(Supplier supplier, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var supplierId = supplier.Id;
        var rows = await receipts.ListAsync(r => r.SupplierId == supplierId && r.Date >= period.From && r.Date <= period.To, cancellationToken).ConfigureAwait(false);
        var receiptIds = rows.Select(r => r.Id).ToList();
        var lines = receiptIds.Count == 0
            ? []
            : await receiptItems.ListAsync(i => receiptIds.Contains(i.GoodsReceiptId), cancellationToken).ConfigureAwait(false);
        var orderIds = rows.Select(r => r.PurchaseOrderId).OfType<Guid>().Distinct().ToList();
        var dueDates = new Dictionary<Guid, DateOnly?>();
        if (orderIds.Count > 0)
        {
            foreach (var order in await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false))
            {
                dueDates[order.Id] = order.DeliveryDueDate;
            }
        }

        var byId = rows.ToDictionary(r => r.Id);
        var onTime = 0;
        var received = 0m;
        foreach (var line in lines)
        {
            var receipt = byId[line.GoodsReceiptId];
            var due = receipt.PurchaseOrderId is { } orderId ? dueDates.GetValueOrDefault(orderId) : null;
            if (due is null || receipt.Date <= due.Value)
            {
                onTime++;
            }

            received += line.Quantity;
        }

        decimal? punctuality = lines.Count > 0 ? ProcurementDecimal.PercentOf(onTime, lines.Count) : null;
        decimal? quality = received > 0m ? ProcurementDecimal.PercentOf(received, received) : null;
        IReadOnlyList<decimal> available = [.. new[] { punctuality, quality }.OfType<decimal>()];
        decimal? overall = available.Count == 0 ? null : Average(available);
        var rating = overall is { } score ? SupplierRatings.FromScore(score) : null;
        return new SupplierMetrics(punctuality, quality, PriceCompetitivenessScore: null, overall, rating, lines.Count, OrderLines: 0);
    }
}
