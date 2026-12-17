// <copyright file="QmcWorkOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the work order requests.</summary>
public static class QmcWorkOrderPayload
{
    /// <summary>Reads the body of a new work order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateQmcWorkOrderCommand> CreationAsync(JsonElement body, IValidator<CreateQmcWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new CreateQmcWorkOrderCommand()), validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateQmcWorkOrderDetailsCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateQmcWorkOrderDetailsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new UpdateQmcWorkOrderDetailsCommand { Id = id }), validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a start.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static StartQmcWorkOrderCommand Start(Guid id, JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new StartQmcWorkOrderCommand { Id = id, StopsAsset = IsObject(body) ? reader.ReadBoolean(body, "stops_asset") : default };
    }

    /// <summary>Reads the optional notes of a task.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static ToggleQmcWorkOrderTaskCommand Toggle(Guid id, Guid taskId, JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new ToggleQmcWorkOrderTaskCommand { Id = id, TaskId = taskId, Notes = IsObject(body) ? reader.ReadString(body, "notes") : default };
    }

    /// <summary>Reads the body of a spare part issue.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator of the asset module.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static async Task<ConsumeQmcWorkOrderPartCommand> PartAsync(Guid id, JsonElement body, IValidator<ConsumeWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var issue = new ConsumeWorkOrderPartCommand
        {
            Id = id,
            ProductId = reader.ReadGuid(body, "product_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return new ConsumeQmcWorkOrderPartCommand(await reader.EnsureTypesAsync(issue, validator, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Reads the body of a downtime entry.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<LogQmcWorkOrderDowntimeCommand> DowntimeAsync(Guid id, JsonElement body, IValidator<LogQmcWorkOrderDowntimeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LogQmcWorkOrderDowntimeCommand { Id = id, Minutes = reader.ReadInt(body, "minutes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a completion.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteQmcWorkOrderCommand> CompletionAsync(Guid id, JsonElement body, IValidator<CompleteQmcWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteQmcWorkOrderCommand { Completion = new CompleteWorkOrderCommand { Id = id } };
        if (IsObject(body))
        {
            command = command with
            {
                Completion = command.Completion with
                {
                    DowntimeHours = reader.ReadDecimal(body, "downtime_hours"),
                    LaborCost = reader.ReadDecimal(body, "labor_cost"),
                    PartsCost = reader.ReadDecimal(body, "parts_cost"),
                    ExternalServiceCost = reader.ReadDecimal(body, "external_service_cost"),
                    CapitalizeAsUpgrade = reader.ReadBoolean(body, "capitalize_as_upgrade"),
                    ConditionAfterMaintenance = reader.ReadString(body, "condition_after_maintenance"),
                    MeterReading = reader.ReadDecimal(body, "meter_reading"),
                    ResolutionNotes = reader.ReadString(body, "resolution_notes"),
                },
                Cause = reader.ReadString(body, "cause"),
                Remedy = reader.ReadString(body, "remedy"),
                FailureCode = reader.ReadString(body, "failure_code"),
            };
        }

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional reason of a cancellation.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static CancelQmcWorkOrderCommand Cancellation(Guid id, JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new CancelQmcWorkOrderCommand(new CancelWorkOrderCommand { Id = id, Reason = IsObject(body) ? reader.ReadString(body, "reason") : default });
    }

    private static bool IsObject(JsonElement body) => body.ValueKind == JsonValueKind.Object;

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : QmcWorkOrderFields => command with
        {
            AssetId = reader.ReadGuid(body, "asset_id"),
            Kind = reader.ReadString(body, "kind"),
            PlanId = reader.ReadGuid(body, "plan_id"),
            Draft = reader.ReadBoolean(body, "draft"),
            Tasks = Tasks(reader, body),
            Title = reader.ReadString(body, "title"),
            Priority = reader.ReadString(body, "priority"),
            ScheduledDate = reader.ReadDateOnly(body, "scheduled_date"),
            AssignedTechnicianId = reader.ReadGuid(body, "assigned_technician_id"),
            TechnicianIds = reader.ReadStringList(body, "technician_ids"),
            ProblemDescription = reader.ReadString(body, "problem_description"),
            Symptom = reader.ReadString(body, "symptom"),
            Cause = reader.ReadString(body, "cause"),
            Remedy = reader.ReadString(body, "remedy"),
            FailureCode = reader.ReadString(body, "failure_code"),
            NcrId = reader.ReadGuid(body, "ncr_id"),
            ConditionRuleId = reader.ReadGuid(body, "condition_rule_id"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
            StopsAsset = reader.ReadBoolean(body, "stops_asset"),
        };

    private static Optional<IReadOnlyList<QmcWorkOrderTaskInput>?> Tasks(JsonFieldReader reader, JsonElement body)
    {
        var rows = reader.ReadArray(body, "tasks");
        if (!rows.HasValue)
        {
            return default;
        }

        IReadOnlyList<QmcWorkOrderTaskInput>? items = rows.Value?.Select((row, index) =>
        {
            string Key(string name) => string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.{name}");
            return new QmcWorkOrderTaskInput
            {
                Title = reader.ReadString(row, "title", Key("title")).Value,
                IsRequired = reader.ReadBoolean(row, "is_required", Key("is_required")).Value,
                Notes = reader.ReadString(row, "notes", Key("notes")).Value,
            };
        }).ToList();
        return new Optional<IReadOnlyList<QmcWorkOrderTaskInput>?>(items);
    }
}
