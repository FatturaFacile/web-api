// <copyright file="FxPoolStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of a cash pool (Laravel "PoolStatus").</summary>
public static class FxPoolStatuses
{
    /// <summary>The value "draft".</summary>
    public const string Draft = "draft";

    /// <summary>The value "active".</summary>
    public const string Active = "active";

    /// <summary>The value "suspended".</summary>
    public const string Suspended = "suspended";

    /// <summary>The value "closed".</summary>
    public const string Closed = "closed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Suspended, Closed];
}
