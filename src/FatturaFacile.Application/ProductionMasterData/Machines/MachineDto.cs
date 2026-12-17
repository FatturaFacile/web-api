// <copyright file="MachineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>A machine. The telemetry endpoint key is never returned.</summary>
public sealed record MachineDto
{
    /// <summary>Gets the machine.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string MachineCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the fixed asset.</summary>
    public Guid? FixedAssetId { get; init; }

    /// <summary>Gets the maintenance plan.</summary>
    public Guid? MaintenanceScheduleId { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public string? Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets a value indicating whether Industria 4.0 is enabled.</summary>
    public bool IsIndustria40Enabled { get; init; }

    /// <summary>Gets a value indicating whether Transizione 5.0 is enabled.</summary>
    public bool IsTransizione50Enabled { get; init; }

    /// <summary>Gets the telemetry device.</summary>
    public string? TelemetryDeviceId { get; init; }

    /// <summary>Gets a value indicating whether an endpoint key is set.</summary>
    public bool HasTelemetryEndpointKey { get; init; }

    /// <summary>Gets the telemetry status.</summary>
    public string? TelemetryStatus { get; init; }

    /// <summary>Gets the last telemetry.</summary>
    public DateTime? TelemetryLastSeenAt { get; init; }

    /// <summary>Gets the ideal cycle time.</summary>
    public decimal? IdealCycleTimeSecondsPerUnit { get; init; }

    /// <summary>Gets the MES profile.</summary>
    public JsonElement? MesProfile { get; init; }

    /// <summary>Gets the parallel units.</summary>
    public int ParallelCapacityUnits { get; init; }

    /// <summary>Gets the efficiency override.</summary>
    public decimal? EfficiencyFactorPercent { get; init; }

    /// <summary>Gets the machine rate override.</summary>
    public decimal? HourlyMachineRunCostRateOverride { get; init; }

    /// <summary>Gets the rated power.</summary>
    public decimal PowerKw { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public decimal HourlyRate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
