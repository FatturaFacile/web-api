// <copyright file="LoadUnitPutawayScoring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The score of a bin for a load unit (Laravel "LoadUnitPutawayService").
/// </summary>
public static class LoadUnitPutawayScoring
{
    /// <summary>The weight of the velocity class.</summary>
    public const int VelocityWeight = 30;

    /// <summary>The weight of the remaining capacity.</summary>
    public const int CapacityWeight = 25;

    /// <summary>The weight of the consolidation.</summary>
    public const int ConsolidationWeight = 25;

    /// <summary>The weight of the distance.</summary>
    public const int DistanceWeight = 20;

    /// <summary>1 for the same class, 0.5 for the neighbour class, 0.2 without class, else 0.</summary>
    /// <param name="itemClass">The ABC class of the item.</param>
    /// <param name="binClass">The velocity class of the bin.</param>
    /// <returns>The share of the weight.</returns>
    public static double Velocity(string? itemClass, string? binClass)
    {
        return string.IsNullOrEmpty(itemClass) || string.IsNullOrEmpty(binClass)
            ? 0.2
            : Math.Abs(char.ToUpperInvariant(itemClass[0]) - char.ToUpperInvariant(binClass[0])) switch
            {
                0 => 1.0,
                1 => 0.5,
                _ => 0.0,
            };
    }

    /// <summary>The share of capacity left after the putaway: the tighter of weight and volume.</summary>
    /// <param name="weightPercent">The weight use.</param>
    /// <param name="volumePercent">The volume use.</param>
    /// <returns>The share of the weight, 0.5 when unknown.</returns>
    public static double CapacityFit(double? weightPercent, double? volumePercent)
    {
        var used = weightPercent is null && volumePercent is null ? (double?)null : Math.Max(weightPercent ?? 0d, volumePercent ?? 0d);
        return used is { } percent ? Math.Max(0d, 1d - (percent / 100d)) : 0.5;
    }

    /// <summary>The closeness to the dock relative to the farthest candidate.</summary>
    /// <param name="distance">The distance of the bin.</param>
    /// <param name="farthest">The greatest distance of the candidates.</param>
    /// <returns>The share of the weight, 0 when unknown.</returns>
    public static double Closeness(double? distance, double farthest) =>
        1d - Math.Min(1d, (distance ?? farthest) / Math.Max(1d, farthest));
}
