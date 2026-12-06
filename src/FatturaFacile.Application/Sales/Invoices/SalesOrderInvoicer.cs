// <copyright file="SalesOrderInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices a sales order (Laravel "ConvertToInvoice::fromOrder" and "depositFromOrder" over the order billing of the
/// invoicing module). The invoice of the order bills what is left to invoice and deducts the down payments line by line, at
/// their VAT rate; a down-payment invoice bills a percentage of the net total of the order, split over its VAT rates. An
/// order that is cancelled or rejected cannot be invoiced, nor one already invoiced in full.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="orderLines">The order line store.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="billing">The billing lines.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
/// <param name="plans">The billing plan repository.</param>
public sealed class SalesOrderInvoicer(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    IRepository<Invoice> invoices,
    InvoiceBilling billing,
    InvoiceIssuer issuer,
    InvoiceCompletion completion,
    IRepository<BillingSchedule> plans)
{
    /// <summary>
    /// The error key of the order rules.
    /// </summary>
    public const string OrderField = "sales_order";

    /// <summary>
    /// The payment method code of a document created from an order or a delivery note (credit transfer).
    /// </summary>
    public const string DefaultPaymentMethod = "MP05";

    /// <summary>
    /// The payment conditions code of a document created from an order or a delivery note (full payment).
    /// </summary>
    public const string DefaultPaymentTerms = "TP02";

    private const decimal Hundred = 100m;

    /// <summary>
    /// Invoices what is left to invoice on an order and deducts its down payments.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="RequestValidationException">The order cannot be invoiced (error on "sales_order").</exception>
    public Task<InvoiceDto> InvoiceAsync(Guid orderId, CancellationToken cancellationToken) =>
        InvoiceAsync(orderId, BillingOverrides.None, requested: null, cancellationToken);

    /// <summary>
    /// Invoices an order, in full or only for the quantities requested, with what the caller stated for the header. The down
    /// payments are deducted only when the invoice closes the order; an order invoiced by an active billing plan is refused.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="overrides">What the caller stated for the header of the invoice.</param>
    /// <param name="requested">The quantities to invoice, or <see langword="null"/> to invoice everything still open.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="RequestValidationException">The order cannot be invoiced, or a requested line is not valid.</exception>
    public async Task<InvoiceDto> InvoiceAsync(Guid orderId, BillingOverrides overrides, IReadOnlyList<RequestedOrderLine>? requested, CancellationToken cancellationToken)
    {
        var order = await LoadBillableAsync(orderId, cancellationToken).ConfigureAwait(false);
        if (await plans.AnyAsync(p => p.SalesOrderId == orderId && p.Status == BillingPlanStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(OrderField, "The order is invoiced by its billing plan.");
        }

        var all = await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false);
        var open = requested is null ? BillOpen(all) : PartialLines(all, requested);
        var drafts = new List<InvoiceLineDraft>(open);
        if (ClosesOrder(all, open))
        {
            drafts.AddRange(await billing.DownPaymentDeductionsAsync(orderId, cancellationToken).ConfigureAwait(false));
        }

        var invoice = await IssueAsync(order, drafts, deposit: false, overrides, cancellationToken).ConfigureAwait(false);
        await billing.RecordBilledAsync(open, cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "invoiced_from_order", order.Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Issues a down-payment invoice for a percentage of the net total of an order, split over the VAT rates of the order
    /// in proportion to their net. The down payments of an order never exceed its net total.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="depositPercentage">The percentage (greater than zero, at most 100).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued down-payment invoice.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="RequestValidationException">The order cannot take a down payment, or the amount exceeds what is left.</exception>
    public Task<InvoiceDto> DepositAsync(Guid orderId, decimal depositPercentage, CancellationToken cancellationToken) =>
        DepositAsync(orderId, depositPercentage, amount: null, BillingOverrides.None, cancellationToken);

    /// <summary>
    /// Issues a down-payment invoice for a percentage of the net total of an order or for a fixed net amount, split over the
    /// VAT rates of the order in proportion to their net. The down payments of an order never exceed its net total.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="percentage">The percentage (greater than zero, at most 100), or <see langword="null"/> when an amount is given.</param>
    /// <param name="amount">The net amount, or <see langword="null"/> when a percentage is given.</param>
    /// <param name="overrides">What the caller stated for the header of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued down-payment invoice.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="RequestValidationException">The order cannot take a down payment, or the amount exceeds what is left.</exception>
    public async Task<InvoiceDto> DepositAsync(Guid orderId, decimal? percentage, decimal? amount, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var order = await LoadBillableAsync(orderId, cancellationToken).ConfigureAwait(false);
        var bases = OrderVatSplit.NetByRate(await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false));
        var orderNet = bases.Sum(b => b.Net);
        if (orderNet <= 0m)
        {
            throw RequestValidationException.ForField(OrderField, "Nothing left to invoice.");
        }

        var field = amount is null ? "percentage" : "amount";
        var requested = amount is { } fixedAmount ? DocumentTotalsCalculator.Round(fixedAmount) : DocumentTotalsCalculator.Round(orderNet * percentage!.Value / Hundred);
        var already = (await invoices.ListAsync(i => i.SalesOrderId == orderId && i.IsDeposit, cancellationToken).ConfigureAwait(false)).Sum(i => i.TotalNet);
        if (requested <= 0m || already + requested > orderNet)
        {
            throw RequestValidationException.ForField(field, "The total of deposit invoices cannot exceed the order total.");
        }

        var description = amount is null
            ? $"Deposit for order {order.OrderNumber} ({InvoiceBilling.PercentageLabel(percentage!.Value)}%)"
            : $"Down payment for order {order.OrderNumber}";
        IReadOnlyList<InvoiceLineDraft> drafts = [.. OrderVatSplit.Split(requested, bases, orderNet).Select(share => new InvoiceLineDraft(description, 1m, share.Amount, share.Rate))];
        var invoice = await IssueAsync(order, drafts, deposit: true, overrides, cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "deposit_invoiced_from_order", order.Id, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<InvoiceLineDraft> BillOpen(IReadOnlyList<SalesOrderItem> lines)
    {
        var open = InvoiceBilling.OpenOrderLines(lines);
        return open.Count > 0 ? open : throw RequestValidationException.ForField(OrderField, "Nothing left to invoice.");
    }

    private static List<InvoiceLineDraft> PartialLines(IReadOnlyList<SalesOrderItem> all, IReadOnlyList<RequestedOrderLine> requested)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var drafts = new List<InvoiceLineDraft>();
        for (var index = 0; index < requested.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            var line = all.FirstOrDefault(l => l.Id == requested[index].SalesOrderItemId);
            if (line is null)
            {
                errors[key + ".sales_order_item_id"] = ["This line does not belong to the order."];
                continue;
            }

            var quantity = requested[index].Quantity ?? 0m;
            var alreadyRequested = drafts.Where(d => d.SalesOrderItemId == line.Id).Sum(d => d.Quantity);
            if (quantity > line.Quantity - line.QuantityInvoiced - alreadyRequested)
            {
                errors[key + ".quantity"] = ["The quantity exceeds what is still to be invoiced on the order line."];
                continue;
            }

            drafts.Add(new InvoiceLineDraft(line.Description, quantity, line.UnitPrice, line.TaxRate, line.DiscountPercentage)
            {
                ProductId = line.ProductId,
                Uom = line.Uom,
                SalesOrderItemId = line.Id,
            });
        }

        return errors.Count > 0 ? throw new RequestValidationException(errors) : drafts;
    }

    private static bool ClosesOrder(IReadOnlyList<SalesOrderItem> all, IReadOnlyList<InvoiceLineDraft> billed) =>
        all.All(line => line.Quantity <= line.QuantityInvoiced + billed.Where(b => b.SalesOrderItemId == line.Id).Sum(b => b.Quantity));

    private static void AssertBillable(SalesOrder order)
    {
        if (string.Equals(order.Status, SalesOrderStatus.Cancelled, StringComparison.Ordinal) || string.Equals(order.Status, SalesOrderStatus.Rejected, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(OrderField, "A cancelled order cannot be invoiced.");
        }

        if (string.Equals(order.BillingStatus, SalesOrder.BillingBilled, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(OrderField, "This order has already been invoiced.");
        }
    }

    private async Task<SalesOrder> LoadBillableAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), orderId);
        AssertBillable(order);
        return order;
    }

    private async Task<Invoice> IssueAsync(SalesOrder order, IReadOnlyList<InvoiceLineDraft> drafts, bool deposit, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        var defaultNotes = string.IsNullOrWhiteSpace(order.Notes) ? $"Generated from Sales Order {order.OrderNumber}" : order.Notes;
        return await issuer.IssueAsync(
            order.ContactId,
            InvoiceTypes.Standard,
            date,
            order.Currency,
            created =>
            {
                overrides.Apply(created, due, defaultNotes);
                created.SetSources(quoteId: null, order.Id, deliveryNoteId: null, proformaId: null, relatedInvoiceId: null);
                created.SetForeignTrade(order.Incoterm, order.IncotermPlace, freightAmount: null, insuranceAmount: null, freeTradeAgreementId: null, originDeclarationText: null, dutyExemptionEligible: false);
                if (deposit)
                {
                    created.MarkDeposit();
                }
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
    }
}
