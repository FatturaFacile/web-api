// <copyright file="AutoLevelMrpRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Places the proposed, not manually moved production orders again with finite capacity.</summary>
/// <param name="runs">The runs.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="blocks">The blocks.</param>
/// <param name="loader">The loader.</param>
/// <param name="store">The store.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class AutoLevelMrpRunCommandHandler(
    IRepository<MrpRunExecution> runs,
    IRepository<MrpActionProposal> proposals,
    IRepository<MrpScheduleBlock> blocks,
    MrpSnapshotLoader loader,
    MrpPlanStore store,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AutoLevelMrpRunCommand, MrpAutoLevelDto>
{
    /// <inheritdoc/>
    public Task<MrpAutoLevelDto> Handle(AutoLevelMrpRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsMovable(MrpActionProposal proposal, HashSet<Guid> manual, MrpSnapshot snapshot)
    {
        var proposedProduction = string.Equals(proposal.ProposalType, MrpVocabulary.ProductionProposal, StringComparison.Ordinal)
            && string.Equals(proposal.Status, MrpVocabulary.Proposed, StringComparison.Ordinal);
        return proposedProduction && !manual.Contains(proposal.Id) && snapshot.Items.TryGetValue(proposal.ItemId, out var item) && item.Operations.Count > 0;
    }

    private async Task<MrpAutoLevelDto> HandleCoreAsync(AutoLevelMrpRunCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.RunId, cancellationToken).ConfigureAwait(false) ?? throw MrpErrors.RunNotFound();
        if (!string.Equals(run.Status, MrpVocabulary.Completed, StringComparison.Ordinal))
        {
            throw MrpErrors.RunNotCompleted();
        }

        var backward = string.Equals(request.SchedulingDirection ?? run.SchedulingDirection, MrpVocabulary.Backward, StringComparison.Ordinal);
        var settings = new RunParameters(DateOnly.FromDateTime(clock.UtcNow), run.PlanningHorizonDays, Finite: true, backward, IncludeCustoms: false, ApplyShutdowns: false, "CH");
        var snapshot = await loader.LoadAsync(settings, cancellationToken).ConfigureAwait(false);
        var rows = await proposals.ListAsync(p => p.RunId == request.RunId, cancellationToken).ConfigureAwait(false);
        var current = await blocks.ListAsync(b => b.RunId == request.RunId, cancellationToken).ConfigureAwait(false);
        var manual = current.Where(b => b.IsManual).Select(b => b.ProposalId).ToHashSet();
        var movable = rows
            .Where(p => IsMovable(p, manual, snapshot))
            .ToList();
        var levelled = movable.Select(p => p.Id).ToHashSet();
        var fixedBlocks = current.Where(b => !levelled.Contains(b.ProposalId)).ToList();
        var before = CapacityScheduler.Buckets(current.Select(MrpPlanStore.ToPlan), snapshot.Calendars).Count(b => b.LoadedMinutes > b.AvailableMinutes);
        var placed = CapacityScheduler.Schedule(
            [.. movable.Select(p => new SchedulableOrder(p.Id, p.SuggestedOrderQty, p.NeedByDate, snapshot.Items[p.ItemId].Operations))],
            snapshot with { FixedBlocks = [.. fixedBlocks.Select(MrpPlanStore.ToPlan)] });
        var fresh = placed.Select(b => MrpPlanStore.ToBlock(run.Id, b.ProposalId, b)).ToList();
        foreach (var stale in current.Where(b => levelled.Contains(b.ProposalId)))
        {
            blocks.Remove(stale);
        }

        foreach (var block in fresh)
        {
            await blocks.AddAsync(block, cancellationToken).ConfigureAwait(false);
        }

        var (after, _, _) = await store.RebuildAsync(run.Id, rows, [.. fixedBlocks, .. fresh], snapshot.Calendars, cancellationToken).ConfigureAwait(false);
        foreach (var proposal in rows)
        {
            proposals.Update(proposal);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MrpAutoLevelDto { Run = mapper.Map<MrpRunDto>(run), OverloadedBucketsBefore = before, OverloadedBucketsAfter = after, LeveledProposals = levelled.Count };
    }
}
