// <copyright file="MpsProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>Sizes the receipts and projects the balance and the available to promise.</summary>
public static class MpsProjection
{
    /// <summary>Sizes the receipt covering a requirement.</summary>
    /// <param name="requirement">The requirement.</param>
    /// <param name="parameters">The parameters.</param>
    /// <returns>The quantity.</returns>
    public static decimal Size(decimal requirement, MpsParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        if (requirement <= 0m)
        {
            return 0m;
        }

        var fixedLot = string.Equals(parameters.Policy, MpsVocabulary.FixedOrderQty, StringComparison.Ordinal)
            || string.Equals(parameters.Policy, MpsVocabulary.EconomicOrderQty, StringComparison.Ordinal);
        var quantity = fixedLot ? Multiples(requirement, parameters.FixedQty) : requirement;
        return Round(Multiples(Math.Max(quantity, parameters.Minimum), parameters.Multiple));
    }

    /// <summary>Projects the buckets of an item in order.</summary>
    /// <param name="buckets">The buckets.</param>
    /// <param name="parameters">The parameters.</param>
    /// <returns>The projections.</returns>
    public static IReadOnlyList<MpsProjected> Project(IReadOnlyList<MpsBucketInput> buckets, MpsParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(buckets);
        ArgumentNullException.ThrowIfNull(parameters);
        var cover = string.Equals(parameters.Policy, MpsVocabulary.PeriodOrderQty, StringComparison.Ordinal) ? Math.Max(1, parameters.CoverBuckets) : 1;
        var balance = parameters.InitialOnHand;
        var rows = new List<MpsProjected>(buckets.Count);
        for (var index = 0; index < buckets.Count; index++)
        {
            var bucket = buckets[index];
            var shortfall = parameters.SafetyStock - (balance - bucket.NetDemand);
            var suggested = shortfall > 0m
                ? Size(shortfall + buckets.Skip(index + 1).Take(cover - 1).Sum(b => b.NetDemand), parameters)
                : 0m;
            var typed = bucket.ConfirmedIsManual && bucket.Confirmed is not null;
            var confirmed = bucket.Frozen || typed ? bucket.Confirmed : suggested;
            var receipt = confirmed ?? 0m;
            balance = Round(balance + receipt - bucket.NetDemand);
            rows.Add(new MpsProjected(suggested, receipt, confirmed, balance, Atp: null));
        }

        return WithAtp(buckets, rows, parameters.InitialOnHand);
    }

    private static List<MpsProjected> WithAtp(IReadOnlyList<MpsBucketInput> buckets, List<MpsProjected> rows, decimal onHand)
    {
        var result = new List<MpsProjected>(rows);
        for (var index = 0; index < rows.Count; index++)
        {
            if (index > 0 && rows[index].Receipt <= 0m)
            {
                continue;
            }

            var committed = buckets[index].FirmOrders;
            for (var next = index + 1; next < rows.Count && rows[next].Receipt <= 0m; next++)
            {
                committed += buckets[next].FirmOrders;
            }

            var supply = rows[index].Receipt + (index == 0 ? onHand : 0m);
            result[index] = rows[index] with { Atp = Round(Math.Max(0m, supply - committed)) };
        }

        return result;
    }

    private static decimal Multiples(decimal quantity, decimal step) => step <= 0m ? quantity : Math.Ceiling(quantity / step) * step;

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
