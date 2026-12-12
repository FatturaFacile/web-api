// <copyright file="ShipmentPackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// A load unit of a shipment.
/// </summary>
public sealed record ShipmentPackageDto
{
    /// <summary>Gets the load unit.</summary>
    public Guid LoadUnitId { get; init; }

    /// <summary>Gets the licence plate.</summary>
    public string? Lpn { get; init; }

    /// <summary>Gets the SSCC.</summary>
    public string? Sscc { get; init; }

    /// <summary>Gets the gross weight.</summary>
    public decimal WeightKg { get; init; }

    /// <summary>Gets the volumetric weight.</summary>
    public decimal VolumetricWeightKg { get; init; }
}
