// <copyright file="PackingSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A packing session at a packing station. The packing workbench routes extend it.
/// </summary>
public sealed class PackingSession : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PackingSession"/> class.
    /// </summary>
    /// <param name="packingStationId">The packing station.</param>
    public PackingSession(Guid packingStationId)
    {
        PackingStationId = packingStationId;
        Status = WmsPackingSessionStatuses.Open;
    }

    private PackingSession()
    {
        Status = WmsPackingSessionStatuses.Open;
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the packing station.</summary>
    public Guid PackingStationId { get; }

    /// <summary>Gets the picking wave the session packs.</summary>
    public Guid? PickingWaveId { get; private set; }

    /// <summary>Gets the sales order the session packs.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Binds the session to the order it packs.</summary>
    /// <param name="pickingWaveId">The picking wave the goods come from.</param>
    /// <param name="salesOrderId">The sales order.</param>
    public void Pack(Guid? pickingWaveId, Guid? salesOrderId)
    {
        PickingWaveId = pickingWaveId;
        SalesOrderId = salesOrderId;
    }

    /// <summary>Closes the session.</summary>
    public void Close() => Status = WmsPackingSessionStatuses.Closed;
}
