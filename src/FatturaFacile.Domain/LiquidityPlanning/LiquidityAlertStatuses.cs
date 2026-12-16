// <copyright file="LiquidityAlertStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>The statuses of a liquidity early-warning alert (Laravel "LiquidityAlert" constants).</summary>
public static class LiquidityAlertStatuses
{
    /// <summary>The condition holds and nobody looked at it yet.</summary>
    public const string Open = "open";

    /// <summary>The condition holds and somebody took charge of it.</summary>
    public const string Acknowledged = "acknowledged";

    /// <summary>The condition is over, or a user closed the alert.</summary>
    public const string Resolved = "resolved";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Acknowledged, Resolved];
}
