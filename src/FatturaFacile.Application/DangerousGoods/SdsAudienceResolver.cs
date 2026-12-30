// <copyright file="SdsAudienceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The business customers who bought a product within the last twelve months.</summary>
/// <param name="notes">The delivery notes.</param>
/// <param name="noteItems">Their lines.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
public sealed class SdsAudienceResolver(
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<Contact> contacts,
    IDateTimeProvider clock)
{
    private static readonly string[] InactiveInvoices = [InvoiceStatuses.Draft, "cancelled", "void", "voided", "rejected"];

    /// <summary>Finds the customers.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer ids.</returns>
    public async Task<IReadOnlyList<Guid>> CustomersWhoBoughtAsync(Guid productId, CancellationToken cancellationToken)
    {
        var cutoff = DateOnly.FromDateTime(clock.UtcNow).AddMonths(-12);
        var noteIds = (await noteItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false)).Select(i => i.DeliveryNoteId).Distinct().ToList();
        var fromNotes = await notes.ListAsync(n => noteIds.Contains(n.Id) && n.Date >= cutoff && n.Status != DeliveryNoteStatus.Draft && n.Status != "cancelled", cancellationToken).ConfigureAwait(false);
        var invoiceIds = (await invoiceItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false)).Select(i => i.InvoiceId).Distinct().ToList();
        var fromInvoices = await invoices.ListAsync(i => invoiceIds.Contains(i.Id) && i.Date >= cutoff && !InactiveInvoices.Contains(i.Status), cancellationToken).ConfigureAwait(false);
        var ids = fromNotes.Select(n => n.ContactId).Concat(fromInvoices.Select(i => i.ContactId)).Distinct().ToList();
        var found = await contacts.ListAsync(c => ids.Contains(c.Id) && (c.VatNumber != null || c.CompanyName != null), cancellationToken).ConfigureAwait(false);
        return [.. found.Select(c => c.Id)];
    }
}
