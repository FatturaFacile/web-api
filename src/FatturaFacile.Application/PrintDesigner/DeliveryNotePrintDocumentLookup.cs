// <copyright file="DeliveryNotePrintDocumentLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the delivery notes of the company for the preview of a DDT template.</summary>
/// <param name="notes">The delivery notes.</param>
/// <param name="contacts">The contacts.</param>
public sealed class DeliveryNotePrintDocumentLookup(IRepository<DeliveryNote> notes, IRepository<Contact> contacts) : IPrintDocumentLookup
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.DeliveryNoteDdt, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PrintDocumentLookupItemDto>> LookupAsync(string? search, int limit, CancellationToken cancellationToken)
    {
        var term = search?.Trim();
        var rows = await notes.ListAsync(
            string.IsNullOrEmpty(term) ? null : note => note.DdtNumber.Contains(term),
            cancellationToken).ConfigureAwait(false);
        var page = rows.OrderByDescending(note => note.Date).ThenByDescending(note => note.Id).Take(limit).ToList();
        var ids = page.Select(note => note.ContactId).Distinct().ToList();
        var recipients = (await contacts.ListAsync(contact => ids.Contains(contact.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(contact => contact.Id);
        return
        [
            .. page.Select(note =>
            {
                _ = recipients.TryGetValue(note.ContactId, out var contact);
                var label = $"{note.DdtNumber} · {contact?.DisplayName}".Trim();
                return new PrintDocumentLookupItemDto(note.Id, note.DdtNumber, label, PrintRecipientLocale.Resolve(contact?.DocumentLanguage, documentLocale: null, contact?.Country));
            }),
        ];
    }
}
