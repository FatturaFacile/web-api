// <copyright file="PalletBuildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A built pallet.
/// </summary>
public sealed record PalletBuildDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the load unit.</summary>
    public Guid LoadUnitId { get; init; }

    /// <summary>Gets the licence plate.</summary>
    public string? Lpn { get; init; }

    /// <summary>Gets the SSCC.</summary>
    public string? Sscc { get; init; }

    /// <summary>Gets the container type.</summary>
    public string? ContainerType { get; init; }

    /// <summary>Gets the state of the load unit.</summary>
    public string? UnitStatus { get; init; }

    /// <summary>Gets the destination key.</summary>
    public string DestinationKey { get; init; } = string.Empty;

    /// <summary>Gets the destination country.</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the destination postal code.</summary>
    public string? DestinationPostalCode { get; init; }

    /// <summary>Gets the carrier.</summary>
    public string? Carrier { get; init; }

    /// <summary>Gets the number of parcels.</summary>
    public int ParcelsCount { get; init; }

    /// <summary>Gets the number of orders.</summary>
    public int OrdersCount { get; init; }

    /// <summary>Gets the weight of the parcels.</summary>
    public decimal ParcelsWeightKg { get; init; }

    /// <summary>Gets the gross weight.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the volume.</summary>
    public decimal VolumeM3 { get; init; }

    /// <summary>Gets the stack height.</summary>
    public decimal StackHeightCm { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the parcels.</summary>
    public IReadOnlyList<PalletBuildParcelDto> Parcels { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
