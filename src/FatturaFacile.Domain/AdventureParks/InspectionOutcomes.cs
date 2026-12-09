// <copyright file="InspectionOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Results of an inspection or of a daily opening check.
/// </summary>
public static class InspectionOutcomes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 10;

    /// <summary>Everything is in order.</summary>
    public const string Pass = "PASS";

    /// <summary>Something is not in order.</summary>
    public const string Fail = "FAIL";

    /// <summary>Gets every result.</summary>
    public static IReadOnlyList<string> All { get; } = [Pass, Fail];
}
