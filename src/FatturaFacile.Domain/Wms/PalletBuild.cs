// <copyright file="PalletBuild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A pallet built from the closed parcels of several orders.
/// </summary>
public sealed class PalletBuild : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest destination key.</summary>
    public const int DestinationKeyMaxLength = 190;

    /// <summary>
    /// Initializes a new instance of the <see cref="PalletBuild"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="loadUnitId">The load unit that holds the pallet.</param>
    /// <param name="destination">The destination.</param>
    /// <param name="load">The totals.</param>
    public PalletBuild(Guid warehouseId, Guid loadUnitId, PalletDestination destination, PalletLoad load)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(load);
        WarehouseId = warehouseId;
        LoadUnitId = loadUnitId;
        DestinationKey = destination.Key;
        DestinationCountry = destination.Country;
        DestinationPostalCode = destination.PostalCode;
        Carrier = destination.Carrier;
        ParcelsCount = load.ParcelsCount;
        OrdersCount = load.OrdersCount;
        ParcelsWeightKg = load.ParcelsWeightKg;
        GrossWeightKg = load.GrossWeightKg;
        VolumeM3 = load.VolumeM3;
        StackHeightCm = load.StackHeightCm;
        Status = WmsPalletBuildStatuses.Built;
    }

    private PalletBuild()
    {
        DestinationKey = string.Empty;
        Status = WmsPalletBuildStatuses.Built;
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the concurrency version.</summary>
    public int LockVersion { get; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the load unit.</summary>
    public Guid LoadUnitId { get; }

    /// <summary>Gets the destination key.</summary>
    public string DestinationKey { get; }

    /// <summary>Gets the destination country.</summary>
    public string? DestinationCountry { get; }

    /// <summary>Gets the destination postal code.</summary>
    public string? DestinationPostalCode { get; }

    /// <summary>Gets the carrier.</summary>
    public string? Carrier { get; }

    /// <summary>Gets the number of parcels.</summary>
    public int ParcelsCount { get; }

    /// <summary>Gets the number of orders.</summary>
    public int OrdersCount { get; }

    /// <summary>Gets the weight of the parcels.</summary>
    public decimal ParcelsWeightKg { get; }

    /// <summary>Gets the gross weight.</summary>
    public decimal GrossWeightKg { get; }

    /// <summary>Gets the volume.</summary>
    public decimal VolumeM3 { get; }

    /// <summary>Gets the stack height.</summary>
    public decimal StackHeightCm { get; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Marks the pallet taken apart.</summary>
    public void Dissolve() => Status = WmsPalletBuildStatuses.Dissolved;
}
