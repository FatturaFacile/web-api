// <copyright file="ManufacturingOeeLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>Production counters of a work center or machine over a period.</summary>
public sealed class ManufacturingOeeLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid? MachineId { get; set; }

    /// <summary>Gets or sets the source, manual or telemetry.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the start of the period.</summary>
    public DateTime PeriodStart { get; set; }

    /// <summary>Gets or sets the end of the period.</summary>
    public DateTime PeriodEnd { get; set; }

    /// <summary>Gets or sets the planned downtime.</summary>
    public decimal PlannedDowntimeMinutes { get; set; }

    /// <summary>Gets or sets the unplanned downtime.</summary>
    public decimal UnplannedDowntimeMinutes { get; set; }

    /// <summary>Gets or sets the loss category.</summary>
    public string? LossCategory { get; set; }

    /// <summary>Gets or sets the good units.</summary>
    public decimal GoodUnits { get; set; }

    /// <summary>Gets or sets the scrapped units.</summary>
    public decimal ScrapUnits { get; set; }

    /// <summary>Gets or sets the reworked units.</summary>
    public decimal ReworkUnits { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
