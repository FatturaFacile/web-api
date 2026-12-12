// <copyright file="ShipmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// An outbound shipment.
/// </summary>
public sealed record ShipmentDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the carrier service id.</summary>
    public Guid CarrierServiceId { get; init; }

    /// <summary>Gets the dock door id.</summary>
    public Guid? DockDoorId { get; init; }

    /// <summary>Gets the manifest id.</summary>
    public Guid? ManifestId { get; init; }

    /// <summary>Gets the number.</summary>
    public string ShipmentNumber { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the recipient.</summary>
    public ShipmentRecipientDto? Recipient { get; init; }

    /// <summary>Gets the destination country.</summary>
    public string DestinationCountry { get; init; } = string.Empty;

    /// <summary>Gets the rate zone.</summary>
    public string? RateZone { get; init; }

    /// <summary>Gets the tracking number.</summary>
    public string? TrackingNumber { get; init; }

    /// <summary>Gets the tracking page.</summary>
    public string? TrackingUrl { get; init; }

    /// <summary>Gets the number of parcel units.</summary>
    public int ParcelsCount { get; init; }

    /// <summary>Gets the number of pallet units.</summary>
    public int PalletsCount { get; init; }

    /// <summary>Gets the gross weight.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the volumetric weight.</summary>
    public decimal VolumetricWeightKg { get; init; }

    /// <summary>Gets the chargeable weight.</summary>
    public decimal ChargeableWeightKg { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public decimal? EstimatedCost { get; init; }

    /// <summary>Gets the waybill.</summary>
    public ShipmentWaybill? WaybillData { get; init; }

    /// <summary>Gets the planned time.</summary>
    public DateTime? PlannedAt { get; init; }

    /// <summary>Gets the dispatch time.</summary>
    public DateTime? DispatchedAt { get; init; }

    /// <summary>Gets the carrier service.</summary>
    public ShipmentServiceDto? Service { get; init; }

    /// <summary>Gets the dock door.</summary>
    public ShipmentDockDoorDto? DockDoor { get; init; }

    /// <summary>Gets the load units.</summary>
    public IReadOnlyList<ShipmentPackageDto> Packages { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
