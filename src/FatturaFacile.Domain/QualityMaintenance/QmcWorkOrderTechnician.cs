// <copyright file="QmcWorkOrderTechnician.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A technician of a maintenance work order.</summary>
public sealed class QmcWorkOrderTechnician : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the technician.</summary>
    public Guid UserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
