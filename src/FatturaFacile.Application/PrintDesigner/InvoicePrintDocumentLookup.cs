// <copyright file="InvoicePrintDocumentLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the invoices of the company for the preview of an invoice template.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
public sealed class InvoicePrintDocumentLookup(IRepository<Invoice> invoices, IRepository<Contact> contacts) : IPrintDocumentLookup
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.Invoice, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PrintDocumentLookupItemDto>> LookupAsync(string? search, int limit, CancellationToken cancellationToken)
    {
        var term = search?.Trim();
        var rows = await invoices.ListAsync(
            string.IsNullOrEmpty(term) ? null : invoice => invoice.InvoiceNumber.Contains(term),
            cancellationToken).ConfigureAwait(false);
        var page = rows.OrderByDescending(invoice => invoice.Date).ThenByDescending(invoice => invoice.Id).Take(limit).ToList();
        var ids = page.Select(invoice => invoice.ContactId).Distinct().ToList();
        var recipients = (await contacts.ListAsync(contact => ids.Contains(contact.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(contact => contact.Id);
        return
        [
            .. page.Select(invoice =>
            {
                _ = recipients.TryGetValue(invoice.ContactId, out var contact);
                var label = $"{invoice.InvoiceNumber} · {contact?.DisplayName}".Trim();
                return new PrintDocumentLookupItemDto(invoice.Id, invoice.InvoiceNumber, label, PrintRecipientLocale.Resolve(contact?.DocumentLanguage, invoice.Locale, contact?.Country));
            }),
        ];
    }
}
