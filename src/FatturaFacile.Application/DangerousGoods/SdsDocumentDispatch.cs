// <copyright file="SdsDocumentDispatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>
/// First supply: the customer of a delivery note or invoice gets the active sheet of every dangerous product it never received.
/// </summary>
/// <param name="noteItems">The delivery note lines.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="profiles">The dangerous goods data of the products.</param>
/// <param name="contacts">The customers.</param>
/// <param name="dispatcher">The dispatcher.</param>
public sealed class SdsDocumentDispatch(
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<ProductDangerousProfile> profiles,
    IRepository<Contact> contacts,
    SdsDispatcher dispatcher)
{
    /// <summary>Stages the ledger rows of an issued delivery note.</summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows staged.</returns>
    public Task<int> ForDeliveryNoteAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return ForDeliveryNoteCoreAsync(note, cancellationToken);
    }

    /// <summary>Stages the ledger rows of a posted invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows staged.</returns>
    public async Task<int> ForInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        if (await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) is not { } invoice)
        {
            return 0;
        }

        var lines = await invoiceItems.ListAsync(i => i.InvoiceId == invoiceId && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        return await QueueAsync(invoice.ContactId, [.. lines.Select(l => l.ProductId!.Value)], "first_supply_invoice", new SdsSource("invoice", invoiceId), cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> ForDeliveryNoteCoreAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        var noteId = note.Id;
        var lines = await noteItems.ListAsync(i => i.DeliveryNoteId == noteId && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        return await QueueAsync(note.ContactId, [.. lines.Select(l => l.ProductId!.Value)], "first_supply_ddt", new SdsSource("ddt", noteId), cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> QueueAsync(Guid customerId, IReadOnlyList<Guid> productIds, string trigger, SdsSource source, CancellationToken cancellationToken)
    {
        if (productIds.Count == 0)
        {
            return 0;
        }

        var dangerous = await profiles.ListAsync(p => productIds.Contains(p.ProductId) && p.IsDangerousGood, cancellationToken).ConfigureAwait(false);
        if (dangerous.Count == 0 || await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) is not { } customer)
        {
            return 0;
        }

        var queued = 0;
        foreach (var productId in dangerous.Select(p => p.ProductId).Distinct())
        {
            var revision = await dispatcher.ResolveAsync(customer, productId, language: null, cancellationToken).ConfigureAwait(false);
            if (revision is not null && !await dispatcher.AlreadyDeliveredAsync(customerId, revision.Id, cancellationToken).ConfigureAwait(false))
            {
                _ = await dispatcher.QueueAsync(customer, revision, trigger, source, cancellationToken).ConfigureAwait(false);
                queued++;
            }
        }

        return queued;
    }
}
