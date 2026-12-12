// <copyright file="PalletBuildParcelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A parcel of a built pallet.
/// </summary>
public sealed record PalletBuildParcelDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parcel.</summary>
    public Guid ShipmentParcelId { get; init; }

    /// <summary>Gets the parcel number.</summary>
    public int? ParcelNumber { get; init; }

    /// <summary>Gets the SSCC.</summary>
    public string? SsccCode { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; init; }

    /// <summary>Gets the order number.</summary>
    public string? OrderNumber { get; init; }

    /// <summary>Gets the layer.</summary>
    public int LayerNumber { get; init; }

    /// <summary>Gets the position.</summary>
    public int Position { get; init; }

    /// <summary>Gets the weight.</summary>
    public decimal WeightKg { get; init; }

    /// <summary>Gets the volume.</summary>
    public decimal VolumeM3 { get; init; }

    /// <summary>Gets a value indicating whether something may stand on it.</summary>
    public bool IsStackable { get; init; }
}
