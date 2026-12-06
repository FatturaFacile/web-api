// <copyright file="InvoiceAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Builds the <see cref="InvoiceDto"/> of an invoice with its customer summary and its lines (Laravel "InvoiceResource"
/// with the "contact" and "items" relations loaded).
/// </summary>
/// <param name="lines">The line store.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InvoiceAssembler(InvoiceLineStore lines, IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>
    /// Creates the summary of a customer.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The summary, or <see langword="null"/>.</returns>
    public static InvoiceContactDto? Summarize(Contact? contact) => contact is null
        ? null
        : new InvoiceContactDto(contact.Id, contact.DisplayName, contact.Country, contact.VatNumber, contact.FiscalCode, contact.UidNumber, contact.SdiCode, contact.Pec);

    /// <summary>
    /// Loads the contact and the lines of an invoice and assembles its DTO.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice with its contact and lines.</returns>
    public Task<InvoiceDto> AssembleAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return AssembleCoreAsync(invoice, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of an invoice from already loaded parts.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="rows">The lines, in order.</param>
    /// <param name="contact">The contact, when visible.</param>
    /// <returns>The invoice with its contact and lines.</returns>
    public InvoiceDto Assemble(Invoice invoice, IEnumerable<InvoiceItem> rows, Contact? contact)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(rows);
        var items = rows.Select(mapper.Map<InvoiceItemDto>).ToList();
        return mapper.Map<InvoiceDto>(invoice) with { Contact = Summarize(contact), Items = items };
    }

    private async Task<InvoiceDto> AssembleCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(invoice.Id, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        return Assemble(invoice, rows, contact);
    }
}
