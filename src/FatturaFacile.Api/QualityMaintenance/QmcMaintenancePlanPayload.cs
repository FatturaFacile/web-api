// <copyright file="QmcMaintenancePlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the maintenance plan requests.</summary>
public static class QmcMaintenancePlanPayload
{
    /// <summary>Reads the body of a new plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateQmcPlanCommand> CreationAsync(JsonElement body, IValidator<CreateQmcPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new CreateQmcPlanCommand()), validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateQmcPlanCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateQmcPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new UpdateQmcPlanCommand { Id = id }), validator, cancellationToken);
    }

    /// <summary>Reads the optional date of a generated work order.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static GenerateQmcWorkOrderCommand Generation(Guid id, JsonElement body)
    {
        var reader = new JsonFieldReader();
        var date = body.ValueKind == JsonValueKind.Object ? reader.ReadDateOnly(body, "scheduled_date") : default;
        return new GenerateQmcWorkOrderCommand(id, date);
    }

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : QmcPlanFields => command with
        {
            Name = reader.ReadString(body, "name"),
            PlanCode = reader.ReadString(body, "plan_code"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            MaintenanceType = reader.ReadString(body, "maintenance_type"),
            Strategy = reader.ReadString(body, "strategy"),
            TriggerType = reader.ReadString(body, "trigger_type"),
            MeterCode = reader.ReadString(body, "meter_code"),
            MeterIntervalUnits = reader.ReadDecimal(body, "meter_interval_units"),
            RecurrenceUnit = reader.ReadString(body, "recurrence_unit"),
            RecurrenceInterval = reader.ReadInt(body, "recurrence_interval"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            EstimatedDurationHours = reader.ReadDecimal(body, "estimated_duration_hours"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
            NextDueDate = reader.ReadDateOnly(body, "next_due_date"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SafetyInstructions = reader.ReadString(body, "safety_instructions"),
            LotoRequired = reader.ReadBoolean(body, "loto_required"),
            RequiredSkills = reader.ReadStringList(body, "required_skills"),
            Checklist = Checklist(reader, body),
        };

    private static Optional<IReadOnlyList<QmcChecklistInput>?> Checklist(JsonFieldReader reader, JsonElement body)
    {
        var rows = reader.ReadArray(body, "checklist");
        if (!rows.HasValue)
        {
            return default;
        }

        IReadOnlyList<QmcChecklistInput>? items = rows.Value?.Select((row, index) =>
        {
            string Key(string name) => string.Create(CultureInfo.InvariantCulture, $"checklist.{index}.{name}");
            return new QmcChecklistInput
            {
                Title = reader.ReadString(row, "title", Key("title")).Value,
                Required = reader.ReadBoolean(row, "required", Key("required")).Value,
                Sort = reader.ReadInt(row, "sort", Key("sort")).Value,
            };
        }).ToList();
        return new Optional<IReadOnlyList<QmcChecklistInput>?>(items);
    }
}
