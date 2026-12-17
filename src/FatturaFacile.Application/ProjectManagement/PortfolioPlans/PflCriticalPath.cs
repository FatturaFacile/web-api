// <copyright file="PflCriticalPath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The critical path method over the WBS, in whole days from the project start.</summary>
public static class PflCriticalPath
{
    /// <summary>Recomputes early and late dates, floats and the critical flag.</summary>
    /// <param name="nodes">All nodes of the project.</param>
    /// <param name="dependencies">The links; those pointing outside the nodes are ignored.</param>
    public static void Recalculate(IReadOnlyList<PflWbsNode> nodes, IReadOnlyList<PflDependency> dependencies)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(dependencies);
        var byId = nodes.ToDictionary(n => n.Id);
        List<PflDependency> links = [.. dependencies.Where(d => byId.ContainsKey(d.PredecessorNodeId) && byId.ContainsKey(d.SuccessorNodeId))];
        var incoming = links.ToLookup(d => d.SuccessorNodeId);
        var outgoing = links.ToLookup(d => d.PredecessorNodeId);
        var order = Order(nodes, incoming, outgoing);
        foreach (var node in order)
        {
            var duration = Duration(node);
            var earliest = incoming[node.Id].Select(d => EarlyCandidate(d, byId[d.PredecessorNodeId], duration)).Append(0).Max();
            node.EarlyStart = Math.Max(0, earliest);
            node.EarlyFinish = node.EarlyStart + duration;
        }

        var finish = order.Select(n => n.EarlyFinish).DefaultIfEmpty(0).Max();
        for (var index = order.Count - 1; index >= 0; index--)
        {
            var node = order[index];
            var duration = Duration(node);
            node.LateFinish = outgoing[node.Id].Select(d => LateCandidate(d, byId[d.SuccessorNodeId], duration)).Append(finish).Min();
            node.LateStart = node.LateFinish - duration;
        }

        foreach (var node in order)
        {
            var free = outgoing[node.Id].Select(d => Slack(d, node, byId[d.SuccessorNodeId])).DefaultIfEmpty(finish - node.EarlyFinish).Min();
            node.TotalFloatDays = node.LateStart - node.EarlyStart;
            node.FreeFloatDays = Math.Max(0, free);
            node.IsCritical = node.TotalFloatDays <= 0;
        }
    }

    private static int Duration(PflWbsNode node) =>
        string.Equals(node.NodeType, PflVocabulary.Milestone, StringComparison.Ordinal) ? 0 : Math.Max(0, node.DurationDays);

    private static List<PflWbsNode> Order(IReadOnlyList<PflWbsNode> nodes, ILookup<Guid, PflDependency> incoming, ILookup<Guid, PflDependency> outgoing)
    {
        var byId = nodes.ToDictionary(n => n.Id);
        var waiting = nodes.ToDictionary(n => n.Id, n => incoming[n.Id].Count());
        var ready = new Queue<PflWbsNode>(nodes.Where(n => waiting[n.Id] == 0));
        List<PflWbsNode> order = [];
        while (ready.TryDequeue(out var node))
        {
            order.Add(node);
            foreach (var successor in outgoing[node.Id].Select(d => d.SuccessorNodeId))
            {
                if (--waiting[successor] == 0)
                {
                    ready.Enqueue(byId[successor]);
                }
            }
        }

        return order.Count == nodes.Count ? order : throw PflErrors.DependencyCycle();
    }

    private static int EarlyCandidate(PflDependency link, PflWbsNode predecessor, int duration) => link.DependencyType switch
    {
        PflVocabulary.StartToStart => predecessor.EarlyStart + link.LagDays,
        PflVocabulary.FinishToFinish => predecessor.EarlyFinish + link.LagDays - duration,
        PflVocabulary.StartToFinish => predecessor.EarlyStart + link.LagDays - duration,
        _ => predecessor.EarlyFinish + link.LagDays,
    };

    private static int LateCandidate(PflDependency link, PflWbsNode successor, int duration) => link.DependencyType switch
    {
        PflVocabulary.StartToStart => successor.LateStart - link.LagDays + duration,
        PflVocabulary.FinishToFinish => successor.LateFinish - link.LagDays,
        PflVocabulary.StartToFinish => successor.LateFinish - link.LagDays + duration,
        _ => successor.LateStart - link.LagDays,
    };

    private static int Slack(PflDependency link, PflWbsNode node, PflWbsNode successor) => link.DependencyType switch
    {
        PflVocabulary.StartToStart => successor.EarlyStart - (node.EarlyStart + link.LagDays),
        PflVocabulary.FinishToFinish => successor.EarlyFinish - (node.EarlyFinish + link.LagDays),
        PflVocabulary.StartToFinish => successor.EarlyFinish - (node.EarlyStart + link.LagDays),
        _ => successor.EarlyStart - (node.EarlyFinish + link.LagDays),
    };
}
