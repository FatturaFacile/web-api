// <copyright file="PflRollup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Numbers the WBS and rolls the values up to parents and project.</summary>
public static class PflRollup
{
    /// <summary>Recomputes codes and totals.</summary>
    /// <param name="project">The project.</param>
    /// <param name="nodes">All nodes of the project.</param>
    public static void Recalculate(PflProject project, IReadOnlyList<PflWbsNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(nodes);
        var children = nodes.OrderBy(n => n.SortOrder).ThenBy(n => n.CreatedAt).ThenBy(n => n.Id).ToLookup(n => n.ParentNodeId);
        Number(children, parentId: null, string.Empty);
        List<PflWbsNode> roots = [.. children[null]];
        foreach (var root in roots)
        {
            Roll(children, root);
        }

        project.PlannedHours = roots.Sum(n => n.PlannedHours);
        project.ActualHours = roots.Sum(n => n.ActualHours);
        project.PlannedCost = roots.Sum(n => n.PlannedCost);
        project.ActualCost = roots.Sum(n => n.ActualCost);
        project.PlannedRevenue = roots.Sum(n => n.PlannedRevenue);
        project.PercentComplete = Progress(roots);
    }

    private static void Number(ILookup<Guid?, PflWbsNode> children, Guid? parentId, string prefix)
    {
        var index = 0;
        foreach (var child in children[parentId])
        {
            index++;
            child.WbsCode = prefix.Length == 0
                ? string.Create(CultureInfo.InvariantCulture, $"{index}")
                : string.Create(CultureInfo.InvariantCulture, $"{prefix}.{index}");
            Number(children, child.Id, child.WbsCode);
        }
    }

    private static decimal Progress(List<PflWbsNode> nodes)
    {
        if (nodes.Count == 0)
        {
            return 0m;
        }

        var hours = nodes.Sum(n => n.PlannedHours);
        var value = hours > 0m ? nodes.Sum(n => n.PlannedHours * n.PercentComplete) / hours : nodes.Average(n => n.PercentComplete);
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    private static void Roll(ILookup<Guid?, PflWbsNode> children, PflWbsNode node)
    {
        List<PflWbsNode> own = [.. children[node.Id]];
        if (own.Count == 0)
        {
            return;
        }

        foreach (var child in own)
        {
            Roll(children, child);
        }

        node.PlannedHours = own.Sum(n => n.PlannedHours);
        node.ActualHours = own.Sum(n => n.ActualHours);
        node.PlannedCost = own.Sum(n => n.PlannedCost);
        node.ActualCost = own.Sum(n => n.ActualCost);
        node.PlannedRevenue = own.Sum(n => n.PlannedRevenue);
        node.PercentComplete = Progress(own);
        node.StartDate = own.Min(n => n.StartDate) ?? node.StartDate;
        node.EndDate = own.Max(n => n.EndDate) ?? node.EndDate;
    }
}
