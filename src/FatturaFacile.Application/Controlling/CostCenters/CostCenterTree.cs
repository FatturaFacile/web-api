// <copyright file="CostCenterTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>The tree of the cost centers: the cycle check of a move and the nested report with the rolled up figures (Laravel "CostCenterReportService::tree").</summary>
public static class CostCenterTree
{
    private static readonly CostCenterFiguresDto Empty = new();

    /// <summary>Tells whether a cost center is the given ancestor or one of its descendants, walking up from it.</summary>
    /// <param name="centers">All the cost centers.</param>
    /// <param name="ancestorId">The cost center that would become the ancestor.</param>
    /// <param name="candidateId">The cost center that would become its parent.</param>
    /// <returns>True when the candidate is the ancestor itself or lies below it.</returns>
    public static bool IsDescendant(IEnumerable<ControllingCostCenter> centers, Guid ancestorId, Guid candidateId)
    {
        ArgumentNullException.ThrowIfNull(centers);
        var parents = centers.ToDictionary(c => c.Id, c => c.ParentId);
        var seen = new HashSet<Guid>();
        Guid? current = candidateId;
        while (current is { } id && seen.Add(id))
        {
            if (id == ancestorId)
            {
                return true;
            }

            current = parents.GetValueOrDefault(id);
        }

        return false;
    }

    /// <summary>Builds the nested tree, ordered by code, with the own and the rolled up figures of every node.</summary>
    /// <param name="centers">All the cost centers.</param>
    /// <param name="figures">The own figures by cost center; a cost center without postings has none.</param>
    /// <returns>The roots of the tree: the cost centers without a parent, or whose parent does not exist.</returns>
    public static IReadOnlyList<CostCenterTreeNodeDto> Build(IReadOnlyCollection<ControllingCostCenter> centers, IReadOnlyDictionary<Guid, CostCenterFiguresDto> figures)
    {
        ArgumentNullException.ThrowIfNull(centers);
        ArgumentNullException.ThrowIfNull(figures);
        var known = centers.Select(c => c.Id).ToHashSet();
        var children = centers
            .OrderBy(c => c.Code, StringComparer.Ordinal)
            .GroupBy(c => c.ParentId is { } parent && known.Contains(parent) ? parent : Guid.Empty)
            .ToDictionary(g => g.Key, g => g.ToList());
        var visited = new HashSet<Guid>();
        return children.GetValueOrDefault(Guid.Empty, []).ConvertAll(root => Node(root, children, figures, visited));
    }

    private static CostCenterTreeNodeDto Node(ControllingCostCenter center, Dictionary<Guid, List<ControllingCostCenter>> children, IReadOnlyDictionary<Guid, CostCenterFiguresDto> figures, HashSet<Guid> visited)
    {
        _ = visited.Add(center.Id);
        var own = figures.GetValueOrDefault(center.Id) ?? Empty;
        var nodes = children.GetValueOrDefault(center.Id, []).Where(child => !visited.Contains(child.Id)).Select(child => Node(child, children, figures, visited)).ToList();
        var rollup = nodes.Aggregate(own, (sum, node) => sum.Plus(node.Rollup));
        return new CostCenterTreeNodeDto
        {
            Id = center.Id,
            Code = center.Code,
            Name = center.Name,
            CenterType = center.CenterType,
            ParentId = center.ParentId,
            Own = own,
            Rollup = rollup,
            Children = nodes,
        };
    }
}
