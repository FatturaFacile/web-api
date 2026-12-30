// <copyright file="InvoiceBilling.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The lines a sales document can be billed with, and the billing progress they leave on the sales order (Laravel
/// "SalesBillingLines"). Every billing flow (order, delivery note, down payment) builds its lines here and records here what
/// it billed, so the invoiced quantity of an order line and the billing status of the order are kept by one piece of code.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="invoiceItems">The invoice line repository.</param>
public sealed class InvoiceBilling(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems)
{
    private const int QuantityDecimals = 4;

    /// <summary>
    /// Builds the lines of an order still to be invoiced: every open quantity (the ordered quantity less the invoiced one),
    /// at the price, rate and discount of the order line.
    /// </summary>
    /// <param name="lines">The lines of the order.</param>
    /// <returns>The open lines.</returns>
    public static IReadOnlyList<InvoiceLineDraft> OpenOrderLines(IReadOnlyList<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return
        [
            .. lines
                .Where(line => line.Quantity > line.QuantityInvoiced)
                .Select(line => new InvoiceLineDraft(line.Description, line.Quantity - line.QuantityInvoiced, line.UnitPrice, line.TaxRate, line.DiscountPercentage)
                {
                    ProductId = line.ProductId,
                    Uom = line.Uom,
                    SalesOrderItemId = line.Id,
                }),
        ];
    }

    /// <summary>
    /// Builds the lines of a delivery note. A line that kept the price and the rate of its order line takes the discount of
    /// that order line too (a note prints no discount).
    /// </summary>
    /// <param name="lines">The lines of the delivery note.</param>
    /// <param name="orderLines">The lines of the order of the note, when it has one.</param>
    /// <returns>The lines to invoice.</returns>
    public static IReadOnlyList<InvoiceLineDraft> DeliveryNoteLines(IReadOnlyList<DeliveryNoteItem> lines, IReadOnlyList<SalesOrderItem> orderLines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(orderLines);
        var byId = orderLines.ToDictionary(line => line.Id);
        return
        [
            .. lines.Select(line =>
            {
                var orderLine = line.SalesOrderItemId is { } id ? byId.GetValueOrDefault(id) : null;
                var sameTerms = orderLine is not null && orderLine.UnitPrice == line.UnitPrice && orderLine.TaxRate == line.TaxRate;
                return new InvoiceLineDraft(line.Description, line.Quantity, line.UnitPrice, line.TaxRate, sameTerms ? orderLine!.DiscountPercentage : 0m)
                {
                    ProductId = line.ProductId,
                    Uom = line.Uom,
                    SalesOrderItemId = line.SalesOrderItemId,
                    DeliveryNoteItemId = line.Id,
                };
            }),
        ];
    }

    /// <summary>
    /// Formats a percentage the way the description of a down-payment line prints it: two decimals, trailing zeros removed.
    /// </summary>
    /// <param name="percentage">The percentage.</param>
    /// <returns>The label, for example "30" or "12.5".</returns>
    public static string PercentageLabel(decimal percentage)
    {
        var text = Math.Round(percentage, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);
        return text.TrimEnd('0').TrimEnd('.');
    }

    /// <summary>
    /// Builds the deduction lines of the down payments of an order not yet deducted: one negative line per line of every
    /// issued down-payment invoice, at its VAT rate, for what is left of it.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deduction lines.</returns>
    public async Task<IReadOnlyList<InvoiceLineDraft>> DownPaymentDeductionsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var deposits = await invoices.ListAsync(
            i => i.SalesOrderId == orderId && i.IsDeposit && i.Status == InvoiceStatuses.Posted,
            cancellationToken).ConfigureAwait(false);
        var drafts = new List<InvoiceLineDraft>();
        foreach (var deposit in deposits.OrderBy(d => d.Date).ThenBy(d => d.SequentialNumber).ThenBy(d => d.Id))
        {
            var lines = await invoiceItems.ListAsync(i => i.InvoiceId == deposit.Id, cancellationToken).ConfigureAwait(false);
            foreach (var line in lines.OrderBy(l => l.Position).ThenBy(l => l.Id))
            {
                var remaining = await UndeductedAmountAsync(line, cancellationToken).ConfigureAwait(false);
                if (remaining > 0m)
                {
                    drafts.Add(new InvoiceLineDraft($"Less: deposit invoice {deposit.InvoiceNumber}", 1m, -remaining, line.TaxRate) { DeductedInvoiceItemId = line.Id });
                }
            }
        }

        return drafts;
    }

    /// <summary>
    /// Determines whether a delivery note was already billed, by an invoice of its own or by a line of another invoice.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="lines">The lines of the delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the note was billed.</returns>
    public Task<bool> DeliveryNoteBilledAsync(DeliveryNote note, IReadOnlyList<DeliveryNoteItem> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(lines);
        return DeliveryNoteBilledCoreAsync(note, lines, cancellationToken);
    }

    /// <summary>
    /// Adds the billed quantities to their order lines and updates the billing status of every order they belong to.
    /// </summary>
    /// <param name="billed">The lines that were billed; the ones without an order line are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order lines are updated.</returns>
    public Task RecordBilledAsync(IReadOnlyList<InvoiceLineDraft> billed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(billed);
        return RecordBilledCoreAsync(billed, cancellationToken);
    }

    private static decimal RoundQuantity(decimal quantity) => Math.Round(quantity, QuantityDecimals, MidpointRounding.AwayFromZero);

    private async Task<bool> DeliveryNoteBilledCoreAsync(DeliveryNote note, IReadOnlyList<DeliveryNoteItem> lines, CancellationToken cancellationToken)
    {
        if (await invoices.AnyAsync(i => i.DeliveryNoteId == note.Id, cancellationToken).ConfigureAwait(false))
        {
            return true;
        }

        var lineIds = lines.Select(line => (Guid?)line.Id).ToList();
        return lineIds.Count > 0 && await invoiceItems.AnyAsync(i => lineIds.Contains(i.DeliveryNoteItemId), cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> UndeductedAmountAsync(InvoiceItem depositLine, CancellationToken cancellationToken)
    {
        var deductions = await invoiceItems.ListAsync(i => i.DeductedInvoiceItemId == depositLine.Id, cancellationToken).ConfigureAwait(false);
        return DocumentTotalsCalculator.Round(depositLine.LineTotal + deductions.Sum(d => d.LineTotal));
    }

    private async Task RecordBilledCoreAsync(IReadOnlyList<InvoiceLineDraft> billed, CancellationToken cancellationToken)
    {
        var quantities = billed
            .Where(line => line.SalesOrderItemId is not null)
            .GroupBy(line => line.SalesOrderItemId!.Value)
            .ToDictionary(group => group.Key, group => group.Sum(line => line.Quantity));
        if (quantities.Count == 0)
        {
            return;
        }

        var ids = quantities.Keys.ToList();
        var touched = await orderItems.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        foreach (var line in touched)
        {
            line.SetFulfillment(line.QuantityDelivered, line.QuantityReserved, RoundQuantity(line.QuantityInvoiced + quantities[line.Id]));
            orderItems.Update(line);
        }

        // Nothing is saved yet: a new read still returns the old quantities, so the updated lines take their place
        var updated = touched.ToDictionary(line => line.Id);
        foreach (var orderId in touched.Select(line => line.SalesOrderId).Distinct())
        {
            var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false);
            if (order is null)
            {
                continue;
            }

            var lines = await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false);
            order.RecordBilling(lines.Select(line => updated.GetValueOrDefault(line.Id, line)).ToList());
            orders.Update(order);
        }
    }
}
