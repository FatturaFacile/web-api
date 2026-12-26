// <copyright file="WorkflowTransitionWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>Writes the fields of a transition.</summary>
public static class WorkflowTransitionWriter
{
    /// <summary>Applies the fields that were sent; both ends must be different nodes of the definition.</summary>
    /// <param name="transition">The transition.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="nodes">The nodes of the definition.</param>
    /// <exception cref="Exceptions.RequestValidationException">An end is not a node of the definition, or both are the same.</exception>
    public static void Apply(WorkflowTransition transition, WorkflowTransitionFields fields, IReadOnlyList<WorkflowNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(transition);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(nodes);
        transition.FromNodeId = fields.FromNodeId.Value ?? transition.FromNodeId;
        transition.ToNodeId = fields.ToNodeId.Value ?? transition.ToNodeId;
        var source = nodes.FirstOrDefault(n => n.Id == transition.FromNodeId)
            ?? throw RequestValidationException.ForField("from_node_id", "The selected from node id is invalid.");
        if (nodes.All(n => n.Id != transition.ToNodeId))
        {
            throw RequestValidationException.ForField("to_node_id", "The selected to node id is invalid.");
        }

        if (transition.FromNodeId == transition.ToNodeId)
        {
            throw RequestValidationException.ForField("to_node_id", "The to node id and from node id must be different.");
        }

        // The designer of the application connects two nodes without naming the outcome.
        transition.ActionTrigger = fields.ActionTrigger.Value
            ?? (transition.ActionTrigger.Length == 0 ? DefaultTrigger(source.NodeType) : transition.ActionTrigger);
        transition.Priority = fields.Priority.Value ?? transition.Priority;
        if (fields.ConditionRulesJson.HasValue)
        {
            transition.ConditionRulesJson = fields.ConditionRulesJson.Value ?? "[]";
        }

        transition.ConditionExpression = fields.ConditionExpression.Or(transition.ConditionExpression);
        transition.Label = fields.Label.Or(transition.Label);
    }

    private static string DefaultTrigger(string nodeType) => nodeType switch
    {
        WorkflowNodeTypes.Start => WorkflowActionTriggers.Start,
        WorkflowNodeTypes.Approval => WorkflowActionTriggers.Approved,
        _ => WorkflowActionTriggers.Any,
    };
}
