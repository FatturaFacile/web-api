// <copyright file="AllocationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>
/// The driver-based overhead reallocation. Rules run in step order: the pool of a source center is its own direct cost of the month
/// plus what earlier steps passed to it, and it is split over the recipients by the driver weights measured on the month's actuals.
/// </summary>
public static class AllocationCalculator
{
    /// <summary>Computes the transfers.</summary>
    /// <param name="rules">The active rules, in the order they run.</param>
    /// <param name="postings">The postings of the month, without those of allocation runs.</param>
    /// <returns>The preview.</returns>
    public static AllocationPreviewDto Compute(IReadOnlyList<CostAllocationRule> rules, IReadOnlyList<AllocationPosting> postings)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(postings);
        var incoming = new Dictionary<Guid, decimal>();
        var transfers = new List<AllocationTransferDto>();
        var skipped = new List<SkippedRuleDto>();
        foreach (var rule in rules)
        {
            var pool = DirectCost(postings, rule.SourceCostCenterId) + incoming.GetValueOrDefault(rule.SourceCostCenterId);
            if (pool <= 0m)
            {
                skipped.Add(new SkippedRuleDto(rule.Id, AllocationContract.EmptyPool));
                continue;
            }

            var weights = rule.Recipients.Select(r => Math.Max(0m, Weight(postings, rule.DriverType, r))).ToList();
            if (weights.Sum() == 0m)
            {
                skipped.Add(new SkippedRuleDto(rule.Id, AllocationContract.NoDriverWeight));
                continue;
            }

            foreach (var transfer in Split(rule, pool, weights))
            {
                transfers.Add(transfer);
                if (string.Equals(transfer.RecipientType, AllocationContract.CostCenterRecipient, StringComparison.Ordinal))
                {
                    incoming[transfer.RecipientId] = incoming.GetValueOrDefault(transfer.RecipientId) + transfer.Amount;
                }
            }
        }

        return new AllocationPreviewDto { Transfers = transfers, Skipped = skipped, TotalAllocated = transfers.Sum(t => t.Amount) };
    }

    private static IEnumerable<AllocationTransferDto> Split(CostAllocationRule rule, decimal pool, IReadOnlyList<decimal> weights)
    {
        var shares = AllocationSpread.Spread(pool, weights);
        return rule.Recipients
            .Select((recipient, index) => new AllocationTransferDto
            {
                RuleId = rule.Id,
                StepOrder = rule.StepOrder,
                SourceCostCenterId = rule.SourceCostCenterId,
                RecipientType = recipient.Type,
                RecipientId = recipient.Id,
                DriverType = rule.DriverType,
                DriverWeight = weights[index],
                Amount = shares[index],
            })
            .Where(t => t.Amount != 0m);
    }

    private static decimal DirectCost(IReadOnlyList<AllocationPosting> postings, Guid center) =>
        ControllingMath.Amount(postings
            .Where(p => p.CostCenterId == center && AllocationContract.CostNatures.Contains(p.NatureType, StringComparer.Ordinal))
            .Sum(p => p.Amount));

    private static decimal Weight(IReadOnlyList<AllocationPosting> postings, string driver, CostAllocationRecipient recipient)
    {
        var job = string.Equals(recipient.Type, AllocationContract.JobRecipient, StringComparison.Ordinal);
        var own = postings.Where(p => (job ? p.JobId : p.CostCenterId) == recipient.Id);
        var weight = driver switch
        {
            AllocationContract.RevenueShareDriver => own.Where(p => Is(p, ControllingContract.RevenueNature)).Sum(p => p.Amount),
            AllocationContract.LaborHoursDriver => own.Where(p => Is(p, "direct_labor")).Sum(p => p.Quantity),
            AllocationContract.CogsShareDriver => own.Where(p => Is(p, "direct_material") || Is(p, "direct_labor")).Sum(p => p.Amount),
            _ => recipient.Weight ?? 0m,
        };
        return ControllingMath.Amount(weight);
    }

    private static bool Is(AllocationPosting posting, string nature) => string.Equals(posting.NatureType, nature, StringComparison.Ordinal);
}
