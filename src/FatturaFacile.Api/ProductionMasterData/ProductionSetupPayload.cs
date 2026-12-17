// <copyright file="ProductionSetupPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Accounting;
using FatturaFacile.Application.ProductionMasterData.Machines;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FluentValidation;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads the bodies of the calendar, machine and accounting endpoints.</summary>
public static class ProductionSetupPayload
{
    /// <summary>Reads the body of a new calendar.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkingCalendarCommand> CalendarAsync(JsonElement body, IValidator<CreateWorkingCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkingCalendarCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Timezone = reader.ReadString(body, "timezone"),
            CountryCode = reader.ReadString(body, "country_code"),
            RegionCode = reader.ReadString(body, "region_code"),
            InheritHolidayCalendarId = reader.ReadGuid(body, "inherit_holiday_calendar_id"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            Shifts = Shifts(reader, body),
            Closures = Closures(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a calendar change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkingCalendarCommand> CalendarChangeAsync(Guid id, JsonElement body, IValidator<UpdateWorkingCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkingCalendarCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Timezone = reader.ReadString(body, "timezone"),
            CountryCode = reader.ReadString(body, "country_code"),
            RegionCode = reader.ReadString(body, "region_code"),
            InheritHolidayCalendarId = reader.ReadGuid(body, "inherit_holiday_calendar_id"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            Shifts = Shifts(reader, body),
            Closures = Closures(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new machine.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateMachineCommand> MachineAsync(JsonElement body, IValidator<CreateMachineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMachineCommand
        {
            MachineCode = reader.ReadString(body, "machine_code"),
            Name = reader.ReadString(body, "name"),
            WorkCenterId = reader.ReadGuid(body, "work_center_id"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            MaintenanceScheduleId = reader.ReadGuid(body, "maintenance_schedule_id"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Model = reader.ReadString(body, "model"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            IsIndustria40Enabled = reader.ReadBoolean(body, "is_industria_40_enabled"),
            IsTransizione50Enabled = reader.ReadBoolean(body, "is_transizione_50_enabled"),
            TelemetryDeviceId = reader.ReadString(body, "telemetry_device_id"),
            TelemetryEndpointKey = reader.ReadString(body, "telemetry_endpoint_key"),
            IdealCycleTimeSecondsPerUnit = reader.ReadDecimal(body, "ideal_cycle_time_seconds_per_unit"),
            ParallelCapacityUnits = reader.ReadInt(body, "parallel_capacity_units"),
            EfficiencyFactorPercent = reader.ReadDecimal(body, "efficiency_factor_percent"),
            HourlyMachineRunCostRateOverride = reader.ReadDecimal(body, "hourly_machine_run_cost_rate_override"),
            PowerKw = reader.ReadDecimal(body, "power_kw"),
            HourlyRate = reader.ReadDecimal(body, "hourly_rate"),
            Status = reader.ReadString(body, "status"),
            MesProfile = reader.ReadStructure(body, "mes_profile"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a machine change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateMachineCommand> MachineChangeAsync(Guid id, JsonElement body, IValidator<UpdateMachineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateMachineCommand
        {
            Id = id,
            MachineCode = reader.ReadString(body, "machine_code"),
            Name = reader.ReadString(body, "name"),
            WorkCenterId = reader.ReadGuid(body, "work_center_id"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            MaintenanceScheduleId = reader.ReadGuid(body, "maintenance_schedule_id"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Model = reader.ReadString(body, "model"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            IsIndustria40Enabled = reader.ReadBoolean(body, "is_industria_40_enabled"),
            IsTransizione50Enabled = reader.ReadBoolean(body, "is_transizione_50_enabled"),
            TelemetryDeviceId = reader.ReadString(body, "telemetry_device_id"),
            TelemetryEndpointKey = reader.ReadString(body, "telemetry_endpoint_key"),
            IdealCycleTimeSecondsPerUnit = reader.ReadDecimal(body, "ideal_cycle_time_seconds_per_unit"),
            ParallelCapacityUnits = reader.ReadInt(body, "parallel_capacity_units"),
            EfficiencyFactorPercent = reader.ReadDecimal(body, "efficiency_factor_percent"),
            HourlyMachineRunCostRateOverride = reader.ReadDecimal(body, "hourly_machine_run_cost_rate_override"),
            PowerKw = reader.ReadDecimal(body, "power_kw"),
            HourlyRate = reader.ReadDecimal(body, "hourly_rate"),
            Status = reader.ReadString(body, "status"),
            MesProfile = reader.ReadStructure(body, "mes_profile"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a telemetry ping.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TelemetryPingCommand> TelemetryAsync(Guid id, JsonElement body, IValidator<TelemetryPingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TelemetryPingCommand
        {
            Id = id,
            TelemetryEndpointKey = reader.ReadString(body, "telemetry_endpoint_key"),
            Status = reader.ReadString(body, "status"),
            RecordedAt = reader.ReadDate(body, "recorded_at"),
            PeriodStart = reader.ReadDate(body, "period_start"),
            PeriodEnd = reader.ReadDate(body, "period_end"),
            UnplannedDowntimeMinutes = reader.ReadDecimal(body, "unplanned_downtime_minutes"),
            LossCategory = reader.ReadString(body, "loss_category"),
            GoodUnits = reader.ReadDecimal(body, "good_units"),
            ScrapUnits = reader.ReadDecimal(body, "scrap_units"),
            ReworkUnits = reader.ReadDecimal(body, "rework_units"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the account codes.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAccountingSettingsCommand> AccountingAsync(JsonElement body, IValidator<UpdateAccountingSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var codes = ManufacturingAccounts.Roles.ToDictionary(role => role, role => reader.ReadString(body, role + "_account_code"), StringComparer.Ordinal);
        return reader.EnsureTypesAsync(new UpdateAccountingSettingsCommand(codes), validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<CalendarShiftInput>?> Shifts(JsonFieldReader reader, JsonElement body) =>
        JsonLines.Read(reader, body, "shifts", (line, prefix) => new CalendarShiftInput
        {
            DayOfWeek = reader.ReadInt(line, "day_of_week", prefix + "day_of_week"),
            ShiftCode = reader.ReadString(line, "shift_code", prefix + "shift_code"),
            StartTime = reader.ReadString(line, "start_time", prefix + "start_time"),
            EndTime = reader.ReadString(line, "end_time", prefix + "end_time"),
            BreakMinutes = reader.ReadInt(line, "break_minutes", prefix + "break_minutes"),
            LaborMultiplier = reader.ReadDecimal(line, "labor_multiplier", prefix + "labor_multiplier"),
        });

    private static Optional<IReadOnlyList<CalendarClosureInput>?> Closures(JsonFieldReader reader, JsonElement body) =>
        JsonLines.Read(reader, body, "closures", (line, prefix) => new CalendarClosureInput
        {
            StartsOn = reader.ReadDateOnly(line, "starts_on", prefix + "starts_on"),
            EndsOn = reader.ReadDateOnly(line, "ends_on", prefix + "ends_on"),
            Reason = reader.ReadString(line, "reason", prefix + "reason"),
        });
}
