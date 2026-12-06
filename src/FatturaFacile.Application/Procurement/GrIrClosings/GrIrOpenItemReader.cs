// <copyright file="GrIrOpenItemReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reads, for the order lines of a tenant that received goods up to a date, what was received, returned and invoiced up to
/// that date (Laravel "GrIrOpenItemReader"). Credit notes count as returns, not as invoices.
/// </summary>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="movements">The reader of the goods received and returned.</param>
/// <param name="invoiced">The reader of the invoiced quantities.</param>
/// <param name="executor">The query executor.</param>
public sealed class GrIrOpenItemReader(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseOrder> orders,
    GrIrMovementReader movements,
    IGrIrInvoicedQuantityReader invoiced,
    IQueryExecutor executor)
{
    /// <summary>
    /// Reads the items of the order lines that received goods up to the date.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="asOf">The last day counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items ordered by order and line number; empty when nothing was received.</returns>
    public Task<IReadOnlyList<GrIrOpenItem>> ReadAsync(Guid tenantId, DateOnly asOf, CancellationToken cancellationToken) =>
        ReadCoreAsync(tenantId, asOf, cancellationToken);

    private async Task<IReadOnlyList<GrIrOpenItem>> ReadCoreAsync(Guid tenantId, DateOnly asOf, CancellationToken cancellationToken)
    {
        var received = await movements.ReceivedAsync(tenantId, asOf, cancellationToken).ConfigureAwait(false);
        if (received.Count == 0)
        {
            return [];
        }

        var lineIds = received.Keys.ToList();
        var returned = await movements.ReturnedAsync(tenantId, asOf, lineIds, cancellationToken).ConfigureAwait(false);
        var invoicedQuantities = await invoiced.ReadAsync(tenantId, asOf, lineIds, cancellationToken).ConfigureAwait(false);
        var query =
            from line in orderLines.Query()
            join order in orders.Query() on line.PurchaseOrderId equals order.Id
            where line.TenantId == tenantId && order.TenantId == tenantId && lineIds.Contains(line.Id)
            orderby order.Id, line.LineNumber
            select new { OrderId = order.Id, LineId = line.Id, order.SupplierId, order.Currency, order.ExchangeRate, Ordered = line.QuantityOrdered, line.UnitPrice };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(row => new GrIrOpenItem(
                row.OrderId,
                row.LineId,
                row.SupplierId,
                row.Currency.ToUpperInvariant(),
                row.ExchangeRate,
                row.Ordered,
                received[row.LineId],
                returned.GetValueOrDefault(row.LineId),
                invoicedQuantities.GetValueOrDefault(row.LineId),
                row.UnitPrice)),
        ];
    }
}
