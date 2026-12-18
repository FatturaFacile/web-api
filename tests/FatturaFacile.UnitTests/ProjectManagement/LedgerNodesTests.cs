// <copyright file="LedgerNodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The spread of the budget over the WBS nodes and the totals of the cost ledger.</summary>
public sealed class LedgerNodesTests
{
    private static readonly DateOnly Day = new(2026, 1, 10);

    /// <summary>Work packages share the budget by their hours and a parent adds up its children.</summary>
    [Fact]
    public void Build_SpreadsTheBudgetByHours_AndAddsUpParents()
    {
        var parent = Guid.NewGuid();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var tasks = new List<PrjTask> { Task(parent, null, 0m, 0m), Task(first, parent, 10m, 100m), Task(second, parent, 30m, 50m, end: "2026-01-20") };
        var totals = LedgerTotals.Of([Line(first, 100m, 0m), Line(second, 40m, 10m), Line(parent, 5m, 0m), Line(null, 20m, 7m)]);

        var nodes = LedgerNodes.Build(tasks, 400m, Day, totals);

        var a = nodes.Single(n => n.Id == first);
        var b = nodes.Single(n => n.Id == second);
        var root = nodes.Single(n => n.Id == parent);
        Assert.True(a.IsLeaf);
        Assert.False(root.IsLeaf);
        Assert.Equal(100m, a.Bac);
        Assert.Equal(300m, b.Bac);
        Assert.Equal(100m, a.Ev);
        Assert.Equal(150m, b.Ev);
        Assert.Equal(100m, a.Pv);
        Assert.Equal(150m, b.Pv);
        Assert.Equal(400m, root.Bac);
        Assert.Equal(250m, root.Ev);
        Assert.Equal(250m, root.Pv);
        Assert.Equal(145m, root.Ac);
        Assert.Equal(10m, root.Committed);
        Assert.Equal(165m, totals.Actual);
        Assert.Equal(17m, totals.Committed);
    }

    /// <summary>Without estimated hours nothing is spread and no node is a work package.</summary>
    [Fact]
    public void Build_WithoutHours_SpreadsNothing()
    {
        var id = Guid.NewGuid();
        var task = Task(id, null, 0m, 80m);

        var nodes = LedgerNodes.Build([task], 500m, Day, LedgerTotals.Of([]));

        Assert.False(nodes[0].IsLeaf);
        Assert.Equal(0m, nodes[0].Bac);
        Assert.Equal(0m, nodes[0].Ev);
    }

    /// <summary>A parent loop does not hang the roll-up.</summary>
    [Fact]
    public void Build_ParentLoop_Terminates()
    {
        var one = Guid.NewGuid();
        var two = Guid.NewGuid();
        var first = Task(one, two, 10m, 0m);
        var second = Task(two, one, 10m, 0m);

        var nodes = LedgerNodes.Build([first, second], 100m, Day, LedgerTotals.Of([]));

        Assert.Equal(2, nodes.Count);
    }

    private static PrjTask Task(Guid id, Guid? parent, decimal hours, decimal progress, string start = "2026-01-01", string end = "2026-01-10")
    {
        var task = new PrjTask
        {
            ProjectId = Guid.NewGuid(),
            ParentTaskId = parent,
            TaskNumber = "T",
            Title = "Task " + id.ToString("N")[..4],
            EstimatedHours = hours,
            ProgressPercentage = progress,
            PlannedStartDate = DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture),
            PlannedEndDate = DateOnly.Parse(end, System.Globalization.CultureInfo.InvariantCulture),
        };
        typeof(BaseEnterpriseEntity).GetProperty(nameof(BaseEnterpriseEntity.Id))!.SetValue(task, id);
        return task;
    }

    private static PrjCostLedgerEntry Line(Guid? node, decimal actual, decimal committed) => new()
    {
        WbsNodeId = node,
        BaseCurrencyActualAmount = actual,
        BaseCurrencyCommittedAmount = committed,
    };
}
