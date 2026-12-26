// <copyright file="WorkflowGraphValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Conditions;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>
/// Checks that a definition can run before it is published: one start node leaving through a "start" transition, at least one
/// end node without exits, approval nodes with an assignee and an "approved" exit, every node reachable, parallel splits
/// meeting in one join, and no cycle outside the "rejected" and "timeout" paths.
/// </summary>
public static class WorkflowGraphValidator
{
    /// <summary>Lists the problems of a graph.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <param name="transitions">The transitions.</param>
    /// <returns>The problems; empty when the graph is valid.</returns>
    public static IReadOnlyList<string> Problems(IReadOnlyList<WorkflowNode> nodes, IReadOnlyList<WorkflowTransition> transitions)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(transitions);
        var byId = nodes.ToDictionary(n => n.Id);
        var outgoing = transitions.ToLookup(t => t.FromNodeId);
        var problems = new List<string>();
        var starts = nodes.Where(n => Is(n, WorkflowNodeTypes.Start)).ToList();
        var ends = nodes.Where(n => Is(n, WorkflowNodeTypes.End)).ToList();

        if (starts.Count != 1)
        {
            problems.Add("The definition needs exactly one start node.");
        }

        if (ends.Count == 0)
        {
            problems.Add("The definition needs at least one end node.");
        }

        problems.AddRange(transitions
            .Where(t => !byId.ContainsKey(t.FromNodeId) || !byId.ContainsKey(t.ToNodeId))
            .Select(t => $"Transition {t.Id} joins a node of another definition."));
        problems.AddRange(transitions
            .Where(t => !string.IsNullOrWhiteSpace(t.ConditionExpression) && string.Equals(t.ConditionRulesJson, "[]", StringComparison.Ordinal))
            .Select(t => $"Transition {t.Id} has a condition expression, which is never evaluated: express it as condition rules."));

        problems.AddRange(transitions
            .Where(t => !WorkflowConditions.IsSupported(WorkflowJson.Element(t.ConditionRulesJson)))
            .Select(t => $"Transition {t.Id} has condition rules that are not a list of field, operator and value."));

        foreach (var node in nodes)
        {
            CheckExits(node, [.. outgoing[node.Id]], problems);
        }

        var incoming = transitions.ToLookup(t => t.ToNodeId);
        foreach (var node in nodes)
        {
            if (Is(node, WorkflowNodeTypes.ParallelSplit))
            {
                CheckSplit(node, [.. outgoing[node.Id]], byId, outgoing, problems);
            }

            if (Is(node, WorkflowNodeTypes.ParallelJoin) && !incoming[node.Id].Skip(1).Any())
            {
                problems.Add($"The parallel join [{node.NodeKey}] needs at least two incoming branches.");
            }
        }

        if (HasCycle(nodes, transitions))
        {
            problems.Add("The graph contains a cycle.");
        }

        if (starts.Count == 1)
        {
            var reached = ReachableFrom(starts[0].Id, outgoing);
            problems.AddRange(nodes.Where(n => !reached.Contains(n.Id)).Select(n => $"The node [{n.NodeKey}] cannot be reached from the start node."));
            if (ends.Count > 0 && !ends.Exists(e => reached.Contains(e.Id)))
            {
                problems.Add("No end node can be reached from the start node.");
            }
        }

        return [.. problems.Distinct(StringComparer.Ordinal)];
    }

    private static bool Is(WorkflowNode node, string type) => string.Equals(node.NodeType, type, StringComparison.Ordinal);

    private static bool IsOneOf(string? value, params string[] candidates) => candidates.Contains(value, StringComparer.Ordinal);

    private static bool Leaves(IReadOnlyList<WorkflowTransition> exits, string trigger) =>
        exits.Any(t => IsOutcome(t, trigger));

    private static bool IsOutcome(WorkflowTransition transition, string trigger) =>
        string.Equals(transition.ActionTrigger, trigger, StringComparison.Ordinal)
        || string.Equals(transition.ActionTrigger, WorkflowActionTriggers.Any, StringComparison.Ordinal);

    private static void CheckExits(WorkflowNode node, IReadOnlyList<WorkflowTransition> exits, List<string> problems)
    {
        if (Is(node, WorkflowNodeTypes.Start) && !Leaves(exits, WorkflowActionTriggers.Start))
        {
            problems.Add($"The start node [{node.NodeKey}] needs a \"start\" transition.");
        }

        if (Is(node, WorkflowNodeTypes.Approval))
        {
            CheckAssignee(node, problems);
            if (!Leaves(exits, WorkflowActionTriggers.Approved))
            {
                problems.Add($"The approval node [{node.NodeKey}] needs an \"approved\" transition.");
            }
        }

        if (Is(node, WorkflowNodeTypes.End) && exits.Count > 0)
        {
            problems.Add($"The end node [{node.NodeKey}] cannot have outgoing transitions.");
        }
    }

    private static void CheckAssignee(WorkflowNode node, List<string> problems)
    {
        var resolvedByEngine = IsOneOf(
            node.AssigneeType,
            WorkflowAssigneeTypes.ReportingManager,
            WorkflowAssigneeTypes.MatrixLookup,
            WorkflowAssigneeTypes.MatrixSequential);
        if (string.IsNullOrEmpty(node.AssigneeType) || (string.IsNullOrEmpty(node.AssigneeId) && !resolvedByEngine))
        {
            problems.Add($"The approval node [{node.NodeKey}] needs an assignee.");
        }

        if (IsOneOf(node.AssigneeType, WorkflowAssigneeTypes.UserList, WorkflowAssigneeTypes.UserListSequential)
            && WorkflowUserList.Parse(node.AssigneeId).Count == 0)
        {
            problems.Add($"The approval node [{node.NodeKey}] needs at least one valid user id in its list.");
        }
    }

    private static void CheckSplit(
        WorkflowNode split,
        IReadOnlyList<WorkflowTransition> branches,
        Dictionary<Guid, WorkflowNode> byId,
        ILookup<Guid, WorkflowTransition> outgoing,
        List<string> problems)
    {
        if (branches.Count < 2)
        {
            problems.Add($"The parallel split [{split.NodeKey}] needs at least two branches.");
        }

        var joins = new HashSet<Guid>();
        foreach (var branch in branches)
        {
            if (!byId.TryGetValue(branch.ToNodeId, out var target) || !Is(target, WorkflowNodeTypes.Approval))
            {
                problems.Add($"Every branch of the parallel split [{split.NodeKey}] must lead to an approval node.");
                continue;
            }

            var exit = outgoing[target.Id].FirstOrDefault(t => IsOutcome(t, WorkflowActionTriggers.Approved));
            _ = joins.Add(exit?.ToNodeId ?? Guid.Empty);
        }

        if (joins.Count > 0
            && (joins.Count != 1 || !byId.TryGetValue(joins.First(), out var join) || !Is(join, WorkflowNodeTypes.ParallelJoin)))
        {
            problems.Add($"The branches of the parallel split [{split.NodeKey}] must meet in one parallel join.");
        }
    }

    private static bool HasCycle(IReadOnlyList<WorkflowNode> nodes, IReadOnlyList<WorkflowTransition> transitions)
    {
        var edges = transitions
            .Where(t => !IsOneOf(t.ActionTrigger, WorkflowActionTriggers.Rejected, WorkflowActionTriggers.Timeout))
            .ToLookup(t => t.FromNodeId, t => t.ToNodeId);

        var path = new HashSet<Guid>();
        var explored = new HashSet<Guid>();
        return nodes.Any(n => Visit(n.Id));

        bool Visit(Guid id)
        {
            if (explored.Contains(id))
            {
                return false;
            }

            // Meeting a node of the current path again closes a cycle.
            if (!path.Add(id) || edges[id].Any(Visit))
            {
                return true;
            }

            _ = path.Remove(id);
            _ = explored.Add(id);
            return false;
        }
    }

    private static HashSet<Guid> ReachableFrom(Guid start, ILookup<Guid, WorkflowTransition> outgoing)
    {
        var reached = new HashSet<Guid> { start };
        var queue = new Queue<Guid>([start]);
        while (queue.TryDequeue(out var current))
        {
            foreach (var transition in outgoing[current])
            {
                if (reached.Add(transition.ToNodeId))
                {
                    queue.Enqueue(transition.ToNodeId);
                }
            }
        }

        return reached;
    }
}
