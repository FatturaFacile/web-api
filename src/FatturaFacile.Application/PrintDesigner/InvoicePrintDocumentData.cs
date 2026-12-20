// <copyright file="InvoicePrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads an invoice for the preview of an invoice template.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="contacts">The customers.</param>
public sealed class InvoicePrintDocumentData(IRepository<Invoice> invoices, IRepository<InvoiceItem> items, IRepository<Contact> contacts) : IPrintDocumentData
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.Invoice, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<PrintRenderData?> LoadAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
        if (invoice is null)
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var rows = (await items.ListAsync(item => item.InvoiceId == documentId, cancellationToken).ConfigureAwait(false)).OrderBy(item => item.Position).ToList();
        var language = PrintRecipientLocale.Resolve(contact?.DocumentLanguage, invoice.Locale, contact?.Country);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Document.Number"] = invoice.InvoiceNumber,
            ["Document.Date"] = PrintValueFormat.Date(invoice.Date),
            ["Document.DueDate"] = PrintValueFormat.Date(invoice.DueDate),
            ["Document.Type"] = invoice.InvoiceType,
            ["Document.Currency"] = invoice.Currency,
            ["Document.Language"] = language,
            ["Document.Notes"] = invoice.Notes ?? string.Empty,
            ["Document.SplitPayment"] = invoice.SplitPayment ? "1" : string.Empty,
            ["Document.ReverseCharge"] = invoice.ReverseCharge ? "1" : string.Empty,
            ["Document.Totals.Net"] = PrintValueFormat.Money(invoice.TotalNet),
            ["Document.Totals.Discount"] = PrintValueFormat.Money(invoice.DiscountAmount),
            ["Document.Totals.Tax"] = PrintValueFormat.Money(invoice.TotalTax),
            ["Document.Totals.GrandTotal"] = PrintValueFormat.Money(invoice.TotalGross),
            ["Document.Totals.AmountDue"] = PrintValueFormat.Money(invoice.ReceivableAmount),
            ["Document.Payment.Method"] = invoice.PaymentMethod ?? string.Empty,
            ["Document.Payment.Terms"] = invoice.PaymentTerms ?? string.Empty,
            ["Document.Payment.Iban"] = invoice.BankIban ?? string.Empty,
        };
        PrintContactValues.Apply(values, contact);
        var lines = rows.ConvertAll(item => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Line.Position"] = item.Position.ToString(CultureInfo.InvariantCulture),
            ["Line.Description"] = item.Description,
            ["Line.Quantity"] = PrintValueFormat.Quantity(item.Quantity),
            ["Line.Unit"] = item.Uom,
            ["Line.UnitPrice"] = PrintValueFormat.Money(item.UnitPrice),
            ["Line.TaxRate"] = PrintValueFormat.Quantity(item.TaxRate),
            ["Line.Discount"] = PrintValueFormat.Quantity(item.DiscountPercentage),
            ["Line.Total"] = PrintValueFormat.Money(item.LineTotal),
        });
        return new PrintRenderData(values, lines, language);
    }
}
