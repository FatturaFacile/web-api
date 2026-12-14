// <copyright file="CreditFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The figures the credit evaluation of a customer starts from (Laravel "CustomerCreditService"): the open invoices, the
/// committed orders not yet invoiced and the overdue entries of the customer ledger.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
/// <param name="ledger">The customer ledger entries.</param>
/// <param name="ledgerSync">Completes the customer ledger.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class CreditFigures(
    IRepository<Invoice> invoices,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<CustomerLedgerEntry> ledger,
    CustomerLedgerSynchronizer ledgerSync,
    ITenantCalendar calendar)
{
    private static readonly string[] CommittedStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.OnHold,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
        SalesOrderStatus.Shipped,
    ];

    private static readonly string[] OpenLedgerStatuses = [CustomerLedgerEntry.StatusOpen, CustomerLedgerEntry.StatusPartiallyCleared];
    private static readonly string[] UnsettledPayments = [InvoiceStatuses.Unpaid, InvoiceStatuses.PartiallyPaid];

    /// <summary>
    /// Sums what the customer still owes on the issued invoices and debit notes.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The gross total less the amount paid, over the unpaid and partially paid invoices.</returns>
    public async Task<decimal> OpenReceivablesAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var rows = await invoices.ListAsync(
            i => i.ContactId == customerId && (i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted),
            cancellationToken).ConfigureAwait(false);
        return rows
            .Where(i => UnsettledPayments.Contains(i.PaymentStatus, StringComparer.Ordinal) && !i.IsProforma && !i.IsCreditNote)
            .Sum(i => i.TotalGross - i.TotalPaid);
    }

    /// <summary>
    /// Values the committed orders of the customer that are not yet invoiced, with VAT.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="excludeOrderId">An order to leave out (the one being checked).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open value of the orders.</returns>
    public async Task<decimal> CommittedOrdersAsync(Guid customerId, Guid? excludeOrderId, CancellationToken cancellationToken)
    {
        var committed = (await orders.ListAsync(
                o => o.ContactId == customerId && CommittedStatuses.Contains(o.Status) && o.Id != excludeOrderId,
                cancellationToken).ConfigureAwait(false))
            .Where(o => !string.Equals(o.BillingStatus, SalesOrder.BillingBilled, StringComparison.Ordinal))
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
            var open = line.Quantity - line.QuantityInvoiced;
            if (open > 0m && line.Quantity > 0m)
            {
                total += line.LineTotal * open / line.Quantity * (1m + (line.TaxRate / 100m));
            }
        }

        return ReceivablesMath.Round(total);
    }

    /// <summary>
    /// Finds the overdue invoice entries of the customer ledger.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overdue amount, the number of overdue entries and the days of the oldest one.</returns>
    public Task<(decimal Amount, int Count, int MaxDays)> OverdueAsync(Guid customerId, CancellationToken cancellationToken) =>
        OverdueAsync(customerId, persistLedger: true, cancellationToken);

    /// <summary>
    /// Finds the overdue invoice entries of the customer ledger.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="persistLedger">Whether to save ledger synchronization changes immediately.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overdue amount, the number of overdue entries and the days of the oldest one.</returns>
    public async Task<(decimal Amount, int Count, int MaxDays)> OverdueAsync(Guid customerId, bool persistLedger, CancellationToken cancellationToken)
    {
        var synced = await ledgerSync.SyncAsync(customerId, persistLedger, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var candidates = persistLedger
            ? await ledger.ListAsync(
                e => e.CustomerId == customerId && e.EntryType == CustomerLedgerEntry.TypeInvoice && e.DueDate != null,
                cancellationToken).ConfigureAwait(false)
            : synced;
        var entries = candidates
            .Where(e => string.Equals(e.EntryType, CustomerLedgerEntry.TypeInvoice, StringComparison.Ordinal)
                && e.DueDate != null
                && OpenLedgerStatuses.Contains(e.Status, StringComparer.Ordinal)
                && e.DueDate < today)
            .ToList();
        var amount = 0m;
        var count = 0;
        var maxDays = 0;
        foreach (var entry in entries)
        {
            var outstanding = entry.DebitAmount - entry.ClearedAmount;
            if (outstanding > 0m)
            {
                amount += outstanding;
                count++;
                maxDays = Math.Max(maxDays, today.DayNumber - entry.DueDate!.Value.DayNumber);
            }
        }

        return (ReceivablesMath.Round(amount), count, maxDays);
    }
}
