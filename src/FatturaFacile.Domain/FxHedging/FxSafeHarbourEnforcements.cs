// <copyright file="FxSafeHarbourEnforcements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>How a safe harbour breach is handled when a pool is activated (Laravel "SafeHarbourEnforcement").</summary>
public static class FxSafeHarbourEnforcements
{
    /// <summary>The value "warn".</summary>
    public const string Warn = "warn";

    /// <summary>The value "block".</summary>
    public const string Block = "block";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Warn, Block];
}
