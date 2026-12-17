// <copyright file="RoutingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.Routings.Calculation;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FluentValidation;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads the bodies of the routing and work center calendar endpoints.</summary>
public static class RoutingPayload
{
    /// <summary>Reads the body of CreateRoutingCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRoutingCommand> RoutingAsync(JsonElement body, IValidator<CreateRoutingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRoutingCommand
        {
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            BomId = reader.ReadGuid(body, "bom_id"),
            Status = reader.ReadString(body, "status"),
            Name = reader.ReadString(body, "name"),
            Revision = reader.ReadString(body, "revision"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
            Operations = Operations(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateRoutingCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRoutingCommand> RoutingChangeAsync(Guid id, JsonElement body, IValidator<UpdateRoutingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRoutingCommand
        {
            Id = id,
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            BomId = reader.ReadGuid(body, "bom_id"),
            Status = reader.ReadString(body, "status"),
            Name = reader.ReadString(body, "name"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
            Operations = Operations(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CalculateRoutingQuery.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<CalculateRoutingQuery> CalculationAsync(Guid id, JsonElement body, IValidator<CalculateRoutingQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CalculateRoutingQuery
        {
            Id = id,
            Quantity = reader.ReadDecimal(body, "quantity"),
            IncludeOverlap = reader.ReadBoolean(body, "include_overlap"),
            StartDatetime = reader.ReadDate(body, "start_datetime"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of SetWorkCenterCalendarCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetWorkCenterCalendarCommand> CalendarAsync(Guid id, JsonElement body, IValidator<SetWorkCenterCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetWorkCenterCalendarCommand
        {
            Id = id,
            Days = Array(reader, body, "days", "days", (line, prefix) => new CalendarDayInput
            {
                Weekday = reader.ReadInt(line, "weekday", prefix + "weekday"),
                AvailableHours = reader.ReadDecimal(line, "available_hours", prefix + "available_hours"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of SetCalendarExceptionCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetCalendarExceptionCommand> ExceptionAsync(Guid id, JsonElement body, IValidator<SetCalendarExceptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetCalendarExceptionCommand
        {
            Id = id,
            CalendarDate = reader.ReadDateOnly(body, "calendar_date"),
            AvailableHours = reader.ReadDecimal(body, "available_hours"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<T>?> Array<T>(JsonFieldReader reader, JsonElement body, string name, string errorKey, Func<JsonElement, string, T> read)
    {
        var array = reader.ReadArray(body, name, errorKey);
        if (!array.HasValue)
        {
            return default;
        }

        IReadOnlyList<T>? lines = array.Value is null
            ? null
            : [.. array.Value.Select((line, index) => read(line, string.Create(CultureInfo.InvariantCulture, $"{errorKey}.{index}.")))];
        return new Optional<IReadOnlyList<T>?>(lines);
    }

    private static Optional<IReadOnlyList<RoutingOperationInput>?> Operations(JsonFieldReader reader, JsonElement body) =>
        Array(reader, body, "operations", "operations", (line, prefix) => new RoutingOperationInput
        {
            Sequence = reader.ReadInt(line, "sequence", prefix + "sequence"),
            OperationCode = reader.ReadString(line, "operation_code", prefix + "operation_code"),
            Name = reader.ReadString(line, "name", prefix + "name"),
            Description = reader.ReadString(line, "description", prefix + "description"),
            WorkCenterId = reader.ReadGuid(line, "work_center_id", prefix + "work_center_id"),
            OperationType = reader.ReadString(line, "operation_type", prefix + "operation_type"),
            IsSubcontracted = reader.ReadBoolean(line, "is_subcontracted", prefix + "is_subcontracted"),
            SetupTimeMinutes = reader.ReadDecimal(line, "setup_time_minutes", prefix + "setup_time_minutes"),
            RunTimeMinutesPerUnit = reader.ReadDecimal(line, "run_time_minutes_per_unit", prefix + "run_time_minutes_per_unit"),
            LaborTimeMinutesPerUnit = reader.ReadDecimal(line, "labor_time_minutes_per_unit", prefix + "labor_time_minutes_per_unit"),
            QueueTimeMinutes = reader.ReadDecimal(line, "queue_time_minutes", prefix + "queue_time_minutes"),
            WaitTimeMinutes = reader.ReadDecimal(line, "wait_time_minutes", prefix + "wait_time_minutes"),
            TeardownTimeMinutes = reader.ReadDecimal(line, "teardown_time_minutes", prefix + "teardown_time_minutes"),
            PostOperationWaitMinutes = reader.ReadDecimal(line, "post_operation_wait_minutes", prefix + "post_operation_wait_minutes"),
            MoveTimeMinutes = reader.ReadDecimal(line, "move_time_minutes", prefix + "move_time_minutes"),
            OverlapTransferBatchQty = reader.ReadDecimal(line, "overlap_transfer_batch_qty", prefix + "overlap_transfer_batch_qty"),
            RequiredOperators = reader.ReadInt(line, "required_operators", prefix + "required_operators"),
            AlternateWorkCenterIds = reader.ReadStringList(line, "alternate_work_center_ids"),
            SubcontractorContactId = reader.ReadGuid(line, "subcontractor_contact_id", prefix + "subcontractor_contact_id"),
            SubcontractUnitCost = reader.ReadDecimal(line, "subcontract_unit_cost", prefix + "subcontract_unit_cost"),
            MachineCenterId = reader.ReadGuid(line, "machine_center_id", prefix + "machine_center_id"),
            QualityPlanId = reader.ReadGuid(line, "quality_plan_id", prefix + "quality_plan_id"),
            LinkedQualityControlPointId = reader.ReadGuid(line, "linked_quality_control_point_id", prefix + "linked_quality_control_point_id"),
            WorkInstructionDocId = reader.ReadGuid(line, "work_instruction_doc_id", prefix + "work_instruction_doc_id"),
            BomComponents = Array(reader, line, "bom_components", prefix + "bom_components", (link, linkPrefix) => new RoutingComponentInput
            {
                BomComponentId = reader.ReadGuid(link, "bom_component_id", linkPrefix + "bom_component_id"),
                BackflushOnCompletion = reader.ReadBoolean(link, "backflush_on_completion", linkPrefix + "backflush_on_completion"),
                Notes = reader.ReadString(link, "notes", linkPrefix + "notes"),
            }),
        });
}
