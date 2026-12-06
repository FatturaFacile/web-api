// <copyright file="IRetentionTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// The access of the retention purge to the rows of the other modules.
/// </summary>
public interface IRetentionTargets
{
    /// <summary>
    /// Counts the rows of an entity of the tenant (the rows a statutory rule keeps).
    /// </summary>
    /// <param name="entityClass">The stored entity (a table name).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows; zero for an entity the API does not store.</returns>
    public Task<int> CountRowsAsync(string entityClass, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes or anonymizes the rows a rule finds expired (without saving: the caller commits the unit of work).
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="cutoff">The instant before which the rows are expired.</param>
    /// <param name="dryRun">Whether to only count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; empty for a module the API does not store.</returns>
    public Task<RetentionTargetOutcome> PurgeExpiredAsync(DataRetentionRule rule, DateTime cutoff, bool dryRun, CancellationToken cancellationToken);
}
