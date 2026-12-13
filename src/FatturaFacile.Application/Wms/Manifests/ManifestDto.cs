// <copyright file="ManifestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Shipments;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// A carrier manifest.
/// </summary>
public sealed record ManifestDto
{
    /// <summary>Gets the manifest.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Guid ShippingCarrierId { get; init; }

    /// <summary>Gets the number.</summary>
    public string ManifestNumber { get; init; } = string.Empty;

    /// <summary>Gets the day.</summary>
    public DateOnly ManifestDate { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of shipments.</summary>
    public int ShipmentsCount { get; init; }

    /// <summary>Gets the number of parcels and pallets.</summary>
    public int ParcelsCount { get; init; }

    /// <summary>Gets the gross weight.</summary>
    public decimal TotalWeightKg { get; init; }

    /// <summary>Gets when the manifest was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the carrier reference.</summary>
    public WmsRefDto? Carrier { get; init; }

    /// <summary>Gets the shipments; empty in lists.</summary>
    public IReadOnlyList<ShipmentDto> Shipments { get; init; } = [];
}
