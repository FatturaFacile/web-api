// <copyright file="ManufacturingWorkCenterShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The gross hours of a weekday in the weekly calendar of a work center.</summary>
public sealed class ManufacturingWorkCenterShift : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the ISO weekday, 1 for Monday.</summary>
    public int Weekday { get; set; }

    /// <summary>Gets or sets the gross hours.</summary>
    public decimal AvailableHours { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
