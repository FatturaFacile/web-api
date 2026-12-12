// <copyright file="ShipmentCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The number of WMS shipments per status.
/// </summary>
/// <param name="Draft">The shipments being prepared.</param>
/// <param name="Labelled">The shipments with their labels.</param>
/// <param name="Manifested">The shipments on a carrier manifest.</param>
/// <param name="Dispatched">The shipments that left.</param>
/// <param name="Cancelled">The shipments cancelled.</param>
public sealed record ShipmentCountsDto(int Draft, int Labelled, int Manifested, int Dispatched, int Cancelled)
{
    /// <summary>Gets the counts of a warehouse without shipments.</summary>
    public static ShipmentCountsDto Empty { get; } = new(Draft: 0, Labelled: 0, Manifested: 0, Dispatched: 0, Cancelled: 0);
}
