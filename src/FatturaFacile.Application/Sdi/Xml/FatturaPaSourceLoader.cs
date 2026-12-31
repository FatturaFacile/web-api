// <copyright file="FatturaPaSourceLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Reads the FatturaPA source of a sales invoice of the current tenant.
/// </summary>
/// <param name="stores">The repositories.</param>
public sealed class FatturaPaSourceLoader(FatturaPaSourceRepositories stores)
{
    /// <summary>
    /// Loads an invoice with everything its file needs.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The source.</returns>
    /// <exception cref="EntityNotFoundException">The invoice does not exist for the current tenant.</exception>
    public async Task<FatturaPaSource> LoadAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await stores.Invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        var tenantId = invoice.TenantId ?? Guid.Empty;
        var tenant = await stores.Tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var contact = await stores.Contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), invoice.ContactId);

        var addresses = await stores.Addresses
            .ListAsync(a => a.ContactId == contact.Id && a.Type == ContactAddressTypes.Billing, cancellationToken)
            .ConfigureAwait(false);
        var rows = await stores.Items.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        List<InvoiceItem> items = [.. rows.OrderBy(i => i.Position).ThenBy(i => i.Id)];
        var installments = await stores.Installments.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var declaration = invoice.DeclarationOfIntentId is { } declarationId
            ? await stores.Declarations.GetByIdAsync(declarationId, cancellationToken).ConfigureAwait(false)
            : null;

        // A document raised against an internal one, such as its credit note, is internal too.
        var excluded = invoice.ExcludedFromSdi
            || (invoice.RelatedInvoiceId is { } relatedId
                && await stores.Invoices.GetByIdAsync(relatedId, cancellationToken).ConfigureAwait(false) is { ExcludedFromSdi: true });

        return new FatturaPaSource(invoice, tenant, contact)
        {
            ExcludedFromSdi = excluded,
            Address = addresses.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).FirstOrDefault(),
            Items = items,
            Installments = [.. installments.OrderBy(i => i.Sequence)],
            Declaration = declaration,
            Linked = await LinkedAsync(invoice, cancellationToken).ConfigureAwait(false),
            Advances = await AdvancesAsync(items, cancellationToken).ConfigureAwait(false),
            DeliveryNotes = await DeliveryNotesAsync(items, cancellationToken).ConfigureAwait(false),
        };
    }

    private static Dictionary<Guid, List<int>> LinesBy(IReadOnlyList<InvoiceItem> items, Func<InvoiceItem, Guid?> key) =>
        items
            .Select((item, index) => (Key: key(item), Number: index + 1))
            .Where(pair => pair.Key is not null)
            .GroupBy(pair => pair.Key!.Value)
            .ToDictionary(group => group.Key, group => group.Select(pair => pair.Number).ToList());

    private async Task<LinkedDocumentReference?> LinkedAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice.SourcePassiveInvoiceId is { } passiveId
            && await stores.PassiveInvoices.GetByIdAsync(passiveId, cancellationToken).ConfigureAwait(false) is { } source)
        {
            return new LinkedDocumentReference(source.InvoiceNumber, source.Date, []);
        }

        var related = invoice.RelatedInvoiceId is { } relatedId
            ? await stores.Invoices.GetByIdAsync(relatedId, cancellationToken).ConfigureAwait(false)
            : null;
        return related is null ? null : new LinkedDocumentReference(related.InvoiceNumber, related.Date, []);
    }

    private async Task<IReadOnlyList<LinkedDocumentReference>> AdvancesAsync(IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var lines = LinesBy(items, item => item.DeductedInvoiceItemId);
        if (lines.Count == 0)
        {
            return [];
        }

        var ids = lines.Keys.ToList();
        var deducted = await stores.Items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var references = new List<LinkedDocumentReference>();
        foreach (var group in deducted.GroupBy(i => i.InvoiceId))
        {
            var advance = await stores.Invoices.GetByIdAsync(group.Key, cancellationToken).ConfigureAwait(false);
            if (advance is null)
            {
                continue;
            }

            var siblings = await stores.Items.ListAsync(i => i.InvoiceId == group.Key, cancellationToken).ConfigureAwait(false);
            List<Guid> order = [.. siblings.OrderBy(i => i.Position).ThenBy(i => i.Id).Select(i => i.Id)];
            references.AddRange(group.Select(item => new LinkedDocumentReference(advance.InvoiceNumber, advance.Date, lines[item.Id], order.IndexOf(item.Id) + 1)));
        }

        return [.. references.OrderBy(r => r.Date).ThenBy(r => r.Number, StringComparer.Ordinal).ThenBy(r => r.Item)];
    }

    private async Task<IReadOnlyList<LinkedDocumentReference>> DeliveryNotesAsync(IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var lines = LinesBy(items, item => item.DeliveryNoteItemId);
        if (lines.Count == 0)
        {
            return [];
        }

        var ids = lines.Keys.ToList();
        var billed = await stores.DeliveryNoteItems.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var references = new List<LinkedDocumentReference>();
        foreach (var group in billed.GroupBy(i => i.DeliveryNoteId))
        {
            if (await stores.DeliveryNotes.GetByIdAsync(group.Key, cancellationToken).ConfigureAwait(false) is { } note)
            {
                references.Add(new LinkedDocumentReference(note.DdtNumber, note.Date, [.. group.SelectMany(i => lines[i.Id]).Distinct().Order()]));
            }
        }

        return [.. references.OrderBy(r => r.Date).ThenBy(r => r.Number, StringComparer.Ordinal)];
    }
}
