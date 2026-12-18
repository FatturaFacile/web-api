// <copyright file="LedgerNodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Spreads the budget at completion of a project over its work packages by their estimated hours: a work package earns its
/// share by its own progress and plans it by its baseline (else planned) dates, and a parent task adds up its children.
/// </summary>
public static class LedgerNodes
{
    /// <summary>Builds the figures of every task.</summary>
    /// <param name="tasks">The tasks of the project, in order.</param>
    /// <param name="budget">The budget at completion.</param>
    /// <param name="date">The day.</param>
    /// <param name="totals">The cost of the ledger.</param>
    /// <returns>The nodes by task, in the order of the tasks.</returns>
    public static IReadOnlyList<LedgerNode> Build(IReadOnlyList<PrjTask> tasks, decimal budget, DateOnly date, LedgerTotals totals)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(totals);
        var parents = tasks.Where(t => t.ParentTaskId is not null).Select(t => t.ParentTaskId!.Value).ToHashSet();
        decimal WeightOf(PrjTask task) => parents.Contains(task.Id) ? 0m : task.EstimatedHours;
        var weights = tasks.Sum(WeightOf);
        var nodes = new List<LedgerNode>(tasks.Count);
        foreach (var task in tasks)
        {
            var isLeaf = !parents.Contains(task.Id);
            var share = weights > 0m ? WeightOf(task) / weights : 0m;
            var taskBac = budget * share;
            var (actual, committed) = totals.Nodes.TryGetValue(task.Id, out var found) ? found : (Actual: 0m, Committed: 0m);
            nodes.Add(new LedgerNode
            {
                Id = task.Id,
                Label = $"{task.WbsCode ?? task.TaskNumber} {task.Title}".Trim(),
                Parent = task.ParentTaskId,
                IsLeaf = isLeaf && WeightOf(task) > 0m,
                Bac = isLeaf ? taskBac : 0m,
                Pv = isLeaf ? taskBac * EarnedValue.ElapsedRatio(task.BaselineStartDate ?? task.PlannedStartDate, task.BaselineEndDate ?? task.PlannedEndDate, date) : 0m,
                Ev = isLeaf ? taskBac * (task.ProgressPercentage / 100m) : 0m,
                Ac = actual,
                Committed = committed,
            });
        }

        AddUp(nodes);
        return nodes;
    }

    private static void AddUp(List<LedgerNode> nodes)
    {
        var byId = nodes.ToDictionary(n => n.Id);
        var parentIds = nodes.Where(n => n.Parent is { } p && byId.ContainsKey(p)).Select(n => n.Parent!.Value).Distinct()
            .OrderByDescending(id => Depth(byId, id))
            .ToList();
        foreach (var id in parentIds)
        {
            var parent = byId[id];
            var children = nodes.Where(n => n.Parent == id).ToList();
            parent.Bac += children.Sum(c => c.Bac);
            parent.Pv += children.Sum(c => c.Pv);
            parent.Ev += children.Sum(c => c.Ev);
            parent.Ac += children.Sum(c => c.Ac);
            parent.Committed += children.Sum(c => c.Committed);
        }
    }

    private static int Depth(Dictionary<Guid, LedgerNode> byId, Guid id)
    {
        var level = 0;
        var seen = new HashSet<Guid>();
        while (byId.TryGetValue(id, out var node) && node.Parent is { } parent && seen.Add(id))
        {
            id = parent;
            level++;
        }

        return level;
    }
}
