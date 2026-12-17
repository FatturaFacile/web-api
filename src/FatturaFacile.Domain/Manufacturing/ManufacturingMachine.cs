// <copyright file="ManufacturingMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A machine of a work center with its asset, maintenance and telemetry linkage.</summary>
public sealed class ManufacturingMachine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string MachineCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the fixed asset of the machine.</summary>
    public Guid? AssetId { get; set; }

    /// <summary>Gets or sets the maintenance plan.</summary>
    public Guid? MaintenanceScheduleId { get; set; }

    /// <summary>Gets or sets the manufacturer.</summary>
    public string? Manufacturer { get; set; }

    /// <summary>Gets or sets the model.</summary>
    public string? Model { get; set; }

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether Industria 4.0 telemetry is enabled.</summary>
    public bool IsIndustria40Enabled { get; set; }

    /// <summary>Gets or sets a value indicating whether Transizione 5.0 telemetry is enabled.</summary>
    public bool IsTransizione50Enabled { get; set; }

    /// <summary>Gets or sets the telemetry device.</summary>
    public string? TelemetryDeviceId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the telemetry endpoint key; the key itself is never stored.</summary>
    public string? TelemetryKeyHash { get; set; }

    /// <summary>Gets or sets the last reported telemetry status.</summary>
    public string? TelemetryStatus { get; set; }

    /// <summary>Gets or sets the time of the last telemetry.</summary>
    public DateTime? TelemetryLastSeenAt { get; set; }

    /// <summary>Gets or sets the ideal cycle time.</summary>
    public decimal? IdealCycleTimeSecondsPerUnit { get; set; }

    /// <summary>Gets or sets the units working in parallel.</summary>
    public int ParallelCapacityUnits { get; set; } = 1;

    /// <summary>Gets or sets the efficiency, overriding the one of the work center.</summary>
    public decimal? EfficiencyFactorPercent { get; set; }

    /// <summary>Gets or sets the machine cost per hour, overriding the one of the work center.</summary>
    public decimal? HourlyMachineRunCostRateOverride { get; set; }

    /// <summary>Gets or sets the rated power.</summary>
    public decimal PowerKw { get; set; }

    /// <summary>Gets or sets the hourly rate.</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="ManufacturingVocabulary.WorkCenterStatuses"/>.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the JSON profile read by the MES.</summary>
    public string? MesProfile { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
