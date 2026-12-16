// <copyright file="DriverValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// The value of an allocation driver for one center and one month (for example the square meters of a cost center in 2027-03).
/// The Laravel table "analytical_driver_values".
/// </summary>
public sealed class DriverValue : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the driver.</summary>
    public Guid AllocationDriverId { get; set; }

    /// <summary>Gets or sets the center the value belongs to.</summary>
    public Guid AnalyticalCenterId { get; set; }

    /// <summary>Gets or sets the month, as "yyyy-MM".</summary>
    public string PeriodKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the value, with 4 decimals.</summary>
    public decimal Value { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
