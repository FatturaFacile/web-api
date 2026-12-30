// <copyright file="CmmsWorkOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Cmms.WorkOrders;
using FluentValidation;

namespace FatturaFacile.Api.Cmms;

/// <summary>Reads the bodies of the work order requests.</summary>
public static class CmmsWorkOrderPayload
{
    /// <summary>Reads the body of a new work order, a breakdown or a change.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The empty command.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<T> FieldsAsync<T>(T command, JsonElement body, IValidator<T> validator, CancellationToken cancellationToken)
        where T : CmmsWorkOrderFields
    {
        ArgumentNullException.ThrowIfNull(command);
        var reader = new JsonFieldReader();
        var read = command with
        {
            AssetId = reader.ReadGuid(body, "asset_id"),
            Type = reader.ReadString(body, "type"),
            Status = reader.ReadString(body, "status"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Priority = reader.ReadString(body, "priority"),
            FailureMode = reader.ReadString(body, "failure_mode"),
            Symptom = reader.ReadString(body, "symptom"),
            RootCause = reader.ReadString(body, "root_cause"),
            ResolutionNotes = reader.ReadString(body, "resolution_notes"),
            FailedAt = reader.ReadDate(body, "failed_at"),
            ScheduledFor = reader.ReadDate(body, "scheduled_for"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            AssignedToUserId = reader.ReadGuid(body, "assigned_to_user_id"),
            TechnicianId = reader.ReadGuid(body, "technician_id"),
        };
        return reader.EnsureTypesAsync(read, validator, cancellationToken);
    }

    /// <summary>Reads the body of a status change.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static TransitionCmmsWorkOrderCommand Transition(Guid id, JsonElement body, IValidator<TransitionCmmsWorkOrderCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new TransitionCmmsWorkOrderCommand
        {
            Id = id,
            To = reader.ReadString(body, "to"),
            Notes = reader.ReadString(body, "notes"),
            RootCause = reader.ReadString(body, "root_cause"),
            ResolutionNotes = reader.ReadString(body, "resolution_notes"),
            FailureMode = reader.ReadString(body, "failure_mode"),
            RestoredAt = reader.ReadDate(body, "restored_at"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of an assignment.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignCmmsWorkOrderCommand> AssignAsync(Guid id, JsonElement body, IValidator<AssignCmmsWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignCmmsWorkOrderCommand
        {
            Id = id,
            AssignedToUserId = reader.ReadGuid(body, "assigned_to_user_id"),
            TechnicianId = reader.ReadGuid(body, "technician_id"),
            ScheduledFor = reader.ReadDate(body, "scheduled_for"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a checklist result.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="taskId">The step.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static RecordCmmsTaskResultCommand TaskResult(Guid id, Guid taskId, JsonElement body, IValidator<RecordCmmsTaskResultCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCmmsTaskResultCommand
        {
            Id = id,
            TaskId = taskId,
            ResultBoolean = reader.ReadBoolean(body, "result_boolean"),
            ResultValue = reader.ReadDecimal(body, "result_value"),
            ResultText = reader.ReadString(body, "result_text"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a time booking.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static AddCmmsTimeLogCommand TimeLog(Guid id, JsonElement body, IValidator<AddCmmsTimeLogCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new AddCmmsTimeLogCommand
        {
            Id = id,
            StartedAt = reader.ReadDate(body, "started_at"),
            EndedAt = reader.ReadDate(body, "ended_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a planned part.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<AddCmmsWorkOrderPartCommand> PartAsync(Guid id, JsonElement body, IValidator<AddCmmsWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddCmmsWorkOrderPartCommand
        {
            Id = id,
            ProductId = reader.ReadGuid(body, "product_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a part consumption, which may be empty.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="partId">The planned part.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ConsumeCmmsWorkOrderPartCommand Consume(Guid id, Guid partId, JsonElement? body, IValidator<ConsumeCmmsWorkOrderPartCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ConsumeCmmsWorkOrderPartCommand
        {
            Id = id,
            PartId = partId,
            Quantity = body is { ValueKind: JsonValueKind.Object } sent ? reader.ReadDecimal(sent, "quantity") : default,
        };
        return reader.EnsureTypes(command, validator);
    }
}
