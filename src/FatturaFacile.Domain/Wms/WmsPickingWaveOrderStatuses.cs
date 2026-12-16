// <copyright file="WmsPickingWaveOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of an order inside a picking wave.
/// </summary>
public static class WmsPickingWaveOrderStatuses
{
    /// <summary>Nothing was picked yet.</summary>
    public const string Pending = "pending";

    /// <summary>Some stops are closed.</summary>
    public const string Picking = "picking";

    /// <summary>Every stop is closed.</summary>
    public const string Picked = "picked";

    /// <summary>Every stop is closed and the goods wait in the staging bin of a consolidated wave.</summary>
    public const string Staged = "staged";

    /// <summary>The order is packed.</summary>
    public const string Packed = "packed";

    /// <summary>Every stop is closed and some were closed short.</summary>
    public const string ShortPicked = "short_picked";

    /// <summary>Gets the states the picking progress may change.</summary>
    public static IReadOnlyList<string> Changeable { get; } = [Pending, Picking, Picked, Staged, ShortPicked];
}
