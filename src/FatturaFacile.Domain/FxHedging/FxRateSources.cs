// <copyright file="FxRateSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The origins of a market rate (Laravel "RateSource").</summary>
public static class FxRateSources
{
    /// <summary>The ECB reference fixing.</summary>
    public const string Ecb = "ecb";

    /// <summary>The SNB fixing.</summary>
    public const string Snb = "snb";

    /// <summary>A rate typed by a user.</summary>
    public const string Manual = "manual";

    /// <summary>The baseline seeded with the application.</summary>
    public const string Seed = "seed";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [Ecb, Snb, Manual, Seed];

    /// <summary>Gets the sources whose daily fixing can be imported.</summary>
    public static IReadOnlyList<string> Importable { get; } = [Ecb, Snb];
}
