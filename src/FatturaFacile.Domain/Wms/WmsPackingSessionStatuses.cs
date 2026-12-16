// <copyright file="WmsPackingSessionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of packing sessions and parcels.
/// </summary>
public static class WmsPackingSessionStatuses
{
    /// <summary>Still being packed.</summary>
    public const string Open = "open";

    /// <summary>A parcel of the session is being weighed.</summary>
    public const string Weighing = "weighing";

    /// <summary>Closed.</summary>
    public const string Closed = "closed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the states of a session that can still be changed.</summary>
    public static IReadOnlyList<string> Active { get; } = [Open, Weighing];

    /// <summary>Gets every state of a session.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Weighing, Closed, Cancelled];
}
