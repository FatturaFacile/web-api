// <copyright file="RebateTierCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// The pure arithmetic of the rebate scale (Laravel "RebateTierCalculator"). Retroactive: the rate of the highest tier reached applies to
/// the whole volume. Incremental: every band of volume between two thresholds earns the rate of its own tier. Volume below the first
/// threshold earns nothing. A tier may also carry a flat amount, earned once when the tier is reached (retroactive: the flat amount of the
/// highest tier reached; incremental: the flat amounts of all the tiers reached).
/// </summary>
public static class RebateTierCalculator
{
    private const decimal Hundred = 100m;

    /// <summary>Gets the rebate a volume earns.</summary>
    /// <param name="tiers">The scale.</param>
    /// <param name="volume">The qualifying volume.</param>
    /// <param name="mode">The tier mode, see <see cref="RebateTierModes"/>.</param>
    /// <returns>The rebate and the rate of the highest tier reached.</returns>
    public static RebateEarning RebateOn(IReadOnlyList<RebateTierStep> tiers, decimal volume, string mode)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        var sorted = Sorted(tiers);
        if (volume <= 0m)
        {
            return new RebateEarning(0m, RatePercent: null);
        }

        var reached = sorted.Where(t => volume >= t.ThresholdAmount).ToList();
        if (reached.Count == 0)
        {
            return new RebateEarning(0m, RatePercent: null);
        }

        var top = reached[^1];
        if (string.Equals(mode, RebateTierModes.Retroactive, StringComparison.Ordinal))
        {
            return new RebateEarning(Round((volume * top.RatePercent / Hundred) + (top.FlatAmount ?? 0m)), top.RatePercent);
        }

        var total = 0m;
        for (var index = 0; index < reached.Count; index++)
        {
            var upper = index + 1 < reached.Count ? reached[index + 1].ThresholdAmount : volume;
            total += ((upper - reached[index].ThresholdAmount) * reached[index].RatePercent / Hundred) + (reached[index].FlatAmount ?? 0m);
        }

        return new RebateEarning(Round(total), top.RatePercent);
    }

    /// <summary>Gets the fixed bonus a volume earns: the whole bonus once the volume reaches the target.</summary>
    /// <param name="target">The target.</param>
    /// <param name="bonus">The bonus.</param>
    /// <param name="volume">The qualifying volume.</param>
    /// <returns>The bonus, or zero below the target.</returns>
    public static decimal FixedBonusOn(decimal target, decimal bonus, decimal volume) =>
        volume >= target && volume > 0m ? Round(bonus) : 0m;

    /// <summary>Gets where a volume stands on the scale.</summary>
    /// <param name="tiers">The scale.</param>
    /// <param name="volume">The qualifying volume.</param>
    /// <param name="mode">The tier mode.</param>
    /// <returns>The tier it is in, the next one, the distance to it and what reaching it earns.</returns>
    public static RebateTierProgress Progress(IReadOnlyList<RebateTierStep> tiers, decimal volume, string mode)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        var sorted = Sorted(tiers);
        RebateTierStep? current = null;
        RebateTierStep? next = null;
        foreach (var tier in sorted)
        {
            if (volume >= tier.ThresholdAmount && volume > 0m)
            {
                current = tier;
            }
            else
            {
                next ??= tier;
            }
        }

        var accrued = RebateOn(sorted, volume, mode).Rebate;
        decimal? distance = next is null ? null : Round(next.ThresholdAmount - volume);
        decimal? projected = next is null ? null : RebateOn(sorted, next.ThresholdAmount, mode).Rebate;
        var floor = current?.ThresholdAmount ?? 0m;
        var span = next is null ? 0m : next.ThresholdAmount - floor;
        var progress = 100m;
        if (next is not null)
        {
            progress = span > 0m ? Round((volume - floor) * Hundred / span) : 0m;
        }

        return new RebateTierProgress(current, next, accrued, distance, Math.Max(progress, 0m), projected, projected is null ? null : Round(projected.Value - accrued));
    }

    /// <summary>Rounds an amount to cents, half away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private static List<RebateTierStep> Sorted(IReadOnlyList<RebateTierStep> tiers) => [.. tiers.OrderBy(t => t.ThresholdAmount)];
}
