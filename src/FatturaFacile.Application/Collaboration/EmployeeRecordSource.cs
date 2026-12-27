// <copyright file="EmployeeRecordSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The employee records of collaboration.</summary>
/// <param name="rows">The employee rows.</param>
/// <param name="executor">The query executor.</param>
public sealed class EmployeeRecordSource(IRepository<Employee> rows, IQueryExecutor executor) : ICollaborationRecordSource
{
    /// <inheritdoc/>
    public string Key => "employee";

    /// <inheritdoc/>
    public string Module => "hr";

    /// <inheritdoc/>
    public string Label => "Employee";

    /// <inheritdoc/>
    public IReadOnlyList<string> LedgerTypes { get; } = ["Employee"];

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
        var query = Matching(term, tenantId).OrderBy(r => r.FullName).ThenBy(r => r.Id).Take(limit);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(Present)];
    }

    private static CollaborationRecord Present(Employee row) =>
        new(row.Id, row.FullName, row.EmployeeNumber, "/hr/employees/" + row.Id.ToString("D"));

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private IQueryable<Employee> Matching(string term, Guid tenantId) =>
        rows.Query()
            .Where(r => r.TenantId == tenantId
                && (r.FullName.ToLower().Contains(term)
                    || r.EmployeeNumber.ToLower().Contains(term)
                    || r.WorkEmail.ToLower().Contains(term)));
}
