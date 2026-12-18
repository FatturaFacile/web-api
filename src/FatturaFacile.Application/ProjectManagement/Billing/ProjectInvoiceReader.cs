// <copyright file="ProjectInvoiceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Reads what the sales invoices linked to a project billed.</summary>
/// <param name="invoices">The sales invoices.</param>
public sealed class ProjectInvoiceReader(IRepository<Invoice> invoices)
{
    /// <summary>Gets the net amount of the issued invoices of a project, less its credit notes.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The billed revenue.</returns>
    public async Task<decimal> BilledRevenueAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await invoices.ListAsync(i => i.ProjectId == projectId && i.Status == InvoiceStatuses.Posted, cancellationToken).ConfigureAwait(false);
        return CostFigures.Amount(found.Sum(i => i.IsCreditNote ? -i.TotalNet : i.TotalNet));
    }

    /// <summary>Gets the net amount of the invoices of a project not issued yet.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft billing.</returns>
    public async Task<decimal> DraftBillingAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await invoices.ListAsync(i => i.ProjectId == projectId && i.Status == InvoiceStatuses.Draft, cancellationToken).ConfigureAwait(false);
        return CostFigures.Amount(found.Where(i => !i.IsCreditNote).Sum(i => i.TotalNet));
    }

    /// <summary>Counts the invoices of a project not issued yet.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of drafts.</returns>
    public Task<int> DraftCountAsync(Guid projectId, CancellationToken cancellationToken) =>
        invoices.CountAsync(i => i.ProjectId == projectId && i.Status == InvoiceStatuses.Draft, cancellationToken);
}
