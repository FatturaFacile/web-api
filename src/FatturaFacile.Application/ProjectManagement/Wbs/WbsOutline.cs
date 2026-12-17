// <copyright file="WbsOutline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Read helpers over the flat list of the nodes of one project.</summary>
public static class WbsOutline
{
    /// <summary>Gets the nodes without children, in the order of their WBS codes.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The leaves.</returns>
    public static IReadOnlyList<PrjWbsNode> Leaves(IReadOnlyList<PrjWbsNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var parents = nodes.Where(n => n.ParentNodeId.HasValue).Select(n => n.ParentNodeId!.Value).ToHashSet();
        return [.. nodes.Where(n => !parents.Contains(n.Id)).OrderBy(n => SortKey(n.WbsCode), StringComparer.Ordinal)];
    }

    /// <summary>Gets the latest early finish of the leaves.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The finish, if scheduled.</returns>
    public static DateOnly? Finish(IReadOnlyList<PrjWbsNode> nodes) => Leaves(nodes).Max(n => n.EarlyFinish);

    /// <summary>Gets the critical leaves ordered by early start.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> CriticalPath(IReadOnlyList<PrjWbsNode> nodes) =>
        [.. Leaves(nodes).Where(n => n.IsCritical).OrderBy(n => n.EarlyStart).Select(n => n.Id)];

    /// <summary>Walks the tree depth first following the sibling order.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>Each node with its depth.</returns>
    public static IReadOnlyList<(PrjWbsNode Node, int Depth)> Walk(IReadOnlyList<PrjWbsNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var children = nodes.OrderBy(n => n.SortOrder).ToLookup(n => n.ParentNodeId);
        var ordered = new List<(PrjWbsNode, int)>();
        var pending = new Stack<(PrjWbsNode Node, int Depth)>(children[null].Reverse().Select(n => (n, 0)));
        while (pending.TryPop(out var item))
        {
            ordered.Add(item);
            foreach (var child in children[item.Node.Id].Reverse())
            {
                pending.Push((child, item.Depth + 1));
            }
        }

        return ordered;
    }

    private static string SortKey(string code) => string.Join('.', code.Split('.').Select(part => part.PadLeft(8, '0')));
}
