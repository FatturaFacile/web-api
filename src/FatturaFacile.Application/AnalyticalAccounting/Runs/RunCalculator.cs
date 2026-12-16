// <copyright file="RunCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Feeds the step-down engine from the database for a schedule and a period (Laravel "ApportionmentService::compute"); nothing is stored.</summary>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="centers">The centers.</param>
/// <param name="drivers">The allocation drivers.</param>
/// <param name="driverValues">The values of the drivers.</param>
/// <param name="entries">The entries of the analytical ledger.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="executor">The query executor.</param>
public sealed class RunCalculator(
    IRepository<ApportionmentScheduleStep> scheduleSteps,
    IRepository<AnalyticalCenter> centers,
    IRepository<AllocationDriver> drivers,
    IRepository<DriverValue> driverValues,
    IRepository<AnalyticalEntry> entries,
    IRepository<AnalyticalEntryLine> entryLines,
    IQueryExecutor executor)
{
    private static readonly string[] DirectElements = ["VARIABLE_DIRECT", "FIXED_DIRECT", "INDIRECT_AUXILIARY"];
    private static readonly string[] OwnEntryTypes = [AnalyticalEntryTypes.Reversal, AnalyticalEntryTypes.StepDownApportionment];

    /// <summary>Runs the cascade of a schedule on the ledger of a period.</summary>
    /// <param name="scheduleId">The schedule.</param>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trace of the cascade.</returns>
    public async Task<StepDownResult> ComputeAsync(Guid scheduleId, string periodKey, CancellationToken cancellationToken)
    {
        var steps = await scheduleSteps.ListAsync(s => s.ApportionmentScheduleId == scheduleId, cancellationToken).ConfigureAwait(false);
        var inputs = new List<StepDownStep>();
        foreach (var step in steps.OrderBy(s => s.StepOrder))
        {
            var isFixed = string.Equals(step.DriverType, ApportionmentRunStatuses.FixedPercentage, StringComparison.Ordinal);
            inputs.Add(new StepDownStep(
                step.StepOrder,
                step.SourceCenterId,
                step.DriverType,
                step.IncludeDescendants,
                ScheduleJson.ReadWeights(step.FixedWeightsJson),
                ScheduleJson.ReadFilter(step.TargetFilterJson),
                isFixed ? [] : await DriverValuesAsync(step, periodKey, cancellationToken).ConfigureAwait(false)));
        }

        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var direct = await DirectCostsAsync(periodKey, cancellationToken).ConfigureAwait(false);
        return StepDownEngine.Run(inputs, direct, all.ToDictionary(c => c.Id, c => new StepDownCenter(c.ParentId, c.IsActive, c.Category)));
    }

    /// <summary>
    /// Gets the direct cost of a period by cost center, in cents: the cost lines posted by documents and manual entries only (neither
    /// reversals nor apportionments, and not the entries that were reversed).
    /// </summary>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cents by cost center.</returns>
    public async Task<IReadOnlyDictionary<Guid, long>> DirectCostsAsync(string periodKey, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(
            from line in entryLines.Query()
            join entry in entries.Query() on line.AnalyticalEntryId equals entry.Id
            where line.PeriodKey == periodKey && line.CostCenterId != null
            where !entry.IsReversed && !OwnEntryTypes.Contains(entry.EntryType)
            where DirectElements.Contains(line.CostElementType)
            select new CostRow(line.CostCenterId, line.Amount),
            cancellationToken).ConfigureAwait(false);
        var cents = new Dictionary<Guid, long>();
        foreach (var row in rows)
        {
            cents[row.CenterId!.Value] = cents.GetValueOrDefault(row.CenterId.Value) + AnalyticalMoney.ToCents(row.Amount);
        }

        return cents;
    }

    private async Task<IReadOnlyList<StepDownWeight>> DriverValuesAsync(ApportionmentScheduleStep step, string periodKey, CancellationToken cancellationToken)
    {
        var driverId = step.AllocationDriverId ?? await FirstDriverAsync(step.DriverType, cancellationToken).ConfigureAwait(false);
        var values = new Dictionary<Guid, decimal>();
        if (driverId is { } id)
        {
            var stored = await driverValues.ListAsync(v => v.AllocationDriverId == id, cancellationToken).ConfigureAwait(false);
            foreach (var value in stored.Where(v => string.CompareOrdinal(v.PeriodKey, periodKey) <= 0).OrderBy(v => v.PeriodKey, StringComparer.Ordinal))
            {
                values[value.AnalyticalCenterId] = value.Value;
            }
        }

        if (values.Count == 0 && string.Equals(step.DriverType, ApportionmentRunStatuses.RevenueVolume, StringComparison.Ordinal))
        {
            await AddRevenueAsync(values, periodKey, cancellationToken).ConfigureAwait(false);
        }

        return [.. values.OrderBy(pair => pair.Key.ToString("N"), StringComparer.Ordinal).Select(pair => new StepDownWeight(pair.Key, pair.Value))];
    }

    private async Task<Guid?> FirstDriverAsync(string driverType, CancellationToken cancellationToken)
    {
        var candidates = await drivers.ListAsync(d => d.DriverType == driverType && d.IsActive, cancellationToken).ConfigureAwait(false);
        return candidates.OrderByDescending(d => d.IsSystem).ThenBy(d => d.Code, StringComparer.Ordinal).Select(d => (Guid?)d.Id).FirstOrDefault();
    }

    private async Task AddRevenueAsync(Dictionary<Guid, decimal> values, string periodKey, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(
            from line in entryLines.Query()
            join entry in entries.Query() on line.AnalyticalEntryId equals entry.Id
            where line.PeriodKey == periodKey && line.CostElementType == "REVENUE" && !entry.IsReversed && entry.EntryType != AnalyticalEntryTypes.Reversal
            select new RevenueRow(line.ProfitCenterId, line.CostCenterId, line.Amount),
            cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            if ((row.ProfitCenterId ?? row.CostCenterId) is { } center)
            {
                values[center] = values.GetValueOrDefault(center) + row.Amount;
            }
        }
    }

    private sealed record CostRow(Guid? CenterId, decimal Amount);

    private sealed record RevenueRow(Guid? ProfitCenterId, Guid? CostCenterId, decimal Amount);
}
