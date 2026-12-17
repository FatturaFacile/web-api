// <copyright file="MrpPlanStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Turns engine results into rows and keeps buckets, proposal dates and flags in step with the blocks.</summary>
/// <param name="buckets">The capacity buckets.</param>
public sealed class MrpPlanStore(IRepository<MrpCapacityBucket> buckets)
{
    private const decimal MaxLoadPercentage = 9999.99m;

    /// <summary>The engine view of a stored block.</summary>
    /// <param name="block">The block.</param>
    /// <returns>The plan.</returns>
    public static ScheduleBlockPlan ToPlan(MrpScheduleBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        return new ScheduleBlockPlan(block.ProposalId, block.WorkCenterId, block.OperationSequence, block.Minutes, [.. block.Segments], block.OriginalWorkCenterId);
    }

    /// <summary>A stored block of a placement.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="proposalId">The proposal.</param>
    /// <param name="plan">The placement.</param>
    /// <returns>The block.</returns>
    public static MrpScheduleBlock ToBlock(Guid runId, Guid proposalId, ScheduleBlockPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return new MrpScheduleBlock
        {
            RunId = runId,
            ProposalId = proposalId,
            WorkCenterId = plan.WorkCenterId,
            OriginalWorkCenterId = plan.OriginalWorkCenterId,
            OperationSequence = plan.Sequence,
            StartDate = plan.StartDate,
            EndDate = plan.EndDate,
            Minutes = plan.Minutes,
            Segments = [.. plan.Segments],
        };
    }

    /// <summary>
    /// Rebuilds the buckets of a run from its blocks and refreshes the dates and capacity flags of the scheduled
    /// proposals. The caller saves, and marks the existing proposals it changed as updated.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="proposals">The proposals of the run.</param>
    /// <param name="blocks">The blocks of the run.</param>
    /// <param name="calendars">The calendars.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overloaded buckets and the highest load.</returns>
    public Task<(int Overloaded, decimal MaxLoad, int Buckets)> RebuildAsync(Guid runId, IReadOnlyList<MrpActionProposal> proposals, IReadOnlyList<MrpScheduleBlock> blocks, IReadOnlyDictionary<Guid, WorkCenterCalendar> calendars, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposals);
        ArgumentNullException.ThrowIfNull(blocks);
        ArgumentNullException.ThrowIfNull(calendars);
        return RebuildCoreAsync(runId, proposals, blocks, calendars, cancellationToken);
    }

    private static decimal Percentage(int loaded, int available) => (available, loaded) switch
    {
        (int and > 0, _) => Math.Min(MaxLoadPercentage, Math.Round(loaded * 100m / available, 2, MidpointRounding.AwayFromZero)),
        (_, > 0) => MaxLoadPercentage,
        _ => 0m,
    };

    private async Task<(int Overloaded, decimal MaxLoad, int Buckets)> RebuildCoreAsync(Guid runId, IReadOnlyList<MrpActionProposal> proposals, IReadOnlyList<MrpScheduleBlock> blocks, IReadOnlyDictionary<Guid, WorkCenterCalendar> calendars, CancellationToken cancellationToken)
    {
        foreach (var stale in await buckets.ListAsync(b => b.RunId == runId, cancellationToken).ConfigureAwait(false))
        {
            buckets.Remove(stale);
        }

        var assigned = blocks
            .SelectMany(b => b.Segments.Select(s => (Key: (b.WorkCenterId, s.Date), b.ProposalId)))
            .ToLookup(r => r.Key, r => r.ProposalId);
        var overloaded = new HashSet<(Guid, DateOnly)>();
        var max = 0m;
        var count = 0;
        foreach (var load in CapacityScheduler.Buckets(blocks.Select(ToPlan), calendars))
        {
            var percentage = Percentage(load.LoadedMinutes, load.AvailableMinutes);
            var isOverloaded = load.LoadedMinutes > load.AvailableMinutes;
            if (isOverloaded)
            {
                _ = overloaded.Add((load.WorkCenterId, load.Date));
            }

            max = Math.Max(max, percentage);
            count++;
            await buckets.AddAsync(
                new MrpCapacityBucket
                {
                    RunId = runId,
                    WorkCenterId = load.WorkCenterId,
                    BucketDate = load.Date,
                    AvailableMinutes = load.AvailableMinutes,
                    LoadedMinutes = load.LoadedMinutes,
                    LoadPercentage = percentage,
                    IsOverloaded = isOverloaded,
                    AssignedProposalIds = [.. assigned[(load.WorkCenterId, load.Date)].Distinct()],
                },
                cancellationToken).ConfigureAwait(false);
        }

        var byProposal = blocks.ToLookup(b => b.ProposalId);
        foreach (var proposal in proposals.Where(p => byProposal.Contains(p.Id)))
        {
            var own = byProposal[proposal.Id].ToList();
            var codes = proposal.ExceptionCodes().Where(c => c is not (MrpVocabulary.CapacityOverload or MrpVocabulary.LateDelivery)).ToList();
            if (own.Exists(b => b.Segments.Any(s => overloaded.Contains((b.WorkCenterId, s.Date)))))
            {
                codes.Add(MrpVocabulary.CapacityOverload);
            }

            var start = own.Min(b => b.StartDate);
            var end = own.Max(b => b.EndDate);
            if (end > proposal.NeedByDate)
            {
                codes.Add(MrpVocabulary.LateDelivery);
            }

            proposal.SetExceptionCodes(codes);
            proposal.PlannedStartAt = start.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            proposal.PlannedEndAt = end.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
            proposal.WorkCenterId = own.MinBy(b => b.OperationSequence)!.WorkCenterId;
        }

        return (overloaded.Count, max, count);
    }
}
