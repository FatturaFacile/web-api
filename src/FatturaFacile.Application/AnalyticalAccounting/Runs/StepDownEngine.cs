// <copyright file="StepDownEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AnalyticalAccounting.Common;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>
/// Pure step-down (cascade) apportionment (Laravel "StepDownApportionmentEngine"). Steps run in ascending order. The pool of a step is
/// the net balance of its sending center (its own direct cost plus what earlier steps passed to it); once a step has run, the sender is
/// closed and can never receive again, so cost only flows downstream. Receivers are weighted by the step driver and the pool is split
/// with the Largest Remainder method on cents, so every step adds up to its pool exactly. Nothing is persisted.
/// </summary>
public static class StepDownEngine
{
    private const decimal FullPercentage = 100m;
    private const int WeightDecimals = 4;
    private const int RatioDecimals = 8;

    /// <summary>Runs the cascade.</summary>
    /// <param name="steps">The steps, in any order.</param>
    /// <param name="directCents">The direct cost of the period by center, in cents.</param>
    /// <param name="centers">The centers of the tenant.</param>
    /// <returns>The trace of the cascade.</returns>
    public static StepDownResult Run(IReadOnlyList<StepDownStep> steps, IReadOnlyDictionary<Guid, long> directCents, IReadOnlyDictionary<Guid, StepDownCenter> centers)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(directCents);
        ArgumentNullException.ThrowIfNull(centers);
        var ordered = steps.OrderBy(s => s.StepOrder).ToList();
        AssertOrdering(ordered);
        var tree = centers.ToDictionary(pair => pair.Key, pair => new HierarchyNode(pair.Value.ParentId, string.Empty, ValidFrom: null, ValidTo: null));
        var state = new CascadeState(directCents.ToDictionary(pair => pair.Key, pair => pair.Value));
        foreach (var step in ordered)
        {
            RunStep(step, tree, centers, state);
        }

        return new StepDownResult(state.Steps, state.Allocations, state.Warnings, state.TotalPool, state.TotalAllocated, state.Unallocated, state.Balances);
    }

    private static void RunStep(StepDownStep step, IReadOnlyDictionary<Guid, HierarchyNode> tree, IReadOnlyDictionary<Guid, StepDownCenter> centers, CascadeState state)
    {
        List<Guid> group = [step.SourceCenterId];
        if (step.IncludeDescendants)
        {
            group.AddRange(CenterHierarchy.DescendantIds(tree, step.SourceCenterId));
        }

        if (group.Where(state.Closed.Contains).Cast<Guid?>().FirstOrDefault() is { } closedMember)
        {
            throw AnalyticalErrors.RunCenterClosed(step.StepOrder, closedMember);
        }

        var pool = 0L;
        foreach (var member in group)
        {
            pool += state.Balances.GetValueOrDefault(member);
            state.Balances[member] = 0;
        }

        var weights = ApplyFilter(
            string.Equals(step.DriverType, ApportionmentRunStatuses.FixedPercentage, StringComparison.Ordinal)
                ? FixedWeights(step, group, state.Closed)
                : DriverWeights(step, group, state, centers),
            step.TargetFilter,
            centers);
        var positive = weights.Where(w => w.Weight > 0m).ToList();
        var driverTotal = positive.Sum(w => w.Weight);
        var stepWarnings = new List<RunWarning>();
        var executed = true;
        if (pool == 0)
        {
            executed = false;
            stepWarnings.Add(new RunWarning("EMPTY_POOL", step.StepOrder, step.SourceCenterId, "The sending center has no cost to apportion."));
        }
        else if (driverTotal == 0m)
        {
            executed = false;
            state.Unallocated += pool;
            stepWarnings.Add(new RunWarning("ZERO_DRIVER_TOTAL", step.StepOrder, step.SourceCenterId, "The driver total of the receivers is zero: the pool stays unallocated."));
        }

        var allocated = executed ? Allocate(step, pool, positive, driverTotal, state) : 0L;
        foreach (var member in group)
        {
            _ = state.Closed.Add(member);
        }

        state.TotalPool += pool;
        state.TotalAllocated += allocated;
        state.Warnings.AddRange(stepWarnings);
        state.Steps.Add(new StepDownStepResult(
            step.StepOrder,
            step.SourceCenterId,
            step.DriverType,
            executed ? ApportionmentRunStatuses.StepExecuted : ApportionmentRunStatuses.StepSkipped,
            pool,
            allocated,
            driverTotal,
            stepWarnings));
    }

    private static long Allocate(StepDownStep step, long pool, List<StepDownWeight> weights, decimal driverTotal, CascadeState state)
    {
        var shares = AllocationVectorSplitter.Allocate(pool, [.. weights.Select(w => w.Weight)]);
        var allocated = 0L;
        for (var index = 0; index < weights.Count; index++)
        {
            var weight = weights[index];
            var cents = shares[index];
            var exact = AnalyticalMoney.Truncate(pool * weight.Weight / driverTotal, RatioDecimals);
            var naive = (long)Math.Round(exact, 0, MidpointRounding.AwayFromZero);
            state.Allocations.Add(new StepDownAllocation(
                step.StepOrder,
                step.SourceCenterId,
                weight.CenterId,
                step.DriverType,
                weight.Weight,
                driverTotal,
                AnalyticalMoney.Truncate(weight.Weight / driverTotal, RatioDecimals),
                cents,
                cents - naive));
            state.Balances[weight.CenterId] = state.Balances.GetValueOrDefault(weight.CenterId) + cents;
            allocated += cents;
        }

        return allocated;
    }

    private static void AssertOrdering(List<StepDownStep> steps)
    {
        var orders = new HashSet<int>();
        var senders = new HashSet<Guid>();
        foreach (var step in steps)
        {
            if (!orders.Add(step.StepOrder))
            {
                throw AnalyticalErrors.RunDuplicateOrder(step.StepOrder);
            }

            if (!senders.Add(step.SourceCenterId))
            {
                throw AnalyticalErrors.RunSenderRepeated(step.SourceCenterId);
            }
        }
    }

    private static List<StepDownWeight> FixedWeights(StepDownStep step, List<Guid> group, HashSet<Guid> closed)
    {
        var weights = new List<StepDownWeight>();
        var sum = 0m;
        foreach (var fixedWeight in step.FixedWeights)
        {
            var percentage = AnalyticalMoney.Truncate(fixedWeight.Weight, WeightDecimals);
            if (group.Contains(fixedWeight.CenterId) || closed.Contains(fixedWeight.CenterId))
            {
                throw AnalyticalErrors.RunFixedTargetClosed(step.StepOrder, fixedWeight.CenterId);
            }

            weights.Add(new StepDownWeight(fixedWeight.CenterId, percentage));
            sum += percentage;
        }

        return sum != FullPercentage ? throw AnalyticalErrors.RunFixedSum(step.StepOrder, sum) : weights;
    }

    private static List<StepDownWeight> DriverWeights(StepDownStep step, List<Guid> group, CascadeState state, IReadOnlyDictionary<Guid, StepDownCenter> centers)
    {
        var weights = new List<StepDownWeight>();
        foreach (var driverValue in step.DriverValues)
        {
            var value = AnalyticalMoney.Truncate(driverValue.Weight, WeightDecimals);
            if (value <= 0m)
            {
                continue;
            }

            if (group.Contains(driverValue.CenterId) || state.Closed.Contains(driverValue.CenterId))
            {
                state.Warnings.Add(new RunWarning(
                    "CLOSED_RECEIVER_EXCLUDED",
                    step.StepOrder,
                    step.SourceCenterId,
                    "Center " + driverValue.CenterId.ToString("D", CultureInfo.InvariantCulture) + " is the sender or already closed and receives nothing."));
                continue;
            }

            if (centers.TryGetValue(driverValue.CenterId, out var center) && !center.IsActive)
            {
                continue;
            }

            weights.Add(new StepDownWeight(driverValue.CenterId, value));
        }

        return weights;
    }

    private static List<StepDownWeight> ApplyFilter(List<StepDownWeight> weights, StepDownTargetFilter? filter, IReadOnlyDictionary<Guid, StepDownCenter> centers) =>
        filter is null ? weights : [.. weights.Where(w => Accepts(filter, w.CenterId, centers))];

    private static bool Accepts(StepDownTargetFilter filter, Guid center, IReadOnlyDictionary<Guid, StepDownCenter> centers)
    {
        if (filter.CenterIds is { Count: > 0 } ids && !ids.Contains(center))
        {
            return false;
        }

        if (filter.Categories is not { Count: > 0 } categories)
        {
            return true;
        }

        var category = centers.TryGetValue(center, out var known) ? known.Category : string.Empty;
        return categories.Contains(category, StringComparer.Ordinal);
    }

    private sealed class CascadeState(Dictionary<Guid, long> balances)
    {
        public Dictionary<Guid, long> Balances { get; } = balances;

        public HashSet<Guid> Closed { get; } = [];

        public List<StepDownStepResult> Steps { get; } = [];

        public List<StepDownAllocation> Allocations { get; } = [];

        public List<RunWarning> Warnings { get; } = [];

        public long TotalPool { get; set; }

        public long TotalAllocated { get; set; }

        public long Unallocated { get; set; }
    }
}
