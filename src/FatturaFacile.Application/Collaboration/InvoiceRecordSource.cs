// <copyright file="InvoiceRecordSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The invoice records of collaboration.</summary>
/// <param name="rows">The invoice rows.</param>
/// <param name="executor">The query executor.</param>
public sealed class InvoiceRecordSource(IRepository<Invoice> rows, IQueryExecutor executor) : ICollaborationRecordSource
{
    /// <inheritdoc/>
    public string Key => "invoice";

    /// <inheritdoc/>
    public string Module => "invoicing";

    /// <inheritdoc/>
    public string Label => "Invoice";

    /// <inheritdoc/>
    public IReadOnlyList<string> LedgerTypes { get; } = ["Invoice"];

    /// <inheritdoc/>
    public async Task<CollaborationRecord?> FindAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
    {
        var found = await executor.ToListAsync(rows.Query().Where(r => r.TenantId == tenantId && r.Id == id).Take(1), cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : Present(found[0]);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<CollaborationRecord>> FindManyAsync(IReadOnlyCollection<Guid> ids, Guid tenantId, CancellationToken cancellationToken)
    {
        var found = await executor.ToListAsync(rows.Query().Where(r => r.TenantId == tenantId && ids.Contains(r.Id)), cancellationToken).ConfigureAwait(false);
        return [.. found.Select(Present)];
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<CollaborationRecord>> SearchAsync(string term, Guid tenantId, int limit, CancellationToken cancellationToken)
    {
        var query = Matching(term, tenantId).OrderBy(r => r.InvoiceNumber).ThenBy(r => r.Id).Take(limit);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(Present)];
    }

    private static CollaborationRecord Present(Invoice row) =>
        new(row.Id, row.InvoiceNumber, CollaborationText.Join(" ", CollaborationText.Day(row.Date), row.Currency, CollaborationText.Amount(row.TotalGross)), "/sales/invoices");

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private IQueryable<Invoice> Matching(string term, Guid tenantId) =>
        rows.Query()
            .Where(r => r.TenantId == tenantId
                && r.InvoiceNumber.ToLower().Contains(term));
}
