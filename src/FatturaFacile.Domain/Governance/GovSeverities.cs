// <copyright file="GovSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The severities of a finding.</summary>
public static class GovSeverities
{
    /// <summary>Low severity.</summary>
    public const string Low = "low";

    /// <summary>Medium severity.</summary>
    public const string Medium = "medium";

    /// <summary>High severity.</summary>
    public const string High = "high";

    /// <summary>Critical severity.</summary>
    public const string Critical = "critical";

    /// <summary>Gets every severity.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Critical];

    /// <summary>Gets the longest term, in days from today, of an action of a finding of each severity.</summary>
    public static IReadOnlyDictionary<string, int> MaxActionDays { get; } = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        [Critical] = 30,
        [High] = 90,
        [Medium] = 180,
        [Low] = 365,
    };
}
