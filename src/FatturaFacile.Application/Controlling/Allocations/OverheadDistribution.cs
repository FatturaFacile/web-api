// <copyright file="OverheadDistribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Spreads the overheads that runs brought to cost centers and jobs over the sales margin facts of the month.</summary>
public static class OverheadDistribution
{
    /// <summary>
    /// Sets the allocated overhead and the full industrial margin of every fact: the net amount of a (cost center, job) pair goes
    /// to the facts of the job, else of the cost center, in proportion to their net revenue (evenly when it is all zero).
    /// </summary>
    /// <param name="facts">The facts of the month.</param>
    /// <param name="overheads">The allocation postings of the month.</param>
    public static void Apply(IReadOnlyList<SalesMarginFact> facts, IReadOnlyList<AllocationPosting> overheads)
    {
        ArgumentNullException.ThrowIfNull(facts);
        ArgumentNullException.ThrowIfNull(overheads);
        var shares = new decimal[facts.Count];
        foreach (var group in overheads.GroupBy(o => (o.CostCenterId, o.JobId)))
        {
            Distribute(facts, shares, group.Key.CostCenterId, group.Key.JobId, group.Sum(o => o.Amount));
        }

        for (var index = 0; index < facts.Count; index++)
        {
            facts[index].AllocatedOverheadAmount = shares[index];
            facts[index].FullIndustrialMargin = facts[index].SecondContributionMargin - shares[index];
        }
    }

    private static void Distribute(IReadOnlyList<SalesMarginFact> facts, decimal[] shares, Guid? center, Guid? job, decimal net)
    {
        if (net <= 0m)
        {
            return;
        }

        var targets = Enumerable.Range(0, facts.Count)
            .Where(i => job is not null ? facts[i].JobId == job : center is not null && facts[i].CostCenterId == center)
            .ToList();
        if (targets.Count == 0)
        {
            return;
        }

        var weights = targets.ConvertAll(i => Math.Abs(facts[i].NetRevenue));
        if (weights.Sum() == 0m)
        {
            weights = targets.ConvertAll(_ => 1m);
        }

        var split = AllocationSpread.Spread(net, weights);
        for (var index = 0; index < targets.Count; index++)
        {
            shares[targets[index]] += split[index];
        }
    }
}
