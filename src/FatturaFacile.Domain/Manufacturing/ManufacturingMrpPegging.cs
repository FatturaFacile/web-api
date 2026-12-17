// <copyright file="ManufacturingMrpPegging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The demand a planned order covers.</summary>
public sealed class ManufacturingMrpPegging : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the planned order.</summary>
    public Guid PlannedOrderId { get; set; }

    /// <summary>Gets or sets the kind of demand.</summary>
    public string DemandType { get; set; } = string.Empty;

    /// <summary>Gets or sets the demanding record.</summary>
    public Guid? DemandReferenceId { get; set; }

    /// <summary>Gets or sets the covered quantity.</summary>
    public decimal PeggedQuantity { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
