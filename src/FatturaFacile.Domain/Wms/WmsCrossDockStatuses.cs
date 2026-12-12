// <copyright file="WmsCrossDockStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a cross-dock order (Laravel "WmsCrossDockOrder").
/// </summary>
public static class WmsCrossDockStatuses
{
    /// <summary>The order is planned.</summary>
    public const string Planned = "planned";

    /// <summary>The inbound goods arrived.</summary>
    public const string Received = "received";

    /// <summary>The matched goods left.</summary>
    public const string Shipped = "shipped";

    /// <summary>The order was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Received, Shipped, Cancelled];

    /// <summary>Gets the statuses of an order that is still open.</summary>
    public static IReadOnlyList<string> Open { get; } = [Planned, Received];
}
