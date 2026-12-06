// <copyright file="QuoteToInvoiceConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices an acceptable quote straight away, without an order (Laravel "ConvertToInvoice::fromQuote"), once: the invoice
/// is numbered on the invoice series, dated today on the calendar of the company, carries every line of the quote at its
/// price and the notes of the quote, and is issued at once; the quote ends accepted. A quote that was already invoiced is
/// refused with a 422 on the field "quote".
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
public sealed class QuoteToInvoiceConverter(
    IRepository<Invoice> invoices,
    InvoiceIssuer issuer,
    InvoiceCompletion completion)
{
    /// <summary>
    /// The error key of the quote rules.
    /// </summary>
    public const string QuoteField = "quote";

    /// <summary>
    /// Creates and issues the invoice of a quote; the quote must already have passed the conversion guard.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created invoice.</returns>
    /// <exception cref="RequestValidationException">The quote was already invoiced (error on "quote").</exception>
    public Task<QuoteConversionOutcome> ConvertAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        return ConvertCoreAsync(quote, items, cancellationToken);
    }

    private static InvoiceLineDraft ToDraft(QuoteItem item) =>
        new(item.Description, item.Quantity, item.UnitPrice, item.TaxRate, item.DiscountPercentage) { ProductId = item.ProductId };

    private async Task<QuoteConversionOutcome> ConvertCoreAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken)
    {
        if (await invoices.AnyAsync(i => i.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(QuoteField, "This quote has already been invoiced.");
        }

        var (today, _) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            quote.ContactId,
            InvoiceTypes.Standard,
            today,
            quote.Currency,
            created =>
            {
                created.SetNotes(quote.Notes);
                created.SetSources(quote.Id, salesOrderId: null, deliveryNoteId: null, proformaId: null, relatedInvoiceId: null);
            },
            [.. items.Select(ToDraft)],
            cancellationToken).ConfigureAwait(false);
        quote.ChangeStatus(QuoteStatus.Accepted);
        var document = await completion.CompleteAsync(invoice, "invoiced_from_quote", quote.Id, cancellationToken).ConfigureAwait(false);
        return new QuoteConversionOutcome(invoice.Id, InvoiceJson.ToElement(document));
    }
}
