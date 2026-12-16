// <copyright file="CostFlowGraph.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>Collects the nodes and flows of a Sankey graph, which has to stay acyclic.</summary>
public sealed class CostFlowGraph
{
    private readonly Dictionary<string, CostFlowNodeDto> _nodes = [with(StringComparer.Ordinal)];
    private readonly Dictionary<(string Source, string Target), decimal> _links = [];

    /// <summary>Adds a node once.</summary>
    /// <param name="id">The node.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="label">The label.</param>
    public void Node(string id, string kind, string label) => _ = _nodes.TryAdd(id, new CostFlowNodeDto(id, kind, label));

    /// <summary>Gets a value indicating whether a node was added.</summary>
    /// <param name="id">The node.</param>
    /// <returns>Whether it exists.</returns>
    public bool Has(string id) => _nodes.ContainsKey(id);

    /// <summary>Adds a positive flow; flows between the same nodes are summed.</summary>
    /// <param name="source">The source.</param>
    /// <param name="target">The target.</param>
    /// <param name="value">The amount.</param>
    public void Link(string source, string target, decimal value)
    {
        if (value > 0m)
        {
            _links[(source, target)] = CostRounding.Amount(_links.GetValueOrDefault((source, target)) + value);
        }
    }

    /// <summary>Builds the graph: the links closing a cycle are dropped, and so are the nodes no link touches.</summary>
    /// <param name="runId">The run.</param>
    /// <returns>The graph.</returns>
    public CostFlowDto Build(Guid runId)
    {
        var used = _links.Keys.SelectMany(k => new[] { k.Source, k.Target }).ToHashSet(StringComparer.Ordinal);
        var back = BackEdges();
        return new CostFlowDto(
            runId,
            [.. _nodes.Values.Where(n => used.Contains(n.Id))],
            [.. _links.Where(l => !back.Contains(l.Key)).Select(l => new CostFlowLinkDto(l.Key.Source, l.Key.Target, l.Value))]);
    }

    private HashSet<(string Source, string Target)> BackEdges()
    {
        var next = _links.Keys.ToLookup(k => k.Source, k => k.Target, StringComparer.Ordinal);
        var open = new HashSet<string>(StringComparer.Ordinal);
        var done = new HashSet<string>(StringComparer.Ordinal);
        var back = new HashSet<(string Source, string Target)>();

        void Visit(string node)
        {
            _ = open.Add(node);
            foreach (var target in next[node])
            {
                if (open.Contains(target))
                {
                    _ = back.Add((node, target));
                }
                else if (!done.Contains(target))
                {
                    Visit(target);
                }
            }

            _ = open.Remove(node);
            _ = done.Add(node);
        }

        foreach (var source in next.Select(g => g.Key).Where(k => !done.Contains(k)))
        {
            Visit(source);
        }

        return back;
    }
}
