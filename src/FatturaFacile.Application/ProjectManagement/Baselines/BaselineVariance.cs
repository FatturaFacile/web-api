// <copyright file="BaselineVariance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Compares the current WBS with a frozen one.</summary>
public static class BaselineVariance
{
    /// <summary>Compares.</summary>
    /// <param name="baseline">The baseline.</param>
    /// <param name="current">The current nodes.</param>
    /// <returns>The variance.</returns>
    public static BaselineVarianceDto Compare(PrjWbsBaseline baseline, IReadOnlyList<PrjWbsNode> current)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        var frozen = BaselineSnapshots.Read(baseline.Snapshot);
        var now = BaselineSnapshots.TakeNodes(current);
        var before = frozen.Nodes.ToDictionary(n => n.Id);
        var kept = now.Select(n => n.Id).ToHashSet();
        var rows = now.Select(n => Row(before.GetValueOrDefault(n.Id), n)).ToList();
        rows.AddRange(frozen.Nodes.Where(n => !kept.Contains(n.Id)).Select(n => Row(n, after: null)));
        var header = new BaselineHeaderDto { Id = baseline.Id, BaselineNumber = baseline.BaselineNumber, Name = baseline.Name, CapturedAt = baseline.CapturedAt };
        return new BaselineVarianceDto(header, rows, Summary(frozen, now));
    }

    private static int? Days(DateOnly? from, DateOnly? to) => from is { } first && to is { } last ? last.DayNumber - first.DayNumber : null;

    private static VarianceNodeDto Row(BaselineNode? before, BaselineNode? after)
    {
        var node = after ?? before!;
        var row = new VarianceNodeDto
        {
            NodeId = node.Id,
            WbsCode = node.WbsCode,
            Title = node.Title,
            NodeType = node.NodeType,
            BaselineStartDate = before?.StartDate,
            BaselineEndDate = before?.EndDate,
            StartDate = after?.StartDate,
            EndDate = after?.EndDate,
            StartVarianceDays = Days(before?.StartDate, after?.StartDate),
            FinishVarianceDays = Days(before?.EndDate, after?.EndDate),
            BaselinePlannedHours = before?.PlannedHours ?? 0m,
            PlannedHours = after?.PlannedHours ?? 0m,
            PlannedHoursVariance = (after?.PlannedHours ?? 0m) - (before?.PlannedHours ?? 0m),
            BaselinePlannedCost = before?.PlannedCost ?? 0m,
            PlannedCost = after?.PlannedCost ?? 0m,
            PlannedCostVariance = (after?.PlannedCost ?? 0m) - (before?.PlannedCost ?? 0m),
            BaselinePlannedRevenue = before?.PlannedRevenue ?? 0m,
            PlannedRevenue = after?.PlannedRevenue ?? 0m,
            PlannedRevenueVariance = (after?.PlannedRevenue ?? 0m) - (before?.PlannedRevenue ?? 0m),
        };
        return row with { Change = Change(before, after, row) };
    }

    private static string Change(BaselineNode? before, BaselineNode? after, VarianceNodeDto row)
    {
        if (before is null)
        {
            return "added";
        }

        if (after is null)
        {
            return "removed";
        }

        var same = row is { StartVarianceDays: null or 0, FinishVarianceDays: null or 0, PlannedHoursVariance: 0m, PlannedCostVariance: 0m, PlannedRevenueVariance: 0m };
        return same ? "unchanged" : "changed";
    }

    private static VarianceSummaryDto Summary(BaselineSnapshot frozen, IReadOnlyList<BaselineNode> now)
    {
        var roots = now.Where(n => n.ParentNodeId is null).ToList();
        var hours = roots.Sum(n => n.PlannedHours);
        var cost = roots.Sum(n => n.PlannedCost);
        var revenue = roots.Sum(n => n.PlannedRevenue);
        var finish = now.Count == 0 ? null : now.Max(n => n.EndDate);
        var before = frozen.Project;
        return new VarianceSummaryDto
        {
            BaselineFinishDate = before.FinishDate,
            FinishDate = finish,
            FinishVarianceDays = Days(before.FinishDate, finish),
            BaselinePlannedHours = before.PlannedHours,
            PlannedHours = hours,
            PlannedHoursVariance = hours - before.PlannedHours,
            BaselinePlannedCost = before.PlannedCost,
            PlannedCost = cost,
            PlannedCostVariance = cost - before.PlannedCost,
            BaselinePlannedRevenue = before.PlannedRevenue,
            PlannedRevenue = revenue,
            PlannedRevenueVariance = revenue - before.PlannedRevenue,
        };
    }
}
