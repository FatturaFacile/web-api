// <copyright file="RebateTierModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// How the scale of tiers is applied to the volume.
/// </summary>
public static class RebateTierModes
{
    /// <summary>The rate of the highest tier reached applies to the whole volume.</summary>
    public const string Retroactive = "retroactive";

    /// <summary>Every band of volume earns the rate of its own tier.</summary>
    public const string Incremental = "incremental";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Retroactive, Incremental];
}
