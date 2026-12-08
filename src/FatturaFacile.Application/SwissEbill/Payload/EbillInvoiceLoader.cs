// <copyright file="EbillInvoiceLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Loads an invoice of the active tenant with what its eBill needs.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The contact addresses.</param>
public sealed class EbillInvoiceLoader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses)
{
    /// <summary>
    /// Loads the data.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    /// <exception cref="EntityNotFoundException">The invoice does not exist.</exception>
    public async Task<EbillInvoiceData> LoadAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not { IsDeleted: false })
        {
            throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        }

        var lines = await items.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var tenant = invoice.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var contactId = invoice.ContactId;
        var places = await addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        var ordered = places.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).ToList();
        var address = ordered.FirstOrDefault(a => string.Equals(a.Type, ContactAddressTypes.Billing, StringComparison.Ordinal))
            ?? ordered.FirstOrDefault(a => a.IsDefault)
            ?? ordered.FirstOrDefault();
        return new EbillInvoiceData(invoice, [.. lines.OrderBy(l => l.Position).ThenBy(l => l.Id)], tenant, contact, address);
    }
}
