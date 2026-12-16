// <copyright file="CostAllocationDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>An allocation driver; rows without a tenant are read-only defaults (Laravel "cost_allocation_drivers").</summary>
public sealed class CostAllocationDriver : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit of measure.</summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>Gets or sets where the quantities come from.</summary>
    public string SourceModule { get; set; } = DriverSources.Manual;

    /// <summary>Gets or sets the behaviour.</summary>
    public string DriverType { get; set; } = DriverTypes.Statistical;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
