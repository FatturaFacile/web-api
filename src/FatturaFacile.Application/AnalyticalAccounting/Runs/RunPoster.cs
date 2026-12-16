// <copyright file="RunPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>
/// Turns the allocations of a consolidated run into entries of the analytical ledger (Laravel "ApportionmentService::postAllocation"):
/// one STEP_DOWN_APPORTIONMENT entry per allocation with an "out" line on the sender and an "in" line on the receiver.
/// </summary>
public static class RunPoster
{
    private const string CostElement = "INDIRECT_AUXILIARY";
    private const string ProfitCenterType = "PROFIT_CENTER";

    /// <summary>Builds the entries of a run and links every allocation to its entry.</summary>
    /// <param name="run">The run.</param>
    /// <param name="allocations">The allocations of the run.</param>
    /// <param name="centers">The centers of the tenant, by identifier.</param>
    /// <returns>The entries with their lines, one per allocation.</returns>
    public static IReadOnlyList<PostedAllocation> Build(ApportionmentRun run, IEnumerable<ApportionmentRunAllocation> allocations, IReadOnlyDictionary<Guid, AnalyticalCenter> centers)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(allocations);
        ArgumentNullException.ThrowIfNull(centers);
        var posted = new List<PostedAllocation>();
        foreach (var allocation in allocations.OrderBy(a => a.StepOrder).ThenBy(a => a.Id))
        {
            var step = allocation.StepOrder.ToString(CultureInfo.InvariantCulture);
            var entry = new AnalyticalEntry
            {
                EntryType = AnalyticalEntryTypes.StepDownApportionment,
                PostingDate = run.PeriodEnd,
                PeriodKey = run.PeriodKey,
                Description = "Step-down apportionment " + run.PeriodKey + " step " + step,
                SourceType = ApportionmentRunStatuses.SourceType,
                SourceId = run.Id,
                ApportionmentRunId = run.Id,
            };
            var inputs = new[]
            {
                Line(centers, allocation.SourceCenterId, -allocation.AllocatedAmount, "Step-down apportionment out (step " + step + ")"),
                Line(centers, allocation.TargetCenterId, allocation.AllocatedAmount, "Step-down apportionment in (step " + step + ")"),
            };
            var lines = EntryLineBuilder.Build(entry, inputs, [], centers);
            foreach (var line in lines)
            {
                line.DerivationSource = ApportionmentRunStatuses.DerivationSource;
                line.ApportionmentStepId = allocation.Id;
            }

            allocation.AnalyticalEntryId = entry.Id;
            posted.Add(new PostedAllocation(entry, lines));
        }

        return posted;
    }

    private static EntryLineInput Line(IReadOnlyDictionary<Guid, AnalyticalCenter> centers, Guid center, decimal amount, string description)
    {
        var isProfit = centers.TryGetValue(center, out var known) && string.Equals(known.CenterType, ProfitCenterType, StringComparison.Ordinal);
        return new EntryLineInput(
            amount,
            CostElement,
            isProfit ? null : center,
            isProfit ? center : null,
            ProjectId: null,
            ProductLineId: null,
            AccountId: null,
            AccountingCauseId: null,
            ProductId: null,
            ProductCategoryId: null,
            description,
            Vectors: null);
    }
}
