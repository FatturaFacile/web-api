// <copyright file="SalesReturnCreditNoteIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Issues the credit note of a received return (Laravel "SalesReturnService::credit" over "InvoicingService::issueCreditNote"):
/// one credit note on the original invoice, for the received quantities at the price they were sold. The invoice is the one
/// named on the return or, for a return of a delivery note, the one that invoiced its lines. The credit note takes the
/// jurisdiction, the split payment flag, the currency and the exchange rate of the original and is due today.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="invoiceItems">The invoice line repository.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class SalesReturnCreditNoteIssuer(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    InvoiceIssuer issuer,
    ITenantCalendar calendar)
{
    /// <summary>
    /// The error key of the lines of the return.
    /// </summary>
    public const string ItemsField = "items";

    /// <summary>
    /// The error key of the invoice.
    /// </summary>
    public const string InvoiceField = "invoice_id";

    /// <summary>
    /// The error key of an original invoice that cannot be credited.
    /// </summary>
    public const string OriginalField = "original_invoice_id";

    /// <summary>
    /// Issues the credit note of a return; nothing is saved.
    /// </summary>
    /// <param name="salesReturn">The received return.</param>
    /// <param name="receivedLines">The lines of the return that were received (quantity above zero).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit note, tracked for insertion, and the invoice it credits.</returns>
    /// <exception cref="RequestValidationException">Nothing was received, no single invoice is found or the original cannot be credited.</exception>
    public Task<(Invoice CreditNote, Invoice Original)> IssueAsync(SalesReturn salesReturn, IReadOnlyList<SalesReturnItem> receivedLines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesReturn);
        ArgumentNullException.ThrowIfNull(receivedLines);
        return IssueCoreAsync(salesReturn, receivedLines, cancellationToken);
    }

    private async Task<(Invoice CreditNote, Invoice Original)> IssueCoreAsync(SalesReturn salesReturn, IReadOnlyList<SalesReturnItem> receivedLines, CancellationToken cancellationToken)
    {
        if (receivedLines.Count == 0)
        {
            throw RequestValidationException.ForField(ItemsField, "Nothing was received on this return.");
        }

        var invoiceId = salesReturn.InvoiceId ?? await InvoiceOfLinesAsync(receivedLines, cancellationToken).ConfigureAwait(false);
        var original = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        if (!string.Equals(original.Status, InvoiceStatuses.Posted, StringComparison.Ordinal) || original.IsProforma || original.IsCreditNote)
        {
            throw RequestValidationException.ForField(OriginalField, "Only a posted invoice can be credited.");
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        IReadOnlyList<InvoiceLineDraft> drafts =
        [
            .. receivedLines.Select(item => new InvoiceLineDraft(item.Description, item.QuantityReceived, item.UnitPrice, item.TaxRate, item.DiscountPercentage)
            {
                ProductId = item.ProductId,
            }),
        ];
        var creditNote = await issuer.IssueAsync(
            original.ContactId,
            InvoiceTypes.CreditNote,
            today,
            original.Currency,
            created =>
            {
                created.SetFiscalFlags(original.Jurisdiction, original.SplitPayment, reverseCharge: false);
                created.SetDueDate(today);
                created.SetNotes($"Credit note for return {salesReturn.ReturnNumber} on invoice {original.InvoiceNumber}");
                created.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, original.Id);
                created.SetExchangeRate(original.ExchangeRate, original.ExchangeRateSource ?? InvoiceExchangeRateSources.Document);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        return (creditNote, original);
    }

    private async Task<Guid> InvoiceOfLinesAsync(IReadOnlyList<SalesReturnItem> receivedLines, CancellationToken cancellationToken)
    {
        var lineIds = receivedLines.Where(i => i.DeliveryNoteItemId is not null).Select(i => i.DeliveryNoteItemId).ToList();
        var billing = await invoiceItems.ListAsync(i => lineIds.Contains(i.DeliveryNoteItemId), cancellationToken).ConfigureAwait(false);
        var candidates = billing.Select(i => i.InvoiceId).Distinct().ToList();
        var posted = await invoices.ListAsync(
            i => candidates.Contains(i.Id) && i.Status == InvoiceStatuses.Posted && i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote,
            cancellationToken).ConfigureAwait(false);
        return posted.Count switch
        {
            0 => throw RequestValidationException.ForField(InvoiceField, "The returned goods have not been invoiced: there is no invoice to credit."),
            1 => posted[0].Id,
            _ => throw RequestValidationException.ForField(InvoiceField, "The returned goods were invoiced by several invoices: state the invoice on the return."),
        };
    }
}
