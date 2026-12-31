// <copyright file="WorkflowNodeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows;

/// <summary>The field rules of a node.</summary>
public static partial class WorkflowNodeRules
{
    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    /// <summary>Checks the fields of a node.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="node">The fields.</param>
    /// <param name="presence">Whether key, name and type are required.</param>
    /// <param name="prefix">The path of the node in the request.</param>
    /// <param name="strictKey">Whether the key must use only lowercase letters, digits and underscores.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkflowNodeFields node, Presence presence, string prefix, bool strictKey)
    {
        ArgumentNullException.ThrowIfNull(node);
        ContractRules.Text(failures, prefix + "node_key", node.NodeKey, presence, 100);
        if (strictKey && node.NodeKey.Value is { } key && !KeyPattern.IsMatch(key))
        {
            ContractRules.Add(failures, prefix + "node_key", "The node key field format is invalid.");
        }

        ContractRules.Text(failures, prefix + "name", node.Name, presence, 255);
        ContractRules.OneOf(failures, prefix + "node_type", node.NodeType, presence, WorkflowNodeTypes.All);
        ContractRules.OneOf(failures, prefix + "approval_type", node.ApprovalType, Presence.Optional, WorkflowApprovalTypes.All);
        ContractRules.OneOf(failures, prefix + "assignee_type", node.AssigneeType, Presence.Optional, WorkflowAssigneeTypes.All);
        ContractRules.Text(failures, prefix + "assignee_id", node.AssigneeId, Presence.Optional, 255);
        if (node.TimeoutHours.Value is < 1 or > 8760)
        {
            ContractRules.Add(failures, prefix + "timeout_hours", "The timeout hours field must be between 1 and 8760.");
        }

        ContractRules.Text(failures, prefix + "ui_metadata", node.UiMetadataJson, Presence.Optional, WorkflowJson.MaxLength);
        ContractRules.Text(failures, prefix + "config", node.ConfigJson, Presence.Optional, WorkflowJson.MaxLength);
    }
}
