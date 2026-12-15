// <copyright file="PickingWaveCaps.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaveRules;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The size caps of a wave.</summary>
public static class PickingWaveCaps
{
    /// <summary>The reason of an order left out by the line cap.</summary>
    public const string MaxLinesReason = "max_lines";

    /// <summary>The reason of an order left out by the weight cap.</summary>
    public const string MaxWeightReason = "max_weight";

    /// <summary>Gets why an order does not fit any more.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="taken">The lines and the weight already taken.</param>
    /// <param name="next">The lines and the weight of the order.</param>
    /// <returns>The reason, or null when the order fits.</returns>
    public static string? Reason(PickingWaveCriteria criteria, (int Lines, decimal WeightKg) taken, (int Lines, decimal WeightKg) next)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        if (criteria.MaxLines is { } maxLines && taken.Lines + next.Lines > maxLines)
        {
            return MaxLinesReason;
        }

        var heavier = criteria.MaxWeightKg is { } maxWeight && Math.Round(taken.WeightKg + next.WeightKg, 3, MidpointRounding.AwayFromZero) > maxWeight;
        return heavier ? MaxWeightReason : null;
    }
}
