// <copyright file="MachineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>The rules of the machine forms.</summary>
public static class MachineRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the machine is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, MachineFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        var kept = creating ? Presence.Optional : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "machine_code", body.MachineCode, required, 50);
        ContractRules.Text(failures, "name", body.Name, required, 200);
        _ = ContractRules.Filled(failures, "work_center_id", body.WorkCenterId, required);
        ContractRules.Text(failures, "manufacturer", body.Manufacturer, Presence.Optional, 120);
        ContractRules.Text(failures, "model", body.Model, Presence.Optional, 120);
        ContractRules.Text(failures, "serial_number", body.SerialNumber, Presence.Optional, 120);
        ContractRules.Text(failures, "telemetry_device_id", body.TelemetryDeviceId, Presence.Optional, 120);
        ContractRules.Text(failures, "telemetry_endpoint_key", body.TelemetryEndpointKey, Presence.Optional, 120);
        ContractRules.Amount(failures, "ideal_cycle_time_seconds_per_unit", body.IdealCycleTimeSecondsPerUnit, Presence.Optional, 0m, 99_999m, minExclusive: true);
        MasterDataRules.Range(failures, "parallel_capacity_units", body.ParallelCapacityUnits, kept, 1, 1000);
        ContractRules.Amount(failures, "efficiency_factor_percent", body.EfficiencyFactorPercent, Presence.Optional, 0m, 200m, minExclusive: true);
        ContractRules.Amount(failures, "hourly_machine_run_cost_rate_override", body.HourlyMachineRunCostRateOverride, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "power_kw", body.PowerKw, kept, 0m, 999_999m);
        ContractRules.Amount(failures, "hourly_rate", body.HourlyRate, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.OneOf(failures, "status", body.Status, kept, ManufacturingVocabulary.WorkCenterStatuses);
        if (body.MesProfile.Value is { ValueKind: not JsonValueKind.Null } profile && !MesProfileRules.IsValid(profile))
        {
            MasterDataRules.Invalid(failures, "mes_profile");
        }
    }

    /// <summary>Writes the sent fields on a machine.</summary>
    /// <param name="machine">The machine.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ManufacturingMachine machine, MachineFields body)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentNullException.ThrowIfNull(body);
        machine.MachineCode = body.MachineCode.Or(machine.MachineCode) ?? machine.MachineCode;
        machine.Name = body.Name.Or(machine.Name) ?? machine.Name;
        machine.WorkCenterId = body.WorkCenterId.Or(machine.WorkCenterId) ?? machine.WorkCenterId;
        machine.AssetId = body.AssetId.Or(machine.AssetId);
        machine.MaintenanceScheduleId = body.MaintenanceScheduleId.Or(machine.MaintenanceScheduleId);
        machine.Manufacturer = body.Manufacturer.Or(machine.Manufacturer);
        machine.Model = body.Model.Or(machine.Model);
        machine.SerialNumber = body.SerialNumber.Or(machine.SerialNumber);
        machine.IsIndustria40Enabled = body.IsIndustria40Enabled.Or(machine.IsIndustria40Enabled) ?? machine.IsIndustria40Enabled;
        machine.IsTransizione50Enabled = body.IsTransizione50Enabled.Or(machine.IsTransizione50Enabled) ?? machine.IsTransizione50Enabled;
        machine.TelemetryDeviceId = body.TelemetryDeviceId.Or(machine.TelemetryDeviceId);
        if (body.TelemetryEndpointKey.HasValue)
        {
            var key = body.TelemetryEndpointKey.Value;
            machine.TelemetryKeyHash = string.IsNullOrEmpty(key) ? null : TelemetryKey.Hash(key);
        }

        machine.IdealCycleTimeSecondsPerUnit = body.IdealCycleTimeSecondsPerUnit.Or(machine.IdealCycleTimeSecondsPerUnit);
        machine.ParallelCapacityUnits = body.ParallelCapacityUnits.Or(machine.ParallelCapacityUnits) ?? machine.ParallelCapacityUnits;
        machine.EfficiencyFactorPercent = body.EfficiencyFactorPercent.Or(machine.EfficiencyFactorPercent);
        machine.HourlyMachineRunCostRateOverride = body.HourlyMachineRunCostRateOverride.Or(machine.HourlyMachineRunCostRateOverride);
        machine.PowerKw = body.PowerKw.Or(machine.PowerKw) ?? machine.PowerKw;
        machine.HourlyRate = body.HourlyRate.Or(machine.HourlyRate) ?? machine.HourlyRate;
        machine.Status = body.Status.Or(machine.Status) ?? machine.Status;
        if (body.MesProfile.HasValue)
        {
            machine.MesProfile = body.MesProfile.Value is { ValueKind: JsonValueKind.Object } profile ? profile.GetRawText() : null;
        }
    }
}
