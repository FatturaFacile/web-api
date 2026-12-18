// <copyright file="PflWbsTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Questions about the hierarchy of WBS nodes.</summary>
public static class PflWbsTree
{
    /// <summary>Lists a node and all of its descendants.</summary>
    /// <param name="nodes">All the nodes of the project.</param>
    /// <param name="rootId">The node to start from.</param>
    /// <returns>The identifiers, the start node included.</returns>
    public static IReadOnlySet<Guid> Subtree(IReadOnlyList<PflWbsNode> nodes, Guid rootId)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var children = nodes.ToLookup(n => n.ParentNodeId);
        HashSet<Guid> found = [rootId];
        var waiting = new Queue<Guid>([rootId]);
        while (waiting.TryDequeue(out var current))
        {
            foreach (var id in children[current].Select(n => n.Id))
            {
                if (found.Add(id))
                {
                    waiting.Enqueue(id);
                }
            }
        }

        return found;
    }
}
