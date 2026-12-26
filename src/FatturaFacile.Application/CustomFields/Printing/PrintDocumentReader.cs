// <copyright file="PrintDocumentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Reads the invoices, quotes and delivery notes of the current company.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="quoteItems">The quote lines.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="deliveryNoteItems">The delivery note lines.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per document table.")]
public sealed class PrintDocumentReader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<DeliveryNoteItem> deliveryNoteItems)
{
    /// <summary>Reads a document.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the templates read of it.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document does not exist in this company.</exception>
    public async Task<PrintDocumentSource> ReadAsync(string documentType, Guid id, CancellationToken cancellationToken) => documentType switch
    {
        "invoice" => await InvoiceAsync(id, cancellationToken).ConfigureAwait(false),
        "quote" => await QuoteAsync(id, cancellationToken).ConfigureAwait(false),
        "delivery_note" => await DeliveryNoteAsync(id, cancellationToken).ConfigureAwait(false),
        _ => throw CustomPrintTemplateErrors.DocumentNotFound(),
    };

    private static async Task<T> SingleAsync<T>(IRepository<T> repository, Guid id, CancellationToken cancellationToken)
        where T : class, IEntity =>
        (await repository.ListAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw CustomPrintTemplateErrors.DocumentNotFound();

    private static IReadOnlyDictionary<string, object?> Line(string description, decimal quantity, decimal unitPrice, decimal taxRate, decimal discount, decimal total) =>
        PrintMaps.Of(
            ("description", description),
            ("quantity", quantity),
            ("unit_price", unitPrice),
            ("tax_rate", taxRate),
            ("discount_percentage", discount),
            ("line_total", total));

    private async Task<PrintDocumentSource> InvoiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await SingleAsync(invoices, id, cancellationToken).ConfigureAwait(false);
        var lines = await invoiceItems.ListAsync(i => i.InvoiceId == id, cancellationToken).ConfigureAwait(false);
        return new PrintDocumentSource
        {
            ContactId = invoice.ContactId,
            Number = invoice.InvoiceNumber,
            Locale = invoice.Locale,
            Invoice = invoice,
            Document = PrintMaps.Of(
                ("number", invoice.InvoiceNumber),
                ("type", invoice.InvoiceType),
                ("date", PrintMaps.Day(invoice.Date)),
                ("due_date", PrintMaps.Day(invoice.DueDate)),
                ("currency", invoice.Currency),
                ("notes", invoice.Notes),
                ("reference", invoice.PaReferenceId)),
            Lines = [.. lines.OrderBy(l => l.Position).Select(l => Line(l.Description, l.Quantity, l.UnitPrice, l.TaxRate, l.DiscountPercentage, l.LineTotal))],
            Totals = PrintMaps.Of(
                ("net", invoice.TotalNet),
                ("fund", 0m),
                ("tax", invoice.TotalTax),
                ("gross", invoice.TotalGross),
                ("rounding", invoice.RoundingAmount),
                ("stamp_duty", invoice.StampDutyAmount),
                ("withholding_tax", 0m),
                ("enasarco", invoice.EnasarcoAmount),
                ("split_payment", invoice.SplitPayment ? invoice.TotalTax : 0m),
                ("due", invoice.ReceivableAmount),
                ("paid", invoice.TotalPaid),
                ("balance", invoice.ReceivableAmount - invoice.TotalPaid)),
            Payment = PrintMaps.Of(
                ("method", invoice.PaymentMethod),
                ("terms", invoice.PaymentTerms),
                ("bank_name", invoice.BankName),
                ("iban", invoice.BankIban)),
        };
    }

    private async Task<PrintDocumentSource> QuoteAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await SingleAsync(quotes, id, cancellationToken).ConfigureAwait(false);
        var lines = await quoteItems.ListAsync(i => i.QuoteId == id, cancellationToken).ConfigureAwait(false);
        return new PrintDocumentSource
        {
            ContactId = quote.ContactId,
            Number = quote.QuoteNumber,
            Locale = quote.Locale,
            Document = PrintMaps.Of(
                ("number", quote.QuoteNumber),
                ("type", "quote"),
                ("date", PrintMaps.Day(quote.Date)),
                ("valid_until", PrintMaps.Day(quote.ValidUntil)),
                ("currency", quote.Currency),
                ("notes", quote.Notes),
                ("custom_text", quote.CustomText)),
            Lines = [.. lines.OrderBy(l => l.Position).Select(l => Line(l.Description, l.Quantity, l.UnitPrice, l.TaxRate, l.DiscountPercentage, l.LineTotal))],
            Totals = PrintMaps.Of(("net", quote.TotalNet), ("tax", quote.TotalTax), ("gross", quote.TotalGross), ("due", quote.TotalGross)),
            Payment = PrintMaps.Of(("terms", quote.PaymentTerms)),
        };
    }

    private async Task<PrintDocumentSource> DeliveryNoteAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await SingleAsync(deliveryNotes, id, cancellationToken).ConfigureAwait(false);
        var lines = await deliveryNoteItems.ListAsync(i => i.DeliveryNoteId == id, cancellationToken).ConfigureAwait(false);
        return new PrintDocumentSource
        {
            ContactId = note.ContactId,
            Number = note.DdtNumber,
            Document = PrintMaps.Of(
                ("number", note.DdtNumber),
                ("type", "delivery_note"),
                ("date", PrintMaps.Day(note.Date)),
                ("notes", note.Notes)),
            Lines = [.. lines.OrderBy(l => l.Position).Select(l => PrintMaps.Of(("description", l.Description), ("quantity", l.Quantity)))],
        };
    }
}
