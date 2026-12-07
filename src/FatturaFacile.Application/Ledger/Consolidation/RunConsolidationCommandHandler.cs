// <copyright file="RunConsolidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="RunConsolidationCommand"/>: loads the inputs of an active group that has members, consolidates them, and saves the
/// run with its balances, adjustments and snapshots as the next version of the group and period. The run is returned with its
/// adjustments.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="loader">The inputs loader.</param>
/// <param name="store">The run store.</param>
/// <param name="runs">The run repository.</param>
/// <param name="balances">The run balance repository.</param>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="lines">The adjustment line repository.</param>
/// <param name="unitOfWork">The unit of work, saved before the run is read back.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the run: the inputs, the engine and the tables it writes.")]
public sealed class RunConsolidationCommandHandler(
    ConsolidationGroupStore groups,
    ConsolidationInputsLoader loader,
    ConsolidationRunStore store,
    IRepository<ConsolidationRun> runs,
    IRepository<ConsolidationRunBalance> balances,
    IRepository<ConsolidationAdjustment> adjustments,
    IRepository<ConsolidationAdjustmentLine> lines,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunConsolidationCommand, ConsolidationRunDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationRunDto> Handle(RunConsolidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationRunDto> HandleCoreAsync(RunConsolidationCommand command, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        if (!group.IsActive)
        {
            throw ConsolidationErrors.Invalid("group_id", ConsolidationErrors.GroupInactiveMessage);
        }

        if ((await groups.MembersAsync(group.Id, cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            throw ConsolidationErrors.Invalid("group_id", ConsolidationErrors.GroupEmptyMessage);
        }

        var periodId = command.FiscalPeriodId!.Value;
        var inputs = await loader.LoadAsync(group, periodId, cancellationToken).ConfigureAwait(false);
        var version = await store.NextVersionAsync(group.Id, periodId, cancellationToken).ConfigureAwait(false);
        var run = new ConsolidationRun(group.Id, periodId, inputs.YearStart, inputs.PeriodStart, inputs.PeriodEnd, version, group.GroupCurrency, ConsolidationFingerprint.Compute(inputs));
        var outcome = ConsolidationEngine.Compute(run.Id, inputs);
        run.Snapshot(
            ConsolidationSnapshots.Members(inputs),
            ConsolidationSnapshots.Mappings(inputs),
            ConsolidationSnapshots.Rates(inputs),
            ConsolidationSnapshots.Warnings(outcome.Warnings),
            ConsolidationSnapshots.Totals(outcome.Totals),
            ConsolidationSnapshots.Inputs(inputs));
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var balance in outcome.Balances)
        {
            await balances.AddAsync(balance, cancellationToken).ConfigureAwait(false);
        }

        foreach (var posted in outcome.Adjustments)
        {
            await adjustments.AddAsync(posted.Adjustment, cancellationToken).ConfigureAwait(false);
            foreach (var line in posted.Lines)
            {
                await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(run, withAdjustments: true, cancellationToken).ConfigureAwait(false);
    }
}
