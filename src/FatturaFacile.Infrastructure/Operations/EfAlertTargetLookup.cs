// <copyright file="EfAlertTargetLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.Operations;

/// <summary>
/// <see cref="IAlertTargetLookup"/> of the alert targets: contacts, quotes, sales orders, delivery notes and invoices are
/// looked up in the rows of the active tenant.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="salesOrders">The sales order repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
/// <param name="invoices">The invoice repository.</param>
public sealed class EfAlertTargetLookup(
    IRepository<Contact> contacts,
    IRepository<Quote> quotes,
    IRepository<SalesOrder> salesOrders,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<Invoice> invoices) : IAlertTargetLookup
{
    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(string alias, Guid id, CancellationToken cancellationToken) =>
        AlertTargetTypes.IsValid(alias)
        && id != Guid.Empty
        && await FindAsync(alias, id, cancellationToken).ConfigureAwait(false);

    private Task<bool> FindAsync(string alias, Guid id, CancellationToken cancellationToken) => alias switch
    {
        AlertTargetTypes.Contact => contacts.AnyAsync(c => c.Id == id, cancellationToken),
        AlertTargetTypes.Quote => quotes.AnyAsync(q => q.Id == id, cancellationToken),
        AlertTargetTypes.SalesOrder => salesOrders.AnyAsync(o => o.Id == id, cancellationToken),
        AlertTargetTypes.DeliveryNote => deliveryNotes.AnyAsync(n => n.Id == id, cancellationToken),
        _ => invoices.AnyAsync(i => i.Id == id, cancellationToken),
    };
}
