// <copyright file="DeliveryNoteAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Builds the <see cref="DeliveryNoteDto"/> of a delivery note with its contact summary and its lines (Laravel
/// "DeliveryNoteResource" with the "contact" and "items" relations loaded). A note that does not show prices leaves the
/// unit price and the tax rate of its lines out.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DeliveryNoteAssembler(IRepository<DeliveryNoteItem> items, IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>
    /// Creates the summary of a customer.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The summary, or <see langword="null"/>.</returns>
    public static DeliveryNoteContactDto? Summarize(Contact? contact) => contact is null ? null : new DeliveryNoteContactDto(contact.Id, contact.DisplayName);

    /// <summary>
    /// Loads the lines of a delivery note, and its contact when asked, and assembles its DTO.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="withContact">Whether the contact summary is loaded (the notes created by a conversion carry only their lines).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The note with its lines and, when asked, its contact.</returns>
    public Task<DeliveryNoteDto> AssembleAsync(DeliveryNote note, bool withContact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return AssembleCoreAsync(note, withContact, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of a delivery note from already loaded parts.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="rows">The lines, in order.</param>
    /// <param name="contact">The contact, when visible.</param>
    /// <returns>The note with its contact and lines.</returns>
    public DeliveryNoteDto Assemble(DeliveryNote note, IEnumerable<DeliveryNoteItem> rows, Contact? contact)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(rows);
        var lines = rows.Select(mapper.Map<DeliveryNoteItemDto>).Select(line => note.ShowPrices ? line : line with { UnitPrice = null, TaxRate = null }).ToList();
        return mapper.Map<DeliveryNoteDto>(note) with { Contact = Summarize(contact), Items = lines };
    }

    private async Task<DeliveryNoteDto> AssembleCoreAsync(DeliveryNote note, bool withContact, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.DeliveryNoteId == note.Id, cancellationToken).ConfigureAwait(false);
        var contact = withContact ? await contacts.GetByIdAsync(note.ContactId, cancellationToken).ConfigureAwait(false) : null;
        return Assemble(note, rows.OrderBy(i => i.Position).ThenBy(i => i.Id), contact);
    }
}
