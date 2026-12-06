// <copyright file="EfRetentionTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.Privacy;

/// <summary>
/// The rows the retention purge reaches. Only the invoices (a fiscal archive the purge keeps) are stored by this API; the
/// leads, candidates and helpdesk tickets of the other modules are not ported, so their rules evaluate nothing.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
public sealed class EfRetentionTargets(IRepository<Invoice> invoices) : IRetentionTargets
{
    private const string InvoicesEntity = "invoices";

    /// <inheritdoc/>
    public Task<int> CountRowsAsync(string entityClass, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entityClass);
        return string.Equals(entityClass, InvoicesEntity, StringComparison.Ordinal)
            ? invoices.CountAsync(predicate: null, cancellationToken)
            : Task.FromResult(0);
    }

    /// <inheritdoc/>
    public Task<RetentionTargetOutcome> PurgeExpiredAsync(DataRetentionRule rule, DateTime cutoff, bool dryRun, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return Task.FromResult(new RetentionTargetOutcome(0, 0));
    }
}
