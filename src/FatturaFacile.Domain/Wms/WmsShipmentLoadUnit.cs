// <copyright file="WmsShipmentLoadUnit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A load unit carried by a shipment.
/// </summary>
public sealed class WmsShipmentLoadUnit : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsShipmentLoadUnit"/> class.
    /// </summary>
    /// <param name="shipmentId">The shipment.</param>
    /// <param name="loadUnitId">The load unit.</param>
    /// <param name="weightKg">The gross weight.</param>
    /// <param name="volumetricWeightKg">The volumetric weight.</param>
    public WmsShipmentLoadUnit(Guid shipmentId, Guid loadUnitId, decimal weightKg, decimal volumetricWeightKg)
    {
        ShipmentId = shipmentId;
        LoadUnitId = loadUnitId;
        WeightKg = weightKg;
        VolumetricWeightKg = volumetricWeightKg;
    }

    private WmsShipmentLoadUnit()
    {
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the shipment.</summary>
    public Guid ShipmentId { get; }

    /// <summary>Gets the load unit.</summary>
    public Guid LoadUnitId { get; }

    /// <summary>Gets the gross weight.</summary>
    public decimal WeightKg { get; }

    /// <summary>Gets the volumetric weight.</summary>
    public decimal VolumetricWeightKg { get; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
