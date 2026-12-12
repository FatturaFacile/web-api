// <copyright file="WmsShipmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of an outbound shipment.
/// </summary>
public static class WmsShipmentStatuses
{
    /// <summary>The shipment is assembled and has no label.</summary>
    public const string Draft = "draft";

    /// <summary>A tracking number is assigned.</summary>
    public const string Labelled = "labelled";

    /// <summary>The shipment is on a carrier manifest.</summary>
    public const string Manifested = "manifested";

    /// <summary>The goods left the warehouse.</summary>
    public const string Dispatched = "dispatched";

    /// <summary>The shipment was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets all states.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Labelled, Manifested, Dispatched, Cancelled];
}
