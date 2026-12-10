// <copyright file="AuditExportFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Finds an export of the current tenant by the id of the URL.
/// </summary>
/// <param name="exports">The exports.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenantProvider">The tenant scope.</param>
public sealed class AuditExportFinder(IRepository<AuditExport> exports, IQueryExecutor executor, ITenantProvider tenantProvider)
{
    /// <summary>
    /// Formats the day of a window.
    /// </summary>
    /// <param name="value">The day.</param>
    /// <returns>The day as "yyyy-MM-dd".</returns>
    public static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Finds an export.
    /// </summary>
    /// <param name="id">The id as the client sent it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The export, or <see langword="null"/> for an id that is not a UUID, does not exist or belongs to another tenant.</returns>
    public Task<AuditExport?> FindAsync(string id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(id);
        return FindCoreAsync(id, cancellationToken);
    }

    private async Task<AuditExport?> FindCoreAsync(string id, CancellationToken cancellationToken)
    {
        if (!Guid.TryParseExact(id, "D", out var exportId))
        {
            return null;
        }

        var tenantId = tenantProvider.TenantId;
        var found = await executor.ToListAsync(exports.Query().Where(e => e.TenantId == tenantId && e.Id == exportId).Take(1), cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }
}
