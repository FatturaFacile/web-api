// <copyright file="ConsolidationRunEraser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Removes consolidation runs together with their balances, adjustments and adjustment lines: the soft delete of a run does not cascade
/// like the foreign keys of the Laravel tables do.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="balances">The run balance repository.</param>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="lines">The adjustment line repository.</param>
public sealed class ConsolidationRunEraser(
    IRepository<ConsolidationRun> runs,
    IRepository<ConsolidationRunBalance> balances,
    IRepository<ConsolidationAdjustment> adjustments,
    IRepository<ConsolidationAdjustmentLine> lines)
{
    /// <summary>
    /// Removes a run with its balances, adjustments and lines.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public Task RemoveAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return RemoveCoreAsync(run, cancellationToken);
    }

    /// <summary>
    /// Removes all the runs of a group with their rows.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveOfGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        foreach (var run in await runs.ListAsync(r => r.GroupId == groupId, cancellationToken).ConfigureAwait(false))
        {
            await RemoveCoreAsync(run, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Tells whether a group has a locked run.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when at least one run of the group is locked.</returns>
    public Task<bool> HasLockedRunAsync(Guid groupId, CancellationToken cancellationToken) =>
        runs.AnyAsync(r => r.GroupId == groupId && r.Status == ConsolidationVocabulary.StatusLocked, cancellationToken);

    private async Task RemoveCoreAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        foreach (var line in await lines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        foreach (var adjustment in await adjustments.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false))
        {
            adjustments.Remove(adjustment);
        }

        foreach (var balance in await balances.ListAsync(b => b.RunId == run.Id, cancellationToken).ConfigureAwait(false))
        {
            balances.Remove(balance);
        }

        runs.Remove(run);
    }
}
