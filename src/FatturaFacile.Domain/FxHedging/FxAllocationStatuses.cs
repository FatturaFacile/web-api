// <copyright file="FxAllocationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of an allocation of a contract to a commercial item (Laravel "AllocationStatus").</summary>
public static class FxAllocationStatuses
{
    /// <summary>Open: its notional is reserved.</summary>
    public const string Open = "open";

    /// <summary>Settled.</summary>
    public const string Settled = "settled";

    /// <summary>Cancelled: its notional is free again.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Settled, Cancelled];
}
