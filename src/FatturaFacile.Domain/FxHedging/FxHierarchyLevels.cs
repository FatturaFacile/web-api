// <copyright file="FxHierarchyLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The fair value hierarchy levels a valuation is reported at.</summary>
public static class FxHierarchyLevels
{
    /// <summary>The forward comes from observable market points (ECB, SNB or a manual override).</summary>
    public const string Level2 = "level_2";

    /// <summary>The forward follows from the interest rate parity, without observable points.</summary>
    public const string Level3 = "level_3";

    /// <summary>Gets every level.</summary>
    public static IReadOnlyList<string> All { get; } = ["level_1", Level2, Level3];
}
