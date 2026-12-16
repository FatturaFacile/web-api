// <copyright file="FxHoldingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of a securities position.</summary>
public static class FxHoldingStatuses
{
    /// <summary>The value "open".</summary>
    public const string Open = "open";

    /// <summary>The value "closed".</summary>
    public const string Closed = "closed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Closed];
}
