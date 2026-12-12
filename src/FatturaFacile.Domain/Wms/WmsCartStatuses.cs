// <copyright file="WmsCartStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a picking cart (Laravel "CartStatus").
/// </summary>
public static class WmsCartStatuses
{
    /// <summary>The cart is free.</summary>
    public const string Available = "available";

    /// <summary>The cart is carrying a picking wave; only the wave workflow sets it.</summary>
    public const string InUse = "in_use";

    /// <summary>The cart is out of service.</summary>
    public const string Maintenance = "maintenance";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Available, InUse, Maintenance];
}
