// <copyright file="CustomsInvoiceLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs;

/// <summary>Reads and writes the invoices a declaration clears.</summary>
/// <param name="links">The links.</param>
/// <param name="invoices">The invoices.</param>
public sealed class CustomsInvoiceLinks(IRepository<CustomsDeclarationInvoice> links, IRepository<Invoice> invoices)
{
    /// <summary>Gets the linked invoices, by number.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices.</returns>
    public async Task<IReadOnlyList<Invoice>> LinkedAsync(Guid declarationId, CancellationToken cancellationToken)
    {
        var found = await links.ListAsync(l => l.DeclarationId == declarationId, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return [];
        }

        var ids = found.Select(l => l.InvoiceId).ToList();
        var linked = await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        return [.. linked.OrderBy(i => i.InvoiceNumber, StringComparer.Ordinal)];
    }

    /// <summary>Links the invoices not linked yet. The caller saves.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="invoiceIds">The invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of links added.</returns>
    public Task<int> AddAsync(Guid declarationId, IReadOnlyList<Guid> invoiceIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoiceIds);
        return AddCoreAsync(declarationId, invoiceIds, cancellationToken);
    }

    private async Task<int> AddCoreAsync(Guid declarationId, IReadOnlyList<Guid> invoiceIds, CancellationToken cancellationToken)
    {
        var existing = (await links.ListAsync(l => l.DeclarationId == declarationId, cancellationToken).ConfigureAwait(false))
            .Select(l => l.InvoiceId)
            .ToHashSet();
        var added = invoiceIds.Distinct().Where(id => !existing.Contains(id)).ToList();
        foreach (var id in added)
        {
            await links.AddAsync(new CustomsDeclarationInvoice { DeclarationId = declarationId, InvoiceId = id }, cancellationToken).ConfigureAwait(false);
        }

        return added.Count;
    }
}
