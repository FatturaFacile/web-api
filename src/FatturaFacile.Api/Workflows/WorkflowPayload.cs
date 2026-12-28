// <copyright file="WorkflowPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Definitions;
using FatturaFacile.Application.Workflows.Graph;
using FluentValidation;

namespace FatturaFacile.Api.Workflows;

/// <summary>Reads the bodies of the workflow requests.</summary>
public static class WorkflowPayload
{
    /// <summary>Reads a new definition.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowDefinitionCommand> ReadCreateAsync(
        JsonElement body,
        IValidator<CreateWorkflowDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var nodes = (reader.ReadArray(body, "nodes").Value ?? [])
            .Select((item, index) => ReadNode(reader, item, string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.")))
            .ToList();
        var transitions = (reader.ReadArray(body, "transitions").Value ?? [])
            .Select((item, index) => ReadInline(reader, item, string.Create(CultureInfo.InvariantCulture, $"transitions.{index}.")))
            .ToList();
        var command = new CreateWorkflowDefinitionCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            TargetEntityType = reader.ReadString(body, "target_entity_type"),
            ConfigurationJson = Json(reader, body, "configuration", "configuration"),
            Nodes = nodes,
            Transitions = transitions,
            Publish = reader.ReadBoolean(body, "publish").Value ?? false,
            ProhibitedFields = Sent(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of a definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="ifMatch">The "If-Match" header.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowDefinitionCommand> ReadUpdateAsync(
        Guid id,
        string? ifMatch,
        JsonElement body,
        IValidator<UpdateWorkflowDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var digits = new string([.. (ifMatch ?? string.Empty).SkipWhile(c => !char.IsAsciiDigit(c)).TakeWhile(char.IsAsciiDigit)]);
        var command = new UpdateWorkflowDefinitionCommand
        {
            Id = id,
            ExpectedLockVersion = int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var expected) ? expected : null,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            TargetEntityType = reader.ReadString(body, "target_entity_type"),
            ConfigurationJson = Json(reader, body, "configuration", "configuration"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ProhibitedFields = Sent(body, "nodes", "transitions", "publish"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new node.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowNodeCommand> ReadNewNodeAsync(
        Guid definitionId,
        JsonElement body,
        IValidator<CreateWorkflowNodeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var node = ReadNode(reader, body, string.Empty);
        var command = new CreateWorkflowNodeCommand
        {
            DefinitionId = definitionId,
            NodeKey = node.NodeKey,
            Name = node.Name,
            NodeType = node.NodeType,
            ApprovalType = node.ApprovalType,
            AssigneeType = node.AssigneeType,
            AssigneeId = node.AssigneeId,
            TimeoutHours = node.TimeoutHours,
            EscalationRuleId = node.EscalationRuleId,
            BusinessCalendarId = node.BusinessCalendarId,
            UiMetadataJson = node.UiMetadataJson,
            ConfigJson = node.ConfigJson,
            PositionX = node.PositionX,
            PositionY = node.PositionY,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of a node.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowNodeCommand> ReadNodeChangeAsync(
        Guid definitionId,
        Guid nodeId,
        JsonElement body,
        IValidator<UpdateWorkflowNodeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var node = ReadNode(reader, body, string.Empty);
        var command = new UpdateWorkflowNodeCommand
        {
            DefinitionId = definitionId,
            NodeId = nodeId,
            NodeKey = node.NodeKey,
            Name = node.Name,
            NodeType = node.NodeType,
            ApprovalType = node.ApprovalType,
            AssigneeType = node.AssigneeType,
            AssigneeId = node.AssigneeId,
            TimeoutHours = node.TimeoutHours,
            EscalationRuleId = node.EscalationRuleId,
            BusinessCalendarId = node.BusinessCalendarId,
            UiMetadataJson = node.UiMetadataJson,
            ConfigJson = node.ConfigJson,
            PositionX = node.PositionX,
            PositionY = node.PositionY,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new transition.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkflowTransitionCommand> ReadNewTransitionAsync(
        Guid definitionId,
        JsonElement body,
        IValidator<CreateWorkflowTransitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fields = ReadTransition(reader, body, string.Empty);
        var command = new CreateWorkflowTransitionCommand
        {
            DefinitionId = definitionId,
            FromNodeId = reader.ReadGuid(body, "from_node_id"),
            ToNodeId = reader.ReadGuid(body, "to_node_id"),
            ActionTrigger = fields.ActionTrigger,
            Priority = fields.Priority,
            ConditionRulesJson = fields.ConditionRulesJson,
            ConditionExpression = fields.ConditionExpression,
            Label = fields.Label,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of a transition.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="transitionId">The transition.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkflowTransitionCommand> ReadTransitionChangeAsync(
        Guid definitionId,
        Guid transitionId,
        JsonElement body,
        IValidator<UpdateWorkflowTransitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fields = ReadTransition(reader, body, string.Empty);
        var command = new UpdateWorkflowTransitionCommand
        {
            DefinitionId = definitionId,
            TransitionId = transitionId,
            FromNodeId = reader.ReadGuid(body, "from_node_id"),
            ToNodeId = reader.ReadGuid(body, "to_node_id"),
            ActionTrigger = fields.ActionTrigger,
            Priority = fields.Priority,
            ConditionRulesJson = fields.ConditionRulesJson,
            ConditionExpression = fields.ConditionExpression,
            Label = fields.Label,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<string> Sent(JsonElement body, params string[] names) =>
        [.. names.Where(name => body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out _))];

    private static Optional<string?> Json(JsonFieldReader reader, JsonElement body, string name, string errorKey)
    {
        var value = reader.ReadStructure(body, name, errorKey);
        return value.HasValue ? new Optional<string?>(value.Value?.GetRawText()) : default;
    }

    private static WorkflowNodeFields ReadNode(JsonFieldReader reader, JsonElement body, string prefix)
    {
        var config = reader.ReadStructure(body, "config", prefix + "config");

        // The designer of the application keeps the approval settings inside "config": they apply when not sent on their own.
        var settings = config.Value is { ValueKind: JsonValueKind.Object } value ? value : default;
        Optional<string?> Text(string name)
        {
            var direct = reader.ReadString(body, name, prefix + name);
            return direct.HasValue || settings.ValueKind != JsonValueKind.Object ? direct : reader.ReadString(settings, name, prefix + "config." + name);
        }

        var timeout = reader.ReadInt(body, "timeout_hours", prefix + "timeout_hours");
        if (!timeout.HasValue && settings.ValueKind == JsonValueKind.Object)
        {
            timeout = reader.ReadInt(settings, "timeout_hours", prefix + "config.timeout_hours");
        }

        var escalation = reader.ReadGuid(body, "escalation_rule_id", prefix + "escalation_rule_id");
        if (!escalation.HasValue && settings.ValueKind == JsonValueKind.Object)
        {
            escalation = reader.ReadGuid(settings, "escalation_rule_id", prefix + "config.escalation_rule_id");
        }

        var calendar = reader.ReadGuid(body, "business_calendar_id", prefix + "business_calendar_id");
        if (!calendar.HasValue && settings.ValueKind == JsonValueKind.Object)
        {
            calendar = reader.ReadGuid(settings, "business_calendar_id", prefix + "config.business_calendar_id");
        }

        return new WorkflowNodeFields
        {
            NodeKey = reader.ReadString(body, "node_key", prefix + "node_key"),
            Name = reader.ReadString(body, "name", prefix + "name"),
            NodeType = reader.ReadString(body, "node_type", prefix + "node_type"),
            ApprovalType = Text("approval_type"),
            AssigneeType = Text("assignee_type"),
            AssigneeId = Text("assignee_id"),
            TimeoutHours = timeout,
            EscalationRuleId = escalation,
            BusinessCalendarId = calendar,
            UiMetadataJson = Json(reader, body, "ui_metadata", prefix + "ui_metadata"),
            ConfigJson = config.HasValue ? new Optional<string?>(config.Value?.GetRawText()) : default,
            PositionX = reader.ReadInt(body, "position_x", prefix + "position_x"),
            PositionY = reader.ReadInt(body, "position_y", prefix + "position_y"),
        };
    }

    private static WorkflowTransitionFields ReadTransition(JsonFieldReader reader, JsonElement body, string prefix) => new()
    {
        ActionTrigger = reader.ReadString(body, "action_trigger", prefix + "action_trigger"),
        Priority = reader.ReadInt(body, "priority", prefix + "priority"),
        ConditionRulesJson = Json(reader, body, "condition_rules", prefix + "condition_rules"),
        ConditionExpression = reader.ReadString(body, "condition_expression", prefix + "condition_expression"),
        Label = reader.ReadString(body, "label", prefix + "label"),
    };

    private static WorkflowInlineTransition ReadInline(JsonFieldReader reader, JsonElement body, string prefix)
    {
        var fields = ReadTransition(reader, body, prefix);
        return new WorkflowInlineTransition
        {
            From = reader.ReadString(body, "from", prefix + "from").Value,
            To = reader.ReadString(body, "to", prefix + "to").Value,
            ActionTrigger = fields.ActionTrigger,
            Priority = fields.Priority,
            ConditionRulesJson = fields.ConditionRulesJson,
            ConditionExpression = fields.ConditionExpression,
            Label = fields.Label,
        };
    }
}
