// <copyright file="FrontierFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A calendar year, optionally with the regime filter of the municipal compensation and a search text.</summary>
/// <param name="Year">The calendar year, the current year when it is missing.</param>
/// <param name="Regime">The regime to keep: old, new or all.</param>
/// <param name="Search">The text to look for in the name or the ISTAT code of a municipality.</param>
public sealed record FrontierFilter(int? Year, string? Regime, string? Search)
{
    /// <summary>The regime filter used when none is given.</summary>
    public const string DefaultRegime = "old";

    /// <summary>The first year the agreement applies to.</summary>
    public const int MinimumYear = 2024;

    /// <summary>The last supported year.</summary>
    public const int MaximumYear = 2100;

    /// <summary>The longest search text.</summary>
    public const int MaximumSearchLength = 120;

    /// <summary>Gets the regime filters.</summary>
    public static IReadOnlyList<string> Regimes { get; } = ["old", "new", "all"];

    /// <summary>Gets the regime filter, "old" when none is given.</summary>
    public string RegimeOrDefault => string.IsNullOrEmpty(Regime) ? DefaultRegime : Regime;
}
