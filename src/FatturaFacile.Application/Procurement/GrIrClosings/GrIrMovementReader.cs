// <copyright file="GrIrMovementReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reads the goods that came in and went back per order line up to a date: the accepted quantity of the goods receipts and
/// the quantity of the purchase returns that are not cancelled. The quantities are summed in memory, not in SQL, so SQLite and
/// PostgreSQL agree to the last decimal.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The lines of the goods receipts.</param>
/// <param name="returns">The purchase returns.</param>
/// <param name="returnLines">The lines of the purchase returns.</param>
/// <param name="executor">The query executor.</param>
public sealed class GrIrMovementReader(
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<PurchaseReturn> returns,
    IRepository<PurchaseReturnLine> returnLines,
    IQueryExecutor executor)
{
    private const string CancelledReturn = "cancelled";

    /// <summary>
    /// Sums the accepted quantity of the receipts dated up to the day, per order line.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="asOf">The last day counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The received quantity of every line that received goods.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReceivedAsync(Guid tenantId, DateOnly asOf, CancellationToken cancellationToken) =>
        ReceivedCoreAsync(tenantId, asOf, cancellationToken);

    /// <summary>
    /// Sums the quantity sent back to the supplier up to the day (cancelled returns excluded), per order line.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="asOf">The last day counted.</param>
    /// <param name="lineIds">The order lines to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The returned quantity of every line that has some.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReturnedAsync(Guid tenantId, DateOnly asOf, IReadOnlyCollection<Guid> lineIds, CancellationToken cancellationToken) =>
        ReturnedCoreAsync(tenantId, asOf, lineIds, cancellationToken);

    private static Dictionary<Guid, decimal> Sum(IEnumerable<(Guid LineId, decimal Quantity)> rows)
    {
        var totals = new Dictionary<Guid, decimal>();
        foreach (var (lineId, quantity) in rows)
        {
            totals[lineId] = totals.GetValueOrDefault(lineId) + quantity;
        }

        return totals;
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ReceivedCoreAsync(Guid tenantId, DateOnly asOf, CancellationToken cancellationToken)
    {
        var query =
            from line in receiptLines.Query()
            join receipt in receipts.Query() on line.PurchaseReceiptId equals receipt.Id
            where line.TenantId == tenantId && receipt.TenantId == tenantId && receipt.ReceivedDate <= asOf
            select new { line.PurchaseOrderLineId, line.QuantityAccepted };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return Sum(rows.Select(r => (r.PurchaseOrderLineId, r.QuantityAccepted)));
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ReturnedCoreAsync(Guid tenantId, DateOnly asOf, IReadOnlyCollection<Guid> lineIds, CancellationToken cancellationToken)
    {
        var query =
            from line in returnLines.Query()
            join purchaseReturn in returns.Query() on line.PurchaseReturnId equals purchaseReturn.Id
            where line.TenantId == tenantId && purchaseReturn.TenantId == tenantId
            where purchaseReturn.Status != CancelledReturn && purchaseReturn.ReturnDate <= asOf
            where lineIds.Contains(line.PurchaseOrderLineId)
            select new { line.PurchaseOrderLineId, line.QuantityReturned };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return Sum(rows.Select(r => (r.PurchaseOrderLineId, r.QuantityReturned)));
    }
}
