// <copyright file="ConsolidationRunStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Loads consolidation runs and their rows for the handlers that work on a run, and builds the DTOs of runs with their adjustments. A
/// missing run (or one of another tenant) is a 404.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="balances">The run balance repository.</param>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="lines">The adjustment line repository.</param>
public sealed class ConsolidationRunStore(
    IRepository<ConsolidationRun> runs,
    IRepository<ConsolidationRunBalance> balances,
    IRepository<ConsolidationAdjustment> adjustments,
    IRepository<ConsolidationAdjustmentLine> lines)
{
    /// <summary>
    /// Loads a run.
    /// </summary>
    /// <param name="id">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The run does not exist.</exception>
    public async Task<ConsolidationRun> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingRun();

    /// <summary>
    /// Lists the runs of a group, the latest period and the highest version first.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="fiscalPeriodId">The fiscal period to keep, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs.</returns>
    public async Task<IReadOnlyList<ConsolidationRun>> ListAsync(Guid groupId, Guid? fiscalPeriodId, CancellationToken cancellationToken)
    {
        var rows = await runs.ListAsync(r => r.GroupId == groupId && (fiscalPeriodId == null || r.FiscalPeriodId == fiscalPeriodId), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.PeriodEnd).ThenByDescending(r => r.Version)];
    }

    /// <summary>
    /// Finds the version of the next run of a group for a fiscal period.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="fiscalPeriodId">The fiscal period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One more than the highest version so far, 1 for the first run.</returns>
    public async Task<int> NextVersionAsync(Guid groupId, Guid fiscalPeriodId, CancellationToken cancellationToken)
    {
        var rows = await runs.ListAsync(r => r.GroupId == groupId && r.FiscalPeriodId == fiscalPeriodId, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? 1 : rows.Max(r => r.Version) + 1;
    }

    /// <summary>
    /// Loads the balances of a run.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances.</returns>
    public Task<IReadOnlyList<ConsolidationRunBalance>> BalancesAsync(Guid runId, CancellationToken cancellationToken) =>
        balances.ListAsync(b => b.RunId == runId, cancellationToken);

    /// <summary>
    /// Loads the lines of all the adjustments of a run.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<ConsolidationAdjustmentLine>> LinesAsync(Guid runId, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.RunId == runId, cancellationToken);

    /// <summary>
    /// Builds the DTO of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="withAdjustments">Whether the adjustments with their lines are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<ConsolidationRunDto> PresentAsync(ConsolidationRun run, bool withAdjustments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PresentCoreAsync(run, withAdjustments, cancellationToken);
    }

    private async Task<ConsolidationRunDto> PresentCoreAsync(ConsolidationRun run, bool withAdjustments, CancellationToken cancellationToken)
    {
        if (!withAdjustments)
        {
            return ConsolidationRunDto.From(run, adjustments: null);
        }

        var rows = await adjustments.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var allLines = await LinesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var ordered = rows
            .OrderBy(a => ConsolidationVocabulary.AdjustmentTypes.ToList().IndexOf(a.AdjustmentType))
            .ThenBy(a => a.Description, StringComparer.Ordinal)
            .ThenBy(a => a.Id)
            .Select(a => ConsolidationAdjustmentDto.From(a, allLines.Where(l => l.AdjustmentId == a.Id)))
            .ToList();
        return ConsolidationRunDto.From(run, ordered);
    }
}
