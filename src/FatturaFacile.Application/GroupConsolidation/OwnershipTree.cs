// <copyright file="OwnershipTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The ownership structure of one perimeter: effective shares, tree and problems. Every walk stops on a cycle.</summary>
public sealed class OwnershipTree
{
    /// <summary>The longest ownership chain that is accepted without a warning.</summary>
    public const int MaxDepth = 10;

    private readonly IReadOnlyList<OwnershipNode> _nodes;
    private readonly Dictionary<Guid, OwnershipNode> _byId;

    /// <summary>Initializes a new instance of the <see cref="OwnershipTree"/> class.</summary>
    /// <param name="nodes">The nodes of the perimeter.</param>
    public OwnershipTree(IReadOnlyList<OwnershipNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        _nodes = nodes;
        _byId = nodes.ToDictionary(n => n.Id);
    }

    /// <summary>The share the holding has in a node: the product of the direct shares along the chain.</summary>
    /// <param name="nodeId">The node.</param>
    /// <returns>A percentage.</returns>
    public decimal Effective(Guid nodeId)
    {
        var share = Chain(nodeId).Aggregate(100m, (current, node) => current * node.DirectOwnershipPct / 100m);
        return ConsolidationNumbers.Amount(share);
    }

    /// <summary>Tells whether the chain above a node comes back on itself.</summary>
    /// <param name="nodeId">The node.</param>
    /// <returns><see langword="true"/> on a cycle.</returns>
    public bool HasCycle(Guid nodeId)
    {
        var chain = Chain(nodeId);
        return chain.Count > 0 && chain[^1].ParentNodeId is { } parent && chain.Exists(n => n.Id == parent);
    }

    /// <summary>Arranges the views of the nodes as a tree.</summary>
    /// <param name="views">The views of the nodes of this tree.</param>
    /// <returns>The top entities with their subsidiaries.</returns>
    public IReadOnlyList<NodeDto> Build(IReadOnlyList<NodeDto> views)
    {
        ArgumentNullException.ThrowIfNull(views);
        var children = views.Where(v => v.ParentNodeId is { } p && _byId.ContainsKey(p)).ToLookup(v => v.ParentNodeId!.Value);
        var seen = new HashSet<Guid>();
        NodeDto Attach(NodeDto view) => view with { Children = [.. children[view.Id].Where(c => seen.Add(c.Id)).Select(Attach)] };

        var roots = views.Where(v => (v.ParentNodeId is not { } p || !_byId.ContainsKey(p)) && seen.Add(v.Id)).Select(Attach).ToList();

        // The members of a cycle hang from no top entity: they are listed on their own so that they can be repaired.
        roots.AddRange(views.Where(v => seen.Add(v.Id)).Select(Attach).ToList());
        return roots;
    }

    /// <summary>The problems of the structure.</summary>
    /// <returns>The problems; none when the tree is consistent.</returns>
    public IReadOnlyList<TreeIssueDto> Issues()
    {
        List<TreeIssueDto> issues = [];
        var holdings = _nodes.Count(n => n.ParentNodeId is null);
        if (holdings == 0)
        {
            issues.Add(Issue("missing_holding", nodeId: null));
        }
        else if (holdings > 1)
        {
            issues.Add(Issue("multiple_holdings", nodeId: null));
        }

        foreach (var node in _nodes)
        {
            if (node.ParentNodeId is { } parent && !_byId.ContainsKey(parent))
            {
                issues.Add(Issue("orphan_parent", node.Id));
            }

            if (node.DirectOwnershipPct is <= 0m or > 100m)
            {
                issues.Add(Issue("invalid_direct_percentage", node.Id));
            }

            if (HasCycle(node.Id))
            {
                issues.Add(Issue("ownership_cycle", node.Id));
            }
            else if (Chain(node.Id).Count > MaxDepth)
            {
                issues.Add(Issue("ownership_too_deep", node.Id));
            }
        }

        return issues;
    }

    private static TreeIssueDto Issue(string code, Guid? nodeId) => new() { Code = code, NodeId = nodeId };

    private List<OwnershipNode> Chain(Guid nodeId)
    {
        List<OwnershipNode> chain = [];
        var seen = new HashSet<Guid>();
        Guid? next = nodeId;
        while (next is { } id && seen.Add(id) && _byId.TryGetValue(id, out var node))
        {
            chain.Add(node);
            next = node.ParentNodeId;
        }

        return chain;
    }
}
