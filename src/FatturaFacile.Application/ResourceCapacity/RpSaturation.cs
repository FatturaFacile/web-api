// <copyright file="RpSaturation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The colour band of a load: green below 80 %, yellow up to and including 100 %, red above (overload).</summary>
public static class RpSaturation
{
    /// <summary>The band of a period without capacity and without bookings.</summary>
    public const string None = "none";

    /// <summary>The band below the yellow threshold.</summary>
    public const string Green = "green";

    /// <summary>The band that starts at the yellow threshold.</summary>
    public const string Yellow = "yellow";

    /// <summary>The band above the red threshold.</summary>
    public const string Red = "red";

    /// <summary>The load from which the band is yellow.</summary>
    public const decimal YellowFrom = 80m;

    /// <summary>The load above which the band is red.</summary>
    public const decimal RedAbove = 100m;

    /// <summary>The load reported when something is booked on a period without any net capacity.</summary>
    public const decimal LoadCap = 999m;

    /// <summary>Rounds a figure to two decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>The booked share of the net capacity; a booking without capacity is capped at <see cref="LoadCap"/>.</summary>
    /// <param name="netHours">The net hours.</param>
    /// <param name="bookedHours">The booked hours.</param>
    /// <returns>The load in percent.</returns>
    public static decimal LoadPercent(decimal netHours, decimal bookedHours)
    {
        return (netHours, bookedHours) switch
        {
            (_, <= 0m) => 0m,
            (decimal and <= 0m, _) => LoadCap,
            _ => Round(Math.Min(LoadCap, bookedHours / netHours * 100m)),
        };
    }

    /// <summary>The band of a load.</summary>
    /// <param name="netHours">The net hours.</param>
    /// <param name="bookedHours">The booked hours.</param>
    /// <param name="loadPercent">The load in percent.</param>
    /// <returns>The band.</returns>
    public static string Band(decimal netHours, decimal bookedHours, decimal loadPercent)
    {
        return (netHours <= 0m && bookedHours <= 0m, loadPercent) switch
        {
            (true, _) => None,
            (_, > RedAbove) => Red,
            (_, >= YellowFrom) => Yellow,
            _ => Green,
        };
    }
}
