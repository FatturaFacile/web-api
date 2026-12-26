// <copyright file="WorkflowNodeWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>Writes the fields of a node and checks what needs the database.</summary>
/// <param name="memberships">The members of the companies.</param>
/// <param name="rules">The escalation rules.</param>
/// <param name="tenant">The current company.</param>
/// <param name="calendars">The business calendars.</param>
public sealed class WorkflowNodeWriter(
    IRepository<TenantMembership> memberships,
    IRepository<WorkflowEscalationRule> rules,
    ITenantProvider tenant,
    IRepository<WorkflowBusinessCalendar> calendars)
{
    /// <summary>Applies the fields that were sent.</summary>
    /// <param name="node">The node.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="prefix">The path of the node in the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The escalation rule or an assignee is invalid.</exception>
    public Task ApplyAsync(WorkflowNode node, WorkflowNodeFields fields, string prefix, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(node, fields, prefix, cancellationToken);
    }

    private static string MergeMetadata(string current, WorkflowNodeFields fields)
    {
        if (!fields.UiMetadataJson.HasValue && !fields.PositionX.HasValue && !fields.PositionY.HasValue)
        {
            return current;
        }

        var replacement = fields.UiMetadataJson.HasValue ? fields.UiMetadataJson.Value ?? "{}" : current;
        if (!fields.PositionX.HasValue && !fields.PositionY.HasValue)
        {
            return replacement;
        }

        var metadata = JsonNode.Parse(replacement) as JsonObject ?? [];
        Set(metadata, "position_x", fields.PositionX.Value);
        Set(metadata, "position_y", fields.PositionY.Value);
        return metadata.ToJsonString(JsonSerializerOptions.Default);

        static void Set(JsonObject target, string name, int? value)
        {
            if (value is { } number)
            {
                target[name] = number;
            }
        }
    }

    private async Task ApplyCoreAsync(WorkflowNode node, WorkflowNodeFields fields, string prefix, CancellationToken cancellationToken)
    {
        if (fields.EscalationRuleId.Value is { } ruleId
            && !await rules.AnyAsync(r => r.Id == ruleId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(prefix + "escalation_rule_id", "The selected escalation rule id is invalid.");
        }

        if (fields.BusinessCalendarId.Value is { } calendarId
            && !await calendars.AnyAsync(c => c.Id == calendarId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(prefix + "business_calendar_id", "The selected business calendar id is invalid.");
        }

        node.NodeKey = fields.NodeKey.Value ?? node.NodeKey;
        node.Name = fields.Name.Value ?? node.Name;
        node.NodeType = fields.NodeType.Value ?? node.NodeType;
        node.ApprovalType = fields.ApprovalType.Or(node.ApprovalType);
        node.AssigneeType = fields.AssigneeType.Or(node.AssigneeType);
        node.AssigneeId = fields.AssigneeId.Or(node.AssigneeId);
        node.TimeoutHours = fields.TimeoutHours.Or(node.TimeoutHours);
        node.EscalationRuleId = fields.EscalationRuleId.Or(node.EscalationRuleId);
        node.BusinessCalendarId = fields.BusinessCalendarId.Or(node.BusinessCalendarId);
        node.UiMetadataJson = MergeMetadata(node.UiMetadataJson, fields);
        if (fields.ConfigJson.HasValue)
        {
            node.ConfigJson = fields.ConfigJson.Value ?? "{}";
        }

        if (fields.AssigneeType.HasValue || fields.AssigneeId.HasValue)
        {
            await CheckAssigneesAsync(node, prefix, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CheckAssigneesAsync(WorkflowNode node, string prefix, CancellationToken cancellationToken)
    {
        if (node.AssigneeType is not (WorkflowAssigneeTypes.DirectUser or WorkflowAssigneeTypes.UserList or WorkflowAssigneeTypes.UserListSequential)
            || string.IsNullOrEmpty(node.AssigneeId))
        {
            return;
        }

        var field = prefix + "assignee_id";
        var values = node.AssigneeId.Split(',', StringSplitOptions.TrimEntries);
        if (string.Equals(node.AssigneeType, WorkflowAssigneeTypes.DirectUser, StringComparison.Ordinal) && values.Length != 1)
        {
            throw RequestValidationException.ForField(field, "A direct user node takes exactly one user id.");
        }

        var tenantId = tenant.TenantId;
        foreach (var value in values)
        {
            var userId = Guid.TryParse(value, out var parsed) ? parsed : Guid.Empty;
            if (userId == Guid.Empty
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
            {
                throw RequestValidationException.ForField(field, $"User [{value}] is not a member of this company.");
            }
        }
    }
}
