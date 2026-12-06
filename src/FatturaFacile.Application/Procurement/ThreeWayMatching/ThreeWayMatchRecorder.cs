// <copyright file="ThreeWayMatchRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Runs a three-way match and records it (Laravel "ThreeWayMatchingService::executeMatch"): the log, the release or the payment
/// block of the invoice and the hold of its open item.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="logs">The match logs.</param>
/// <param name="values">Reads the values the match compares.</param>
/// <param name="holds">The hold gateway of the supplier ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class ThreeWayMatchRecorder(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PassiveInvoice> invoices,
    IRepository<ThreeWayMatchLog> logs,
    ThreeWayMatchValues values,
    IInvoiceHoldGateway holds,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Matches an invoice against an order and a receipt.
    /// </summary>
    /// <param name="request">The documents and the amount to fall back on.</param>
    /// <param name="approvedBy">The user who runs the match.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The log.</returns>
    /// <exception cref="EntityNotFoundException">The purchase order does not exist.</exception>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The receipt, the invoice or the supplier do not belong to the order.</exception>
    public Task<ThreeWayMatchLog> ExecuteAsync(ExecuteThreeWayMatchCommand request, Guid? approvedBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExecuteCoreAsync(request, approvedBy, cancellationToken);
    }

    private async Task<ThreeWayMatchLog> ExecuteCoreAsync(ExecuteThreeWayMatchCommand request, Guid? approvedBy, CancellationToken cancellationToken)
    {
        var orderId = request.PurchaseOrderId!.Value;
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), orderId);
        var receiptId = request.PurchaseReceiptId!.Value;
        var receipt = (await receipts.ListAsync(r => r.Id == receiptId && r.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ProcurementErrors.RuleViolation("purchase_receipt_id", "The goods receipt does not belong to the purchase order.");
        var invoice = await invoices.GetByIdAsync(request.PassiveInvoiceId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("passive_invoice_id", "The supplier invoice does not exist in the active company.");
        if (invoice.SupplierId != order.SupplierId)
        {
            throw ProcurementErrors.RuleViolation("passive_invoice_id", "The invoice was issued by another supplier than the one of the order.");
        }

        var tolerance = await values.ToleranceAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        var received = await values.ReceivedValueAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var already = await values.AlreadyInvoicedAsync(order.Id, invoice.Id, cancellationToken).ConfigureAwait(false);
        var ordered = MatchAmounts.Round(order.NetAmount, 2);
        var net = invoice.TotalNet > 0m ? MatchAmounts.Round(invoice.TotalNet, 2) : MatchAmounts.Round(request.InvoiceTotalAmount!.Value, 2);
        var outcome = ThreeWayMatchEvaluator.Evaluate((ordered, received, already, net), tolerance);
        var matched = string.Equals(outcome.Status, ThreeWayMatchStatuses.Matched, StringComparison.Ordinal);

        var log = new ThreeWayMatchLog(order.Id, receipt.Id, invoice.Id, clock.UtcNow);
        log.Record(
            outcome.Status,
            (ordered, received, net, outcome.Variance, outcome.VariancePercent),
            tolerance,
            ThreeWayMatchEvaluator.Discrepancies(outcome, (ordered, net)),
            matched ? approvedBy : null);
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);

        invoice.LinkPurchaseOrder(order.Id);
        if (matched)
        {
            invoice.ReleaseMatchBlock(ThreeWayMatchStatuses.Matched);
            _ = await holds.ReleaseAsync(invoice.Id, ThreeWayMatchStatuses.Matched, cancellationToken).ConfigureAwait(false);
        }
        else if (await values.BlocksOnMismatchAsync(cancellationToken).ConfigureAwait(false))
        {
            invoice.BlockForMatch(outcome.Status);
            _ = await holds.HoldAsync(invoice.Id, dispute: false, $"{outcome.Status} (variance {ProcurementDecimal.Text(outcome.Variance)})", cancellationToken).ConfigureAwait(false);
        }
        else
        {
            invoice.RecordMatchStatus(outcome.Status);
        }

        invoices.Update(invoice);
        return log;
    }
}
