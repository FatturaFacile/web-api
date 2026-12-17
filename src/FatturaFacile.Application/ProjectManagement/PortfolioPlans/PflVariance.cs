// <copyright file="PflVariance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The differences between a snapshot and the current nodes.</summary>
public static class PflVariance
{
    /// <summary>Compares every current node; nodes added after the baseline count against zero.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="nodes">The current nodes.</param>
    /// <returns>One row per node.</returns>
    public static IReadOnlyList<PflVarianceRowDto> Rows(PflSnapshot snapshot, IReadOnlyList<PflWbsNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(nodes);
        var frozen = snapshot.Nodes.ToDictionary(n => n.Id);
        return [.. nodes.OrderBy(n => n.SortOrder).ThenBy(n => n.WbsCode, StringComparer.Ordinal).Select(n => Row(n, frozen.GetValueOrDefault(n.Id)))];
    }

    private static PflVarianceRowDto Row(PflWbsNode node, PflSnapshotNode? frozen)
    {
        var hours = frozen?.PlannedHours ?? 0m;
        var cost = frozen?.PlannedCost ?? 0m;
        return new PflVarianceRowDto
        {
            NodeId = node.Id,
            WbsCode = node.WbsCode,
            Title = node.Title,
            BaselineStartDate = frozen?.StartDate,
            BaselineEndDate = frozen?.EndDate,
            CurrentStartDate = node.StartDate,
            CurrentEndDate = node.EndDate,
            ScheduleVarianceDays = frozen?.EndDate is { } before && node.EndDate is { } now ? now.DayNumber - before.DayNumber : 0,
            BaselinePlannedHours = hours,
            CurrentPlannedHours = node.PlannedHours,
            HoursVariance = node.PlannedHours - hours,
            BaselinePlannedCost = cost,
            CurrentPlannedCost = node.PlannedCost,
            CostVariance = node.PlannedCost - cost,
        };
    }
}
