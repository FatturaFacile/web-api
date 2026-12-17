// <copyright file="MachineFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>The fields of a machine form.</summary>
public abstract record MachineFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> MachineCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the work center.</summary>
    public Optional<Guid?> WorkCenterId { get; init; }

    /// <summary>Gets the fixed asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the maintenance plan.</summary>
    public Optional<Guid?> MaintenanceScheduleId { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public Optional<string?> Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the Industria 4.0 flag.</summary>
    public Optional<bool?> IsIndustria40Enabled { get; init; }

    /// <summary>Gets the Transizione 5.0 flag.</summary>
    public Optional<bool?> IsTransizione50Enabled { get; init; }

    /// <summary>Gets the telemetry device.</summary>
    public Optional<string?> TelemetryDeviceId { get; init; }

    /// <summary>Gets the telemetry endpoint key.</summary>
    public Optional<string?> TelemetryEndpointKey { get; init; }

    /// <summary>Gets the ideal cycle time.</summary>
    public Optional<decimal?> IdealCycleTimeSecondsPerUnit { get; init; }

    /// <summary>Gets the parallel units.</summary>
    public Optional<int?> ParallelCapacityUnits { get; init; }

    /// <summary>Gets the efficiency override.</summary>
    public Optional<decimal?> EfficiencyFactorPercent { get; init; }

    /// <summary>Gets the machine rate override.</summary>
    public Optional<decimal?> HourlyMachineRunCostRateOverride { get; init; }

    /// <summary>Gets the rated power.</summary>
    public Optional<decimal?> PowerKw { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public Optional<decimal?> HourlyRate { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the MES profile.</summary>
    public Optional<JsonElement?> MesProfile { get; init; }
}
