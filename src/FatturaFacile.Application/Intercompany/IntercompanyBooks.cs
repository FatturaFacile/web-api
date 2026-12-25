// <copyright file="IntercompanyBooks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the issued and the supplier documents in the books of an entity.
/// </summary>
/// <param name="invoices">The issued documents.</param>
/// <param name="passives">The supplier documents.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
public sealed class IntercompanyBooks(IRepository<Invoice> invoices, IRepository<PassiveInvoice> passives, MemberTenantScope tenantScope)
{
    /// <summary>Lists the posted documents an entity issued to a contact up to a date, the oldest first.</summary>
    /// <param name="tenantId">The entity.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public Task<IReadOnlyList<Invoice>> IssuedAsync(Guid tenantId, Guid contactId, DateOnly asOf, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync<IReadOnlyList<Invoice>>(tenantId, async () =>
        {
            var rows = await invoices.ListAsync(
                i => i.ContactId == contactId && i.Status == InvoiceStatuses.Posted && i.InvoiceType != InvoiceTypes.Proforma && i.Date <= asOf,
                cancellationToken).ConfigureAwait(false);
            return [.. rows.OrderBy(i => i.Date).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)];
        });

    /// <summary>Lists the supplier documents of an entity from a supplier up to a date, the oldest first.</summary>
    /// <param name="tenantId">The entity.</param>
    /// <param name="supplierId">The supplier contact.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public Task<IReadOnlyList<PassiveInvoice>> ReceivedAsync(Guid tenantId, Guid supplierId, DateOnly asOf, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync<IReadOnlyList<PassiveInvoice>>(tenantId, async () =>
        {
            var rows = await passives.ListAsync(p => p.SupplierId == supplierId && p.Date <= asOf, cancellationToken).ConfigureAwait(false);
            return [.. rows.OrderBy(p => p.Date).ThenBy(p => p.InvoiceNumber, StringComparer.Ordinal)];
        });

    /// <summary>Reads a supplier document of an entity.</summary>
    /// <param name="tenantId">The entity.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or <see langword="null"/>.</returns>
    public Task<PassiveInvoice?> ReceivedDocumentAsync(Guid tenantId, Guid documentId, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync(tenantId, async () =>
            (await passives.ListAsync(p => p.Id == documentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault());

    /// <summary>Reads an issued document of an entity.</summary>
    /// <param name="tenantId">The entity.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or <see langword="null"/>.</returns>
    public Task<Invoice?> IssuedDocumentAsync(Guid tenantId, Guid documentId, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync(tenantId, async () =>
            (await invoices.ListAsync(i => i.Id == documentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault());
}
