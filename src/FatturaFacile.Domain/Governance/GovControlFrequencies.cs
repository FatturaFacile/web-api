// <copyright file="GovControlFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>How often a control runs, and how often it is therefore tested.</summary>
public static class GovControlFrequencies
{
    private static readonly Dictionary<string, int> TestIntervals = new(StringComparer.Ordinal)
    {
        ["continuous"] = 3,
        ["daily"] = 3,
        ["weekly"] = 3,
        ["monthly"] = 6,
        ["quarterly"] = 12,
        ["annual"] = 12,
        ["ad_hoc"] = 12,
    };

    /// <summary>Gets every frequency.</summary>
    public static IReadOnlyList<string> All { get; } = [.. TestIntervals.Keys];

    /// <summary>Gets the months between two tests of a control.</summary>
    /// <param name="frequency">The frequency of the control.</param>
    /// <returns>The months.</returns>
    public static int TestIntervalMonths(string frequency) => TestIntervals.GetValueOrDefault(frequency, 12);
}
