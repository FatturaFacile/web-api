// <copyright file="CastellettoLights.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The traffic light of the castelletto utilisation: green below 70 per cent, amber below 90, red from 90.
/// </summary>
public static class CastellettoLights
{
    /// <summary>Below 70 per cent.</summary>
    public const string Green = "GREEN";

    /// <summary>From 70 per cent.</summary>
    public const string Amber = "AMBER";

    /// <summary>From 90 per cent.</summary>
    public const string Red = "RED";

    private const decimal AmberFrom = 70m;
    private const decimal RedFrom = 90m;

    /// <summary>Gets every light.</summary>
    public static IReadOnlyList<string> All { get; } = [Green, Amber, Red];

    /// <summary>Gets the light of a utilisation percentage.</summary>
    /// <param name="percentage">The percentage used.</param>
    /// <returns>The light.</returns>
    public static string ForPercentage(decimal percentage) => percentage switch
    {
        >= RedFrom => Red,
        >= AmberFrom => Amber,
        _ => Green,
    };
}
