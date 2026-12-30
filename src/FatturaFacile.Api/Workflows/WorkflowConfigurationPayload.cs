// <copyright file="WorkflowConfigurationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Escalations;
using FatturaFacile.Application.Workflows.Matrices;
using FluentValidation;

namespace FatturaFacile.Api.Workflows;

/// <summary>Reads the bodies of the matrix, delegation and escalation rule routes.</summary>
public static class WorkflowConfigurationPayload
{
    /// <summary>A new matrix.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowMatrixCommand> ReadMatrixAsync(
        JsonElement body,
        IValidator<CreateWorkflowMatrixCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkflowMatrixCommand(Matrix(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A changed matrix.</summary>
    /// <param name="id">The matrix.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowMatrixCommand> ReadMatrixAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateWorkflowMatrixCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkflowMatrixCommand(id, Matrix(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A simulation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateWorkflowMatrixQuery> ReadSimulationAsync(
        JsonElement body,
        IValidator<SimulateWorkflowMatrixQuery> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new SimulateWorkflowMatrixQuery
        {
            SubjectType = reader.ReadString(body, "subject_type"),
            MatrixId = reader.ReadGuid(body, "matrix_id"),
            Attributes = reader.ReadStructure(body, "attributes"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>A new delegation; a plain end date includes the whole day.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowDelegationCommand> ReadDelegationAsync(
        JsonElement body,
        IValidator<CreateWorkflowDelegationCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var ends = reader.ReadDate(body, "ends_at");
        if (ends.Value is { } last && IsDateOnly(body, "ends_at"))
        {
            ends = new Optional<DateTime?>(last.AddDays(1).AddSeconds(-1));
        }

        var command = new CreateWorkflowDelegationCommand
        {
            DelegateUserId = reader.ReadGuid(body, "delegate_user_id"),
            Scope = reader.ReadString(body, "scope"),
            StartsAt = reader.ReadDate(body, "starts_at"),
            EndsAt = ends,
            Reason = reader.ReadString(body, "reason"),
            DocumentTypes = reader.ReadStringList(body, "document_types"),
            AmountCap = reader.ReadDecimal(body, "amount_cap"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A new escalation rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowEscalationRuleCommand> ReadRuleAsync(
        JsonElement body,
        IValidator<CreateWorkflowEscalationRuleCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkflowEscalationRuleCommand(Rule(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>A changed escalation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowEscalationRuleCommand> ReadRuleAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateWorkflowEscalationRuleCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkflowEscalationRuleCommand(id, Rule(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static bool IsDateOnly(JsonElement body, string name) =>
        body.ValueKind == JsonValueKind.Object
        && body.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString()!.Trim().Length == "yyyy-MM-dd".Length;

    private static WorkflowEscalationRuleFields Rule(JsonFieldReader reader, JsonElement body) => new()
    {
        Name = reader.ReadString(body, "name"),
        ReminderHours = reader.ReadInt(body, "reminder_hours"),
        EscalationHours = reader.ReadInt(body, "escalation_hours"),
        EscalateToType = reader.ReadString(body, "escalate_to_type"),
        EscalateToId = reader.ReadString(body, "escalate_to_id"),
        AutoAction = reader.ReadString(body, "auto_action"),
    };

    private static WorkflowMatrixFields Matrix(JsonFieldReader reader, JsonElement body)
    {
        var fallback = reader.ReadStructure(body, "fallback_approver").Value;
        var conditions = (reader.ReadArray(body, "conditions").Value ?? [])
            .Select((item, index) => Condition(reader, item, string.Create(CultureInfo.InvariantCulture, $"conditions.{index}.")))
            .ToList();
        var tiers = (reader.ReadArray(body, "tiers").Value ?? [])
            .Select((item, index) => Tier(reader, item, string.Create(CultureInfo.InvariantCulture, $"tiers.{index}.")))
            .ToList();

        // An empty object or list means that no fallback approver is wanted.
        var hasFallback = fallback is { ValueKind: JsonValueKind.Object } found && found.GetPropertyCount() > 0;
        return new WorkflowMatrixFields
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            SubjectType = reader.ReadString(body, "subject_type"),
            Currency = reader.ReadString(body, "currency"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            AutoApproveBelow = reader.ReadDecimal(body, "auto_approve_below"),
            HasFallback = hasFallback,
            FallbackType = hasFallback ? reader.ReadString(fallback!.Value, "approver_type", "fallback_approver.approver_type") : default,
            FallbackValue = hasFallback ? reader.ReadString(fallback!.Value, "approver_value", "fallback_approver.approver_value") : default,
            Conditions = conditions,
            Tiers = tiers,
        };
    }

    private static WorkflowMatrixConditionInput Condition(JsonFieldReader reader, JsonElement item, string prefix) => new()
    {
        Field = reader.ReadString(item, "field", prefix + "field"),
        Operator = reader.ReadString(item, "operator", prefix + "operator"),
        Value = Sent(item, "value"),
    };

    private static Optional<JsonElement?> Sent(JsonElement item, string name)
    {
        if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty(name, out var value))
        {
            return default;
        }

        JsonElement? sent = value.ValueKind == JsonValueKind.Null ? null : value.Clone();
        return new Optional<JsonElement?>(sent);
    }

    private static WorkflowMatrixTierInput Tier(JsonFieldReader reader, JsonElement item, string prefix) => new()
    {
        TierLevel = reader.ReadInt(item, "tier_level", prefix + "tier_level"),
        ApproverType = reader.ReadString(item, "approver_type", prefix + "approver_type"),
        ApproverValue = reader.ReadString(item, "approver_value", prefix + "approver_value"),
        ApprovalType = reader.ReadString(item, "approval_type", prefix + "approval_type"),
        ThresholdMin = reader.ReadDecimal(item, "threshold_min", prefix + "threshold_min"),
        ThresholdMax = reader.ReadDecimal(item, "threshold_max", prefix + "threshold_max"),
        ThresholdMinInclusive = reader.ReadBoolean(item, "threshold_min_inclusive", prefix + "threshold_min_inclusive"),
        Currency = reader.ReadString(item, "currency", prefix + "currency"),
    };
}
