// <copyright file="VendorDeliveryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the delivery and price components of the rating from the receipts and the invoice matching.</summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The receipt lines.</param>
/// <param name="runs">The matching runs.</param>
/// <param name="matchLines">The matching lines.</param>
public sealed class VendorDeliveryReader(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<InvoiceMatchingRun> runs,
    IRepository<InvoiceMatchLine> matchLines)
{
    /// <summary>Points lost per percent of invoiced price above the order price.</summary>
    private const decimal PricePenaltyPerPercent = 5m;

    /// <summary>Reads the on-time-in-full and quality components.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="policy">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The components and the number of receipt lines.</returns>
    public Task<(decimal? Otif, decimal? Quality, int Lines)> DeliveriesAsync(
        Guid supplierId,
        DateOnly from,
        DateOnly to,
        SupplierRatingSettings policy,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return DeliveriesCoreAsync(supplierId, from, to, policy, cancellationToken);
    }

    /// <summary>Reads the price component.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="from">The first instant.</param>
    /// <param name="to">The last instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The component and the number of lines.</returns>
    public async Task<(decimal? Price, int Lines)> PricesAsync(Guid supplierId, DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var current = await runs.ListAsync(r => r.SupplierId == supplierId && r.IsCurrent && r.EvaluatedAt >= from && r.EvaluatedAt <= to, cancellationToken).ConfigureAwait(false);
        var runIds = current.Select(r => r.Id).ToList();
        var lines = await matchLines.ListAsync(l => runIds.Contains(l.RunId) && l.OrderedUnitPrice > 0m, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            return (null, 0);
        }

        var overrun = lines.Average(l => Math.Max(0m, l.PriceVariancePercent));
        return (Round(Math.Max(0m, 100m - (overrun * PricePenaltyPerPercent))), lines.Count);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal Kept(PurchaseReceiptLine line)
    {
        var kept = string.Equals(line.InspectionStatus, "not_required", StringComparison.Ordinal) ? line.QuantityAccepted : line.QuantityReleased;
        return Math.Max(0m, kept - line.QuantityReturned);
    }

    private async Task<(decimal? Otif, decimal? Quality, int Lines)> DeliveriesCoreAsync(
        Guid supplierId,
        DateOnly from,
        DateOnly to,
        SupplierRatingSettings policy,
        CancellationToken cancellationToken)
    {
        var supplierOrders = (await orders.ListAsync(o => o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var orderIds = supplierOrders.Keys.ToList();
        var inPeriod = (await receipts.ListAsync(r => orderIds.Contains(r.PurchaseOrderId) && r.ReceivedDate >= from && r.ReceivedDate <= to, cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id);
        var receiptIds = inPeriod.Keys.ToList();
        var lines = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            return (null, null, 0);
        }

        var lineIds = lines.Select(l => l.PurchaseOrderLineId).Distinct().ToList();
        var ordered = (await orderLines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var tolerance = 1m - (policy.OtifTolerancePercent / 100m);
        var hits = 0;
        var groups = lines.GroupBy(l => l.PurchaseOrderLineId).Where(g => ordered.ContainsKey(g.Key)).ToList();
        foreach (var group in groups)
        {
            var orderLine = ordered[group.Key];
            var expected = orderLine.PromisedDeliveryDate ?? orderLine.ExpectedDeliveryDate ?? supplierOrders[orderLine.PurchaseOrderId].ExpectedDeliveryDate;
            var last = group.Max(l => inPeriod[l.PurchaseReceiptId].ReceivedDate);
            var onTime = expected is not { } day || last <= day.AddDays(policy.OtifToleranceDays);
            var inFull = group.Sum(l => l.QuantityReceived) + 0.00005m >= orderLine.QuantityOrdered * tolerance;
            hits += onTime && inFull ? 1 : 0;
        }

        var received = lines.Sum(l => l.QuantityReceived);
        var good = lines.Sum(Kept);
        decimal? otif = groups.Count == 0 ? null : Round(hits * 100m / groups.Count);
        return (otif, received > 0m ? Round(Math.Min(100m, good / received * 100m)) : null, lines.Count);
    }
}
