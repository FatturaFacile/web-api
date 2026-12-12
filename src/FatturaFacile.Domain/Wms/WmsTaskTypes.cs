// <copyright file="WmsTaskTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The kinds of WMS task (Laravel "WmsTask::TaskTypes").
/// </summary>
public static class WmsTaskTypes
{
    /// <summary>Put received goods away.</summary>
    public const string Putaway = "putaway";

    /// <summary>Pick goods for an order.</summary>
    public const string Pick = "pick";

    /// <summary>Refill a picking bin.</summary>
    public const string Replenish = "replenish";

    /// <summary>Count a bin.</summary>
    public const string Count = "count";

    /// <summary>Move goods between two bins.</summary>
    public const string Move = "move";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Putaway, Pick, Replenish, Count, Move];
}
