// <copyright file="CenterHierarchy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>
/// The pure rules of the center tree (Laravel "HierarchyValidatorService"): no cycles, a bounded depth, a profit center never under a
/// cost center and a child valid inside the validity of its parent. It works on a flat map, so it needs no database.
/// </summary>
public static class CenterHierarchy
{
    /// <summary>The deepest level a center may sit at, counting the root as level 1.</summary>
    public const int MaxDepth = 10;

    private const string CostCenter = "COST_CENTER";
    private const string ProfitCenter = "PROFIT_CENTER";

    /// <summary>Checks that a center can be created or moved as described.</summary>
    /// <param name="tree">The current centers by identifier.</param>
    /// <param name="id">The center being created or moved (it may be new).</param>
    /// <param name="candidate">How the center is going to be.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule of the tree is broken.</exception>
    public static void AssertValid(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid id, HierarchyNode candidate)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentNullException.ThrowIfNull(candidate);
        if (candidate.ParentId is not { } parentId)
        {
            return;
        }

        if (parentId == id)
        {
            throw AnalyticalErrors.OwnParent();
        }

        if (!tree.TryGetValue(parentId, out var parent))
        {
            throw AnalyticalErrors.ParentMissing();
        }

        if (AncestorIds(tree, parentId).Contains(id))
        {
            throw AnalyticalErrors.Cycle();
        }

        if (DepthOf(tree, parentId) + 1 > MaxDepth)
        {
            throw AnalyticalErrors.TooDeep(MaxDepth);
        }

        if (string.Equals(parent.CenterType, CostCenter, StringComparison.Ordinal) && string.Equals(candidate.CenterType, ProfitCenter, StringComparison.Ordinal))
        {
            throw AnalyticalErrors.ProfitUnderCost();
        }

        if (parent.ValidFrom is { } parentFrom && candidate.ValidFrom is { } from && from < parentFrom)
        {
            throw AnalyticalErrors.ValidBeforeParent();
        }

        if (parent.ValidTo is { } parentTo && (candidate.ValidTo is not { } to || to > parentTo))
        {
            throw AnalyticalErrors.ValidAfterParent();
        }
    }

    /// <summary>Gets the identifiers from the given center up to the root, the center itself included.</summary>
    /// <param name="tree">The centers by identifier.</param>
    /// <param name="id">The center.</param>
    /// <returns>The chain, the center first.</returns>
    public static IReadOnlyList<Guid> AncestorIds(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid id)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var chain = new List<Guid>();
        Guid? current = id;
        while (current is { } step && tree.TryGetValue(step, out var node) && !chain.Contains(step))
        {
            chain.Add(step);
            current = node.ParentId;
        }

        return chain;
    }

    /// <summary>Gets the identifiers of every descendant of a center, the center itself excluded.</summary>
    /// <param name="tree">The centers by identifier.</param>
    /// <param name="id">The center.</param>
    /// <returns>The descendants, breadth first.</returns>
    public static IReadOnlyList<Guid> DescendantIds(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid id)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var children = tree.Where(pair => pair.Value.ParentId is not null)
            .ToLookup(pair => pair.Value.ParentId!.Value, pair => pair.Key);
        var result = new List<Guid>();
        var queue = new Queue<Guid>();
        queue.Enqueue(id);
        while (queue.Count > 0)
        {
            foreach (var child in children[queue.Dequeue()])
            {
                if (!result.Contains(child))
                {
                    result.Add(child);
                    queue.Enqueue(child);
                }
            }
        }

        return result;
    }

    /// <summary>Gets the depth of a center, 0 for a root.</summary>
    /// <param name="tree">The centers by identifier.</param>
    /// <param name="id">The center.</param>
    /// <returns>The depth.</returns>
    public static int DepthOf(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid id) =>
        Math.Max(0, AncestorIds(tree, id).Count - 1);

    /// <summary>Gets the materialized path "/rootId/.../id/" of a center.</summary>
    /// <param name="tree">The centers by identifier.</param>
    /// <param name="id">The center.</param>
    /// <returns>The path.</returns>
    public static string PathOf(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid id) =>
        "/" + string.Join('/', AncestorIds(tree, id).Reverse().Select(i => i.ToString("D", CultureInfo.InvariantCulture))) + "/";
}
