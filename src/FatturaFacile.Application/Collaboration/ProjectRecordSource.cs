// <copyright file="ProjectRecordSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The project records of collaboration.</summary>
/// <param name="rows">The project rows.</param>
/// <param name="executor">The query executor.</param>
public sealed class ProjectRecordSource(IRepository<PrjProject> rows, IQueryExecutor executor) : ICollaborationRecordSource
{
    /// <inheritdoc/>
    public string Key => "project";

    /// <inheritdoc/>
    public string Module => "projects";

    /// <inheritdoc/>
    public string Label => "Project";

    /// <inheritdoc/>
    public IReadOnlyList<string> LedgerTypes { get; } = ["Project", "PrjProject"];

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
        var query = Matching(term, tenantId).OrderBy(r => r.ProjectNumber).ThenBy(r => r.Id).Take(limit);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(Present)];
    }

    private static CollaborationRecord Present(PrjProject row) =>
        new(row.Id, row.Name, row.ProjectNumber, "/projects");

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private IQueryable<PrjProject> Matching(string term, Guid tenantId) =>
        rows.Query()
            .Where(r => r.TenantId == tenantId
                && (r.ProjectNumber.ToLower().Contains(term)
                    || r.Name.ToLower().Contains(term)));
}
