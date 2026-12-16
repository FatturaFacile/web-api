// <copyright file="MaintenancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.AssetManagement;

/// <summary>Reads the JSON bodies of the maintenance forms, reporting values of the wrong type with the validation errors.</summary>
public static class MaintenancePayload
{
    /// <summary>Reads a new maintenance plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateMaintenancePlanCommand> PlanAsync(JsonElement body, IValidator<CreateMaintenancePlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMaintenancePlanCommand
        {
            Name = reader.ReadString(body, "name"),
            PlanCode = reader.ReadString(body, "plan_code"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            AssetClassId = reader.ReadGuid(body, "asset_class_id"),
            MaintenanceType = reader.ReadString(body, "maintenance_type"),
            TriggerType = reader.ReadString(body, "trigger_type"),
            FrequencyDays = reader.ReadInt(body, "frequency_days"),
            MeterCode = reader.ReadString(body, "meter_code"),
            MeterIntervalUnits = reader.ReadDecimal(body, "meter_interval_units"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            EstimatedDurationHours = reader.ReadDecimal(body, "estimated_duration_hours"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
            NextDueDate = reader.ReadDateOnly(body, "next_due_date"),
            Checklist = reader.ReadStringList(body, "checklist"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a maintenance plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateMaintenancePlanCommand> PlanChangeAsync(Guid id, JsonElement body, IValidator<UpdateMaintenancePlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateMaintenancePlanCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            PlanCode = reader.ReadString(body, "plan_code"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            AssetClassId = reader.ReadGuid(body, "asset_class_id"),
            MaintenanceType = reader.ReadString(body, "maintenance_type"),
            TriggerType = reader.ReadString(body, "trigger_type"),
            FrequencyDays = reader.ReadInt(body, "frequency_days"),
            MeterCode = reader.ReadString(body, "meter_code"),
            MeterIntervalUnits = reader.ReadDecimal(body, "meter_interval_units"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            EstimatedDurationHours = reader.ReadDecimal(body, "estimated_duration_hours"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
            NextDueDate = reader.ReadDateOnly(body, "next_due_date"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Checklist = reader.ReadStringList(body, "checklist"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the opening of the work order of a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<GenerateWorkOrderCommand> GenerateAsync(Guid planId, JsonElement? body, IValidator<GenerateWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateWorkOrderCommand { PlanId = planId, ScheduledDate = reader.ReadDateOnly(body ?? default, "scheduled_date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new work order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateWorkOrderCommand> WorkOrderAsync(JsonElement body, IValidator<CreateWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkOrderCommand
        {
            AssetId = reader.ReadGuid(body, "asset_id"),
            PlanId = reader.ReadGuid(body, "plan_id"),
            MaintenanceType = reader.ReadString(body, "maintenance_type"),
            Priority = reader.ReadString(body, "priority"),
            ScheduledDate = reader.ReadDateOnly(body, "scheduled_date"),
            AssignedTechnicianId = reader.ReadGuid(body, "assigned_technician_id"),
            ProblemDescription = reader.ReadString(body, "problem_description"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the start of a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<StartWorkOrderCommand> StartAsync(Guid id, JsonElement? body, IValidator<StartWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartWorkOrderCommand { Id = id, StopsAsset = reader.ReadBoolean(body ?? default, "stops_asset") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a spare part issue.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ConsumeWorkOrderPartCommand> PartAsync(Guid id, JsonElement body, IValidator<ConsumeWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConsumeWorkOrderPartCommand
        {
            Id = id,
            ProductId = reader.ReadGuid(body, "product_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the completion of a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CompleteWorkOrderCommand> CompleteAsync(Guid id, JsonElement? body, IValidator<CompleteWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var json = body ?? default;
        var parts = reader.ReadArray(json, "parts_consumed");
        var command = new CompleteWorkOrderCommand
        {
            Id = id,
            DowntimeHours = reader.ReadDecimal(json, "downtime_hours"),
            LaborCost = reader.ReadDecimal(json, "labor_cost"),
            PartsCost = reader.ReadDecimal(json, "parts_cost"),
            ExternalServiceCost = reader.ReadDecimal(json, "external_service_cost"),
            CapitalizeAsUpgrade = reader.ReadBoolean(json, "capitalize_as_upgrade"),
            ConditionAfterMaintenance = reader.ReadString(json, "condition_after_maintenance"),
            MeterReading = reader.ReadDecimal(json, "meter_reading"),
            ResolutionNotes = reader.ReadString(json, "resolution_notes"),
            PartsConsumed = parts.Value is { } items
                ? new Optional<IReadOnlyList<ConsumedPartLine>?>(
                    [.. items.Select(item => new ConsumedPartLine(reader.ReadString(item, "description", "parts_consumed").Value, reader.ReadDecimal(item, "quantity", "parts_consumed").Value))])
                : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cancellation of a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CancelWorkOrderCommand> CancelAsync(Guid id, JsonElement? body, IValidator<CancelWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelWorkOrderCommand { Id = id, Reason = reader.ReadString(body ?? default, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
