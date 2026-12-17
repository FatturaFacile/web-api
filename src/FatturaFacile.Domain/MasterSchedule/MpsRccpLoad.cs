// <copyright file="MpsRccpLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>The rough-cut capacity load of a work centre in a period.</summary>
public sealed class MpsRccpLoad : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the horizon.</summary>
    public Guid HorizonId { get; set; }

    /// <summary>Gets or sets the work centre.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the work centre name.</summary>
    public string WorkCenterName { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the available hours.</summary>
    public decimal AvailableHours { get; set; }

    /// <summary>Gets or sets the required hours.</summary>
    public decimal RequiredHours { get; set; }

    /// <summary>Gets or sets the load percentage.</summary>
    public decimal LoadPct { get; set; }

    /// <summary>Gets or sets a value indicating whether the load is above capacity.</summary>
    public bool IsOverloaded { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
