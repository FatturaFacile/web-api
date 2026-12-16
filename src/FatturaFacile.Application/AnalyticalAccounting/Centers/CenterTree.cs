// <copyright file="CenterTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>The read and write models of the center tree (Laravel "CenterService"): the flat map the rules work on, the paths and the nested, flat and filtered views.</summary>
public static class CenterTree
{
    /// <summary>Builds the map the hierarchy rules work on.</summary>
    /// <param name="centers">The centers.</param>
    /// <returns>The nodes by identifier.</returns>
    public static IReadOnlyDictionary<Guid, HierarchyNode> Map(IEnumerable<AnalyticalCenter> centers)
    {
        ArgumentNullException.ThrowIfNull(centers);
        return centers.ToDictionary(c => c.Id, c => new HierarchyNode(c.ParentId, c.CenterType, c.ValidFrom, c.ValidTo));
    }

    /// <summary>Brings the materialized path and the depth of every center in step with the tree.</summary>
    /// <param name="centers">Every center of the tenant, the changed ones included.</param>
    /// <returns>The centers whose path or depth changed.</returns>
    public static IReadOnlyList<AnalyticalCenter> RefreshPaths(IReadOnlyList<AnalyticalCenter> centers)
    {
        ArgumentNullException.ThrowIfNull(centers);
        var tree = Map(centers);
        var changed = new List<AnalyticalCenter>();
        foreach (var center in centers)
        {
            var path = CenterHierarchy.PathOf(tree, center.Id);
            var depth = CenterHierarchy.DepthOf(tree, center.Id);
            if (!string.Equals(center.Path, path, StringComparison.Ordinal) || center.Depth != depth)
            {
                center.Path = path;
                center.Depth = depth;
                changed.Add(center);
            }
        }

        return changed;
    }

    /// <summary>Orders the centers by code, optionally keeping the active ones only.</summary>
    /// <param name="centers">The centers.</param>
    /// <param name="activeOnly">Whether to keep the active centers only.</param>
    /// <returns>The centers by code.</returns>
    public static IReadOnlyList<AnalyticalCenter> Ordered(IEnumerable<AnalyticalCenter> centers, bool activeOnly)
    {
        ArgumentNullException.ThrowIfNull(centers);
        return [.. centers.Where(c => !activeOnly || c.IsActive).OrderBy(c => c.Code, StringComparer.Ordinal)];
    }

    /// <summary>Builds the nested tree, optionally limited to the subtree of a root.</summary>
    /// <param name="ordered">The centers, ordered by code.</param>
    /// <param name="rootId">The root of the subtree, or null for the whole tree.</param>
    /// <param name="mapper">The mapper.</param>
    /// <returns>The root nodes with their children.</returns>
    public static IReadOnlyList<CenterTreeNodeDto> Nested(IReadOnlyList<AnalyticalCenter> ordered, Guid? rootId, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(ordered);
        ArgumentNullException.ThrowIfNull(mapper);
        var children = ordered.ToLookup(c => c.ParentId);
        CenterTreeNodeDto Node(AnalyticalCenter center) =>
            mapper.Map<CenterTreeNodeDto>(center) with { Children = [.. children[center.Id].Select(Node)] };

        if (rootId is { } id)
        {
            var root = ordered.FirstOrDefault(c => c.Id == id);
            return root is null ? [] : [Node(root)];
        }

        return [.. children[null].Select(Node)];
    }

    /// <summary>Lists the centers depth first, each parent before its children, children by code.</summary>
    /// <param name="ordered">The centers, ordered by code.</param>
    /// <returns>The centers in tree order.</returns>
    public static IReadOnlyList<AnalyticalCenter> DepthFirst(IReadOnlyList<AnalyticalCenter> ordered)
    {
        ArgumentNullException.ThrowIfNull(ordered);
        var children = ordered.ToLookup(c => c.ParentId);
        var result = new List<AnalyticalCenter>();
        void Walk(IEnumerable<AnalyticalCenter> nodes)
        {
            foreach (var node in nodes)
            {
                result.Add(node);
                Walk(children[node.Id]);
            }
        }

        Walk(children[null]);
        return result;
    }
}
