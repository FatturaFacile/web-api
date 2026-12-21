// <copyright file="QuotePrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads a quote for printing: the document, the customer billing address, and the line items.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="items">The quote lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The addresses of the customers.</param>
public sealed class QuotePrintDocumentData(
    IRepository<Quote> quotes,
    IRepository<QuoteItem> items,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses) : IPrintDocumentData
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.Quote, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<PrintRenderData?> LoadAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
        if (quote is null)
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(quote.ContactId, cancellationToken).ConfigureAwait(false);
        var address = PrintContactAddresses.Pick(await addresses.ListAsync(a => a.ContactId == quote.ContactId, cancellationToken).ConfigureAwait(false));
        var rows = (await items.ListAsync(item => item.QuoteId == documentId, cancellationToken).ConfigureAwait(false))
            .OrderBy(item => item.Position)
            .ToList();
        var language = PrintRecipientLocale.Resolve(contact?.DocumentLanguage, documentLocale: null, contact?.Country);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Document.Number"] = quote.QuoteNumber,
            ["Document.Date"] = PrintValueFormat.Date(quote.Date),
            ["Document.DueDate"] = PrintValueFormat.Date(quote.ValidUntil),
            ["Document.Type"] = PrintDocumentTypes.Quote,
            ["Document.Currency"] = quote.Currency,
            ["Document.Language"] = language,
            ["Document.Notes"] = quote.Notes ?? string.Empty,
            ["Document.Totals.Net"] = PrintValueFormat.Money(quote.TotalNet),
            ["Document.Totals.Discount"] = PrintValueFormat.Money(quote.DiscountAmount),
            ["Document.Totals.Tax"] = PrintValueFormat.Money(quote.TotalTax),
            ["Document.Totals.GrandTotal"] = PrintValueFormat.Money(quote.TotalGross),
            ["Document.Payment.Terms"] = quote.PaymentTerms ?? string.Empty,
        };
        PrintContactValues.Apply(values, contact, address);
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
