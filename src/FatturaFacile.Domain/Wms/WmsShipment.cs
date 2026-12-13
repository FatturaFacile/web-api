// <copyright file="WmsShipment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// An outbound shipment assembled from staged load units.
/// </summary>
public sealed class WmsShipment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest recipient name.</summary>
    public const int RecipientNameMaxLength = 150;

    /// <summary>The longest street address.</summary>
    public const int AddressMaxLength = 255;

    /// <summary>The longest postal code.</summary>
    public const int PostalCodeMaxLength = 20;

    /// <summary>The longest city.</summary>
    public const int CityMaxLength = 100;

    /// <summary>The longest phone number.</summary>
    public const int PhoneMaxLength = 40;

    /// <summary>The longest rate zone.</summary>
    public const int RateZoneMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="WmsShipment"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="carrierServiceId">The carrier service.</param>
    /// <param name="shipmentNumber">The number.</param>
    /// <param name="destination">The destination.</param>
    public WmsShipment(Guid warehouseId, Guid carrierServiceId, string shipmentNumber, ShipmentDestination destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        WarehouseId = warehouseId;
        CarrierServiceId = carrierServiceId;
        ShipmentNumber = CatalogText.Required(shipmentNumber, 40, nameof(shipmentNumber));
        RecipientName = CatalogText.Required(destination.Name, RecipientNameMaxLength, nameof(destination));
        RecipientAddress = CatalogText.Required(destination.Address, AddressMaxLength, nameof(destination));
        RecipientPostalCode = CatalogText.Required(destination.PostalCode, PostalCodeMaxLength, nameof(destination));
        RecipientCity = CatalogText.Required(destination.City, CityMaxLength, nameof(destination));
        RecipientPhone = CatalogText.Optional(destination.Phone, PhoneMaxLength, nameof(destination));
        DestinationCountry = CatalogText.Required(destination.Country, 2, nameof(destination)).ToUpperInvariant();
        RateZone = CatalogText.Optional(destination.RateZone, RateZoneMaxLength, nameof(destination));
        Status = WmsShipmentStatuses.Draft;
    }

    private WmsShipment()
    {
        ShipmentNumber = string.Empty;
        RecipientName = string.Empty;
        RecipientAddress = string.Empty;
        RecipientPostalCode = string.Empty;
        RecipientCity = string.Empty;
        DestinationCountry = string.Empty;
        Status = WmsShipmentStatuses.Draft;
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the concurrency version.</summary>
    public int LockVersion { get; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the carrier service.</summary>
    public Guid CarrierServiceId { get; }

    /// <summary>Gets the dock door.</summary>
    public Guid? DockDoorId { get; private set; }

    /// <summary>Gets the carrier manifest, when the shipment is on one.</summary>
    public Guid? ManifestId { get; private set; }

    /// <summary>Gets the shipment number.</summary>
    public string ShipmentNumber { get; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the recipient name.</summary>
    public string RecipientName { get; }

    /// <summary>Gets the recipient street address.</summary>
    public string RecipientAddress { get; }

    /// <summary>Gets the recipient postal code.</summary>
    public string RecipientPostalCode { get; }

    /// <summary>Gets the recipient city.</summary>
    public string RecipientCity { get; }

    /// <summary>Gets the recipient phone.</summary>
    public string? RecipientPhone { get; }

    /// <summary>Gets the destination country code.</summary>
    public string DestinationCountry { get; }

    /// <summary>Gets the rate zone.</summary>
    public string? RateZone { get; }

    /// <summary>Gets the tracking number.</summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>Gets the number of parcel units.</summary>
    public int ParcelsCount { get; private set; }

    /// <summary>Gets the number of pallet units.</summary>
    public int PalletsCount { get; private set; }

    /// <summary>Gets the gross weight.</summary>
    public decimal GrossWeightKg { get; private set; }

    /// <summary>Gets the volumetric weight.</summary>
    public decimal VolumetricWeightKg { get; private set; }

    /// <summary>Gets the chargeable weight.</summary>
    public decimal ChargeableWeightKg { get; private set; }

    /// <summary>Gets the estimated cost.</summary>
    public decimal? EstimatedCost { get; private set; }

    /// <summary>Gets the waybill as JSON.</summary>
    public string? Waybill { get; private set; }

    /// <summary>Gets the last generated ZPL label.</summary>
    public string? LabelContent { get; private set; }

    /// <summary>Gets the planned dispatch time.</summary>
    public DateTime? PlannedAt { get; private set; }

    /// <summary>Gets the dispatch time.</summary>
    public DateTime? DispatchedAt { get; private set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Plans the door and time of the dispatch.</summary>
    /// <param name="dockDoorId">The dock door.</param>
    /// <param name="plannedAt">The planned time.</param>
    public void Plan(Guid? dockDoorId, DateTime? plannedAt)
    {
        DockDoorId = dockDoorId;
        PlannedAt = plannedAt;
    }

    /// <summary>Records the counts, weights and price.</summary>
    /// <param name="figures">The figures.</param>
    public void Rate(ShipmentFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        ParcelsCount = figures.ParcelsCount;
        PalletsCount = figures.PalletsCount;
        GrossWeightKg = figures.GrossWeightKg;
        VolumetricWeightKg = figures.VolumetricWeightKg;
        ChargeableWeightKg = figures.ChargeableWeightKg;
        EstimatedCost = figures.EstimatedCost;
    }

    /// <summary>Records the waybill.</summary>
    /// <param name="waybill">The waybill as JSON.</param>
    public void RecordWaybill(string waybill) => Waybill = waybill;

    /// <summary>Assigns the tracking number and marks the shipment labelled.</summary>
    /// <param name="trackingNumber">The tracking number.</param>
    public void Label(string trackingNumber)
    {
        TrackingNumber = CatalogText.Required(trackingNumber, 40, nameof(trackingNumber));
        Status = WmsShipmentStatuses.Labelled;
    }

    /// <summary>Keeps the ZPL label.</summary>
    /// <param name="content">The label.</param>
    public void KeepLabel(string content) => LabelContent = content;

    /// <summary>Cancels the shipment, which frees its load units.</summary>
    public void Cancel() => Status = WmsShipmentStatuses.Cancelled;

    /// <summary>Puts the shipment on a manifest.</summary>
    /// <param name="manifestId">The manifest.</param>
    public void Manifest(Guid manifestId)
    {
        ManifestId = manifestId;
        Status = WmsShipmentStatuses.Manifested;
    }

    /// <summary>Marks the shipment dispatched.</summary>
    /// <param name="at">The time.</param>
    public void Dispatch(DateTime at)
    {
        Status = WmsShipmentStatuses.Dispatched;
        DispatchedAt = at;
    }
}
