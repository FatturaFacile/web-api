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

    /// <summary>Closed.</summary>
    public const string Closed = "closed";
}
