// <copyright file="CreditExposureCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Calculates the credit exposure of a customer (Laravel "CreditExposureService"): the open receivables, the delivery notes
/// not yet invoiced and the confirmed orders not yet delivered, less the payments that are not yet allocated.
/// </summary>
/// <param name="synchronizer">Keeps the open items aligned with the invoices.</param>
/// <param name="items">The open items.</param>
/// <param name="reconciler">Finds the unallocated payments.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="noteItems">The lines of the delivery notes.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
public sealed class CreditExposureCalculator(
    ReceivableItemSynchronizer synchronizer,
    IRepository<ReceivableOpenItem> items,
    ReceivableReconciler reconciler,
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems)
{
    private static readonly string[] CommittedStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.OnHold,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
    ];

    /// <summary>
    /// Calculates the exposure of a customer on a day.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="today">The reference day.</param>
    /// <param name="excludeOrderId">An order to leave out (the one being checked).</param>
    /// <param name="synchronize">Whether to synchronize the open items with the invoices first.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure.</returns>
    public async Task<CreditExposure> CalculateAsync(Guid customerId, DateOnly today, Guid? excludeOrderId, bool synchronize, CancellationToken cancellationToken)
    {
        if (synchronize)
        {
            await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        }

        var open = await items.ListAsync(i => i.CustomerId == customerId && i.OpenAmount > 0m, cancellationToken).ConfigureAwait(false);
        var payments = await reconciler.UnreconciledPaymentsAsync(customerId, cancellationToken).ConfigureAwait(false);
        var unbilled = await UnbilledDeliveryNotesAsync(customerId, cancellationToken).ConfigureAwait(false);
        var confirmed = await ConfirmedOrdersAsync(customerId, excludeOrderId, cancellationToken).ConfigureAwait(false);
        return CreditExposure.Calculate(
            open.Select(i => i.ToCalculatorItem(today)),
            today,
            unbilled,
            confirmed,
            payments.Sum(p => p.Unallocated));
    }

    private static decimal Gross(decimal net, decimal taxRate) => net * (1m + (taxRate / 100m));

    private async Task<decimal> UnbilledDeliveryNotesAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var issued = (await notes.ListAsync(n => n.ContactId == customerId && n.Status == DeliveryNoteStatus.Issued && n.Type != DeliveryNote.Consignment, cancellationToken).ConfigureAwait(false))
            .Select(n => n.Id)
            .ToList();
        if (issued.Count == 0)
        {
            return 0m;
        }

        var lines = await noteItems.ListAsync(l => issued.Contains(l.DeliveryNoteId), cancellationToken).ConfigureAwait(false);
        return ReceivablesMath.Round(lines.Sum(l => Gross(l.Quantity * l.UnitPrice, l.TaxRate)));
    }

    private async Task<decimal> ConfirmedOrdersAsync(Guid customerId, Guid? excludeOrderId, CancellationToken cancellationToken)
    {
        var committed = (await orders.ListAsync(o => o.ContactId == customerId && CommittedStatuses.Contains(o.Status) && o.Id != excludeOrderId, cancellationToken).ConfigureAwait(false))
            .Select(o => o.Id)
            .ToList();
        if (committed.Count == 0)
        {
            return 0m;
        }

        var lines = await orderItems.ListAsync(l => committed.Contains(l.SalesOrderId), cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var line in lines)
        {
            var undelivered = line.Quantity - line.QuantityDelivered;
            if (undelivered > 0m && line.Quantity > 0m)
            {
                total += Gross(line.LineTotal * undelivered / line.Quantity, line.TaxRate);
            }
        }

        return ReceivablesMath.Round(total);
    }
}
