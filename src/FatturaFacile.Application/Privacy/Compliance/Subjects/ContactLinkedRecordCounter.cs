// <copyright file="ContactLinkedRecordCounter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Counts the commercial records that reference a contact and are kept when the contact is erased.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="orders">The sales order repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="returns">The sales return repository.</param>
public sealed class ContactLinkedRecordCounter(
    IRepository<Quote> quotes,
    IRepository<SalesOrder> orders,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<Invoice> invoices,
    IRepository<SalesReturn> returns)
{
    /// <summary>
    /// Counts the rows of a linked table that reference the contact.
    /// </summary>
    /// <param name="table">The table name.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows.</returns>
    public Task<int> CountAsync(string table, Guid contactId, CancellationToken cancellationToken) => table switch
    {
        "quotes" => quotes.CountAsync(q => q.ContactId == contactId, cancellationToken),
        "sales_orders" => orders.CountAsync(o => o.ContactId == contactId, cancellationToken),
        "delivery_notes" => deliveryNotes.CountAsync(n => n.ContactId == contactId, cancellationToken),
        "invoices" => invoices.CountAsync(i => i.ContactId == contactId, cancellationToken),
        "sales_returns" => returns.CountAsync(r => r.ContactId == contactId, cancellationToken),
        _ => Task.FromResult(0),
    };
}
