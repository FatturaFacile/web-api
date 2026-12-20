// <copyright file="PassiveInvoiceSourceLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Loads a supplier invoice of the company with its supplier, the address of the supplier and its lines.</summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="lines">The lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses of the contacts.</param>
public sealed class PassiveInvoiceSourceLoader(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> lines,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses)
{
    /// <summary>Loads the supplier invoice.</summary>
    /// <param name="id">The supplier invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier invoice with its data.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The supplier invoice does not exist in the company.</exception>
    public async Task<PassiveInvoiceSource> LoadAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EsterometroErrors.PassiveInvoiceNotFound();
        var supplier = await contacts.GetByIdAsync(invoice.SupplierId, cancellationToken).ConfigureAwait(false);
        var found = await addresses.ListAsync(a => a.ContactId == invoice.SupplierId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        return new PassiveInvoiceSource(invoice, supplier, found.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).FirstOrDefault(), [.. rows.OrderBy(l => l.LineNumber).ThenBy(l => l.Id)]);
    }
}
