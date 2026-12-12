// <copyright file="PalletBuildParcel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A parcel of a consolidated pallet.
/// </summary>
public sealed class PalletBuildParcel : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PalletBuildParcel"/> class.
    /// </summary>
    /// <param name="palletBuildId">The pallet.</param>
    /// <param name="placement">The place of the parcel.</param>
    public PalletBuildParcel(Guid palletBuildId, PalletParcelPlacement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);
        PalletBuildId = palletBuildId;
        ShipmentParcelId = placement.ShipmentParcelId;
        SalesOrderId = placement.SalesOrderId;
        LayerNumber = placement.LayerNumber;
        Position = placement.Position;
        WeightKg = placement.WeightKg;
        VolumeM3 = placement.VolumeM3;
        IsStackable = placement.IsStackable;
    }

    private PalletBuildParcel()
    {
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the pallet.</summary>
    public Guid PalletBuildId { get; }

    /// <summary>Gets the parcel.</summary>
    public Guid ShipmentParcelId { get; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; }

    /// <summary>Gets the layer.</summary>
    public int LayerNumber { get; }

    /// <summary>Gets the position.</summary>
    public int Position { get; }

    /// <summary>Gets the weight.</summary>
    public decimal WeightKg { get; }

    /// <summary>Gets the volume.</summary>
    public decimal VolumeM3 { get; }

    /// <summary>Gets a value indicating whether something may stand on the parcel.</summary>
    public bool IsStackable { get; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
