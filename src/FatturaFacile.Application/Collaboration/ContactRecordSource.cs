// <copyright file="ContactRecordSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The contact records of collaboration.</summary>
/// <param name="rows">The contact rows.</param>
/// <param name="executor">The query executor.</param>
public sealed class ContactRecordSource(IRepository<Contact> rows, IQueryExecutor executor) : ICollaborationRecordSource
{
    /// <inheritdoc/>
    public string Key => "contact";

    /// <inheritdoc/>
    public string Module => "crm";

    /// <inheritdoc/>
    public string Label => "Contact";

    /// <inheritdoc/>
    public IReadOnlyList<string> LedgerTypes { get; } = ["Contact"];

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
        var query = Matching(term, tenantId).OrderBy(r => r.CompanyName).ThenBy(r => r.Id).Take(limit);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(Present)];
    }

    private static CollaborationRecord Present(Contact row) =>
        new(row.Id, CollaborationText.Join(" ", row.CompanyName, row.FirstName, row.LastName) ?? string.Empty, CollaborationText.Join(" - ", row.Email, row.VatNumber), "/crm/clients");

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One condition per searched column.")]
    private IQueryable<Contact> Matching(string term, Guid tenantId) =>
        rows.Query()
            .Where(r => r.TenantId == tenantId
                && ((r.CompanyName ?? string.Empty).ToLower().Contains(term)
                    || (r.FirstName ?? string.Empty).ToLower().Contains(term)
                    || (r.LastName ?? string.Empty).ToLower().Contains(term)
                    || (r.Email ?? string.Empty).ToLower().Contains(term)
                    || (r.VatNumber ?? string.Empty).ToLower().Contains(term)
                    || (r.FiscalCode ?? string.Empty).ToLower().Contains(term)));
}
