// <copyright file="QmcConditionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.QualityMaintenance.Conditions;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the condition monitoring requests.</summary>
public static class QmcConditionPayload
{
    /// <summary>Reads the body of a new rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateConditionRuleCommand> CreationAsync(JsonElement body, IValidator<CreateConditionRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new CreateConditionRuleCommand()), validator, cancellationToken);
    }

    /// <summary>Reads the body of a rule change.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateConditionRuleCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateConditionRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new UpdateConditionRuleCommand { Id = id }), validator, cancellationToken);
    }

    /// <summary>Reads one reading, or a batch under "readings".</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordConditionReadingsCommand> ReadingsAsync(JsonElement body, IValidator<RecordConditionReadingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var batch = body.ValueKind == JsonValueKind.Object ? reader.ReadArray(body, "readings") : default;
        List<ConditionReadingInput> readings = [];
        if (batch.HasValue)
        {
            readings = [.. (batch.Value ?? []).Select((row, index) => Reading(reader, row, string.Create(CultureInfo.InvariantCulture, $"readings.{index}.")))];
        }
        else if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("rule_id", out _))
        {
            readings = [Reading(reader, body, "readings.0.")];
        }

        return reader.EnsureTypesAsync(new RecordConditionReadingsCommand(readings), validator, cancellationToken);
    }

    private static ConditionReadingInput Reading(JsonFieldReader reader, JsonElement row, string prefix) => new()
    {
        RuleId = reader.ReadGuid(row, "rule_id", prefix + "rule_id").Value,
        Value = reader.ReadDecimal(row, "value", prefix + "value").Value,
        ReadAt = reader.ReadDate(row, "read_at", prefix + "read_at").Value,
        Source = reader.ReadString(row, "source", prefix + "source").Value,
    };

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ConditionRuleFields => command with
        {
            AssetId = reader.ReadGuid(body, "asset_id"),
            Name = reader.ReadString(body, "name"),
            ParameterCode = reader.ReadString(body, "parameter_code"),
            Unit = reader.ReadString(body, "unit"),
            Direction = reader.ReadString(body, "direction"),
            WarningThreshold = reader.ReadDecimal(body, "warning_threshold"),
            CriticalThreshold = reader.ReadDecimal(body, "critical_threshold"),
            PlanId = reader.ReadGuid(body, "plan_id"),
            AutoWorkOrder = reader.ReadBoolean(body, "auto_work_order"),
            CooldownHours = reader.ReadInt(body, "cooldown_hours"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
}
