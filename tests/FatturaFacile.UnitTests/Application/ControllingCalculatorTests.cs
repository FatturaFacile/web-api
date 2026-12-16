// <copyright file="ControllingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.CostCenters;
using FatturaFacile.Application.Controlling.Jobs;
using FatturaFacile.Application.Controlling.Kpis;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The calculations of the controlling module.</summary>
public sealed class ControllingCalculatorTests
{
    [Fact]
    public void JobPnl_SplitsTheCostsAndProjectsTheMargin()
    {
        var job = new ControllingJob { Code = "J", ContractValue = 1000m, EstimatedCostBudget = 100m };

        var result = JobPnlCalculator.Compute(job, [
            new JobPosting("revenue", "manual_analytical", 400m, 0m),
            new JobPosting("direct_material", "manual_analytical", 50m, 0m),
            new JobPosting("direct_labor", "timesheet", 60m, 6m),
            new JobPosting("opex", "manual_analytical", 10m, 0m),
            new JobPosting("fixed_overhead", "overhead_allocation", 30m, 0m),
        ]);

        Assert.Equal((150m, 6m, 0m, 150m, 100m, 850m), (result.ActualCost, result.LaborHours, result.OpenCommitments, result.CostConsumedPercent, result.CompletionPercent, result.ProjectedFinalMargin));
    }

    [Fact]
    public void Kpis_AverageTheBalancesAndWarnOnEmptyDenominators()
    {
        var first = Snapshot(1, 100m, 0m);
        var second = Snapshot(2, 300m, 280m);

        var report = FinancialKpiCalculator.Compute([first, second], 12);
        var empty = FinancialKpiCalculator.Compute([], 12);

        Assert.Equal(20m, report.Current!.Dso);
        Assert.Contains("dso_undefined", report.Previous!.Warnings);
        Assert.NotNull(report.Deltas);
        Assert.Equal(28m, report.CountbackDso);
        Assert.Null(empty.Current);
        Assert.Null(empty.CountbackDso);
    }

    [Fact]
    public void Tree_RollsUpAndDetectsDescendants()
    {
        var root = new ControllingCostCenter { Code = "A" };
        root.EnsureIdentity();
        var child = new ControllingCostCenter { Code = "B", ParentId = root.Id };
        child.EnsureIdentity();

        var tree = CostCenterTree.Build([root, child], new Dictionary<Guid, CostCenterFiguresDto> { [child.Id] = new() { Revenue = 10m, AllocationsIn = 4m } });

        Assert.Equal(6m, Assert.Single(tree).Rollup.NetResult);
        Assert.True(CostCenterTree.IsDescendant([root, child], root.Id, child.Id));
        Assert.False(CostCenterTree.IsDescendant([root, child], child.Id, root.Id));
    }

    private static FinancialSnapshot Snapshot(int month, decimal receivables, decimal sales) => new()
    {
        SnapshotDate = new DateOnly(2027, month, DateTime.DaysInMonth(2027, month)),
        FiscalYear = 2027,
        FiscalMonth = month,
        AccountsReceivableBalance = receivables,
        CreditSalesPeriod = sales,
    };
}
