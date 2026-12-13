// <copyright file="TrafficLights.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The traffic light of a credit line: green below 70 percent used, amber from 70, red from 90.</summary>
public static class TrafficLights
{
    /// <summary>Below 70 percent.</summary>
    public const string Green = "GREEN";

    /// <summary>From 70 percent.</summary>
    public const string Amber = "AMBER";

    /// <summary>From 90 percent.</summary>
    public const string Red = "RED";

    /// <summary>Gets every light.</summary>
    public static IReadOnlyList<string> All { get; } = [Green, Amber, Red];

    /// <summary>Gets the light of a used percentage.</summary>
    /// <param name="percentage">The percentage.</param>
    /// <returns>The light.</returns>
    public static string ForPercentage(decimal percentage) => percentage switch
    {
        >= 90m => Red,
        >= 70m => Amber,
        _ => Green,
    };

    /// <summary>Gets the worst of some lights.</summary>
    /// <param name="lights">The lights.</param>
    /// <returns>The worst, green when there is none.</returns>
    public static string Worst(IReadOnlyCollection<string> lights)
    {
        ArgumentNullException.ThrowIfNull(lights);
        var lower = lights.Contains(Amber, StringComparer.Ordinal) ? Amber : Green;
        return lights.Contains(Red, StringComparer.Ordinal) ? Red : lower;
    }
}
