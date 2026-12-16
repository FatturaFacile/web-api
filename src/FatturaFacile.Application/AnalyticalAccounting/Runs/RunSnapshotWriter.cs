// <copyright file="RunSnapshotWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Stores the outcome of a step-down computation as a run with its steps and allocations (Laravel "ApportionmentService::storeSnapshot").</summary>
/// <param name="runs">The runs.</param>
/// <param name="runSteps">The steps of the runs.</param>
/// <param name="runAllocations">The allocations of the runs.</param>
public sealed class RunSnapshotWriter(IRepository<ApportionmentRun> runs, IRepository<ApportionmentRunStep> runSteps, IRepository<ApportionmentRunAllocation> runAllocations)
{
    /// <summary>Stores a snapshot: a new run, or the given draft promoted in place so the identifier the client holds stays valid.</summary>
    /// <param name="scheduleId">The schedule.</param>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="status">The status of the run.</param>
    /// <param name="result">The outcome of the computation.</param>
    /// <param name="draft">The preview run to rewrite, or null for a new run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its trace.</returns>
    public Task<RunSnapshot> StoreAsync(Guid scheduleId, string periodKey, string status, StepDownResult result, ApportionmentRun? draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        return StoreCoreAsync(scheduleId, periodKey, status, result, draft, cancellationToken);
    }

    /// <summary>Discards the previews of a schedule and period, with their trace: a new preview replaces them.</summary>
    /// <param name="scheduleId">The schedule.</param>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the previews are removed.</returns>
    public async Task DiscardPreviewsAsync(Guid scheduleId, string periodKey, CancellationToken cancellationToken)
    {
        var drafts = await runs.ListAsync(r => r.ApportionmentScheduleId == scheduleId && r.PeriodKey == periodKey && r.Status == ApportionmentRunStatuses.Preview, cancellationToken).ConfigureAwait(false);
        foreach (var draft in drafts)
        {
            await DiscardTraceAsync(draft.Id, cancellationToken).ConfigureAwait(false);
            runs.Remove(draft);
        }
    }

    private async Task<RunSnapshot> StoreCoreAsync(Guid scheduleId, string periodKey, string status, StepDownResult result, ApportionmentRun? draft, CancellationToken cancellationToken)
    {
        var (start, end) = RunPeriod.Bounds(periodKey);
        var run = draft ?? new ApportionmentRun();
        run.ApportionmentScheduleId = scheduleId;
        run.PeriodKey = periodKey;
        run.PeriodStart = start;
        run.PeriodEnd = end;
        run.Status = status;
        run.TotalPool = AnalyticalMoney.FromCents(result.TotalPoolCents);
        run.TotalAllocated = AnalyticalMoney.FromCents(result.TotalAllocatedCents);
        run.TotalUnallocated = AnalyticalMoney.FromCents(result.UnallocatedCents);
        run.WarningsJson = RunJson.WriteWarnings(result.Warnings);
        if (draft is null)
        {
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await DiscardTraceAsync(run.Id, cancellationToken).ConfigureAwait(false);
            runs.Update(run);
        }

        var steps = result.Steps.Select(step => new ApportionmentRunStep
        {
            ApportionmentRunId = run.Id,
            StepOrder = step.StepOrder,
            SourceCenterId = step.SourceCenterId,
            DriverType = step.DriverType,
            Status = step.Status,
            PoolAmount = AnalyticalMoney.FromCents(step.PoolCents),
            AllocatedAmount = AnalyticalMoney.FromCents(step.AllocatedCents),
            DriverTotal = step.DriverTotal,
            WarningsJson = RunJson.WriteWarnings(step.Warnings),
        }).ToList();
        var allocations = result.Allocations.Select(allocation => new ApportionmentRunAllocation
        {
            ApportionmentRunId = run.Id,
            StepOrder = allocation.StepOrder,
            SourceCenterId = allocation.SourceCenterId,
            TargetCenterId = allocation.TargetCenterId,
            DriverType = allocation.DriverType,
            DriverValue = allocation.DriverValue,
            DriverTotal = allocation.DriverTotal,
            ShareRatio = allocation.ShareRatio,
            AllocatedAmount = AnalyticalMoney.FromCents(allocation.AllocatedCents),
            RoundingAdjustment = AnalyticalMoney.FromCents(allocation.RoundingAdjustmentCents),
        }).ToList();
        foreach (var step in steps)
        {
            await runSteps.AddAsync(step, cancellationToken).ConfigureAwait(false);
        }

        foreach (var allocation in allocations)
        {
            await runAllocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        }

        return new RunSnapshot(run, steps, allocations);
    }

    private async Task DiscardTraceAsync(Guid runId, CancellationToken cancellationToken)
    {
        foreach (var step in await runSteps.ListAsync(s => s.ApportionmentRunId == runId, cancellationToken).ConfigureAwait(false))
        {
            runSteps.Remove(step);
        }

        foreach (var allocation in await runAllocations.ListAsync(a => a.ApportionmentRunId == runId, cancellationToken).ConfigureAwait(false))
        {
            runAllocations.Remove(allocation);
        }
    }
}
