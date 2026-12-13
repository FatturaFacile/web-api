// <copyright file="WmsCarrierManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The end-of-day manifest (bordero) of the shipments handed to one carrier.
/// </summary>
public sealed class WmsCarrierManifest : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The state of a closed manifest.</summary>
    public const string Closed = "closed";

    /// <summary>Initializes a new instance of the <see cref="WmsCarrierManifest"/> class.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="shippingCarrierId">The carrier.</param>
    /// <param name="manifestNumber">The number.</param>
    /// <param name="manifestDate">The day.</param>
    public WmsCarrierManifest(Guid warehouseId, Guid shippingCarrierId, string manifestNumber, DateOnly manifestDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestNumber);
        WarehouseId = warehouseId;
        ShippingCarrierId = shippingCarrierId;
        ManifestNumber = manifestNumber;
        ManifestDate = manifestDate;
        Status = Closed;
    }

    private WmsCarrierManifest()
    {
        ManifestNumber = string.Empty;
        Status = Closed;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the carrier.</summary>
    public Guid ShippingCarrierId { get; }

    /// <summary>Gets the number.</summary>
    public string ManifestNumber { get; }

    /// <summary>Gets the day.</summary>
    public DateOnly ManifestDate { get; }

    /// <summary>Gets the state.</summary>
    public string Status { get; }

    /// <summary>Gets the number of shipments.</summary>
    public int ShipmentsCount { get; private set; }

    /// <summary>Gets the number of parcels and pallets.</summary>
    public int ParcelsCount { get; private set; }

    /// <summary>Gets the gross weight.</summary>
    public decimal TotalWeightKg { get; private set; }

    /// <summary>Gets when the manifest was closed.</summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>Gets who closed the manifest.</summary>
    public Guid? ClosedBy { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the totals and the closing.</summary>
    /// <param name="shipments">The number of shipments.</param>
    /// <param name="parcels">The number of parcels and pallets.</param>
    /// <param name="weightKg">The gross weight.</param>
    /// <param name="at">The closing time.</param>
    /// <param name="userId">The user.</param>
    public void Close(int shipments, int parcels, decimal weightKg, DateTime at, Guid? userId)
    {
        ShipmentsCount = shipments;
        ParcelsCount = parcels;
        TotalWeightKg = weightKg;
        ClosedAt = at;
        ClosedBy = userId;
    }
}
