// <copyright file="BudgetVarianceServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetVarianceServiceTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task BuildAsync_ComparesTheBudgetWithTheNaturalSideOfTheActuals()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddLine(budget, _harness.Revenue, 1, 100m);
        _ = _harness.AddLine(budget, _harness.Revenue, 2, 100m);
        _ = _harness.AddLine(budget, _harness.Expense, 1, 50m);
        _ = _harness.AddPosting(_harness.Revenue, 1, 0m, 150m);
        _ = _harness.AddPosting(_harness.Expense, 1, 80m, 0m);

        var report = await _harness.Variance.BuildAsync(budget, 1, 12, costCenterId: null, CancellationToken.None);

        var revenue = Assert.Single(report.Rows, r => string.Equals(r.AccountCode, "4000", StringComparison.Ordinal));
        Assert.Equal(("200.0000", "150.0000", "-50.0000", "-25.00", false), (revenue.Budget, revenue.Actual, revenue.Variance, revenue.VariancePercent, revenue.Favorable));
        var expense = Assert.Single(report.Rows, r => string.Equals(r.AccountCode, "6000", StringComparison.Ordinal));
        Assert.Equal(("50.0000", "80.0000", "30.0000", "60.00", false), (expense.Budget, expense.Actual, expense.Variance, expense.VariancePercent, expense.Favorable));
        Assert.Equal(["4000", "6000"], report.Rows.Select(r => r.AccountCode));
        Assert.Equal(("250.0000", "230.0000", "-20.0000"), (report.Totals.Budget, report.Totals.Actual, report.Totals.Variance));
        Assert.Equal((budget.Id, "Plan", 1, 1, 12), (report.BudgetId, report.Name, report.Version, report.PeriodFrom, report.PeriodTo));
    }

    [Fact]
    public async Task BuildAsync_AboveBudgetRevenueAndBelowBudgetCostAreFavorable()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddLine(budget, _harness.Revenue, 1, 100m);
        _ = _harness.AddLine(budget, _harness.Expense, 1, 100m);
        _ = _harness.AddPosting(_harness.Revenue, 1, 0m, 120m);
        _ = _harness.AddPosting(_harness.Expense, 1, 90m, 0m);

        var report = await _harness.Variance.BuildAsync(budget, 1, 12, costCenterId: null, CancellationToken.None);

        Assert.All(report.Rows, r => Assert.True(r.Favorable));
    }

    [Fact]
    public async Task BuildAsync_AZeroBudgetHasNoPercentAndAnAccountOnlyInTheActualsIsListed()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddPosting(_harness.Expense, 1, 40m, 0m);

        var report = await _harness.Variance.BuildAsync(budget, 1, 12, costCenterId: null, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("0.0000", "40.0000", "40.0000"), (row.Budget, row.Actual, row.Variance));
        Assert.Null(row.VariancePercent);
    }

    [Fact]
    public async Task BuildAsync_LimitsTheReportToThePeriodRangeAndTheCostCenter()
    {
        var center = Guid.NewGuid();
        var budget = _harness.AddBudget();
        _ = _harness.AddLine(budget, _harness.Expense, 1, 10m, center);
        _ = _harness.AddLine(budget, _harness.Expense, 2, 20m);
        _ = _harness.AddLine(budget, _harness.Expense, 3, 40m, center);
        _ = _harness.AddPosting(_harness.Expense, 3, 7m, 0m, new BudgetHarness.PostingOptions { CostCenterId = center });
        _ = _harness.AddPosting(_harness.Expense, 3, 100m, 0m);
        _ = _harness.AddPosting(_harness.Expense, 5, 100m, 0m, new BudgetHarness.PostingOptions { CostCenterId = center });

        var range = await _harness.Variance.BuildAsync(budget, 2, 3, costCenterId: null, CancellationToken.None);
        var byCenter = await _harness.Variance.BuildAsync(budget, 1, 3, center, CancellationToken.None);

        var rangeRow = Assert.Single(range.Rows);
        Assert.Equal(("60.0000", "107.0000"), (rangeRow.Budget, rangeRow.Actual));
        var centerRow = Assert.Single(byCenter.Rows);
        Assert.Equal(("50.0000", "7.0000"), (centerRow.Budget, centerRow.Actual));
        Assert.Equal(center, byCenter.CostCenterId);
    }

    [Fact]
    public async Task BuildAsync_WithoutDataReportsNothing()
    {
        var report = await _harness.Variance.BuildAsync(_harness.AddBudget(), 1, 12, costCenterId: null, CancellationToken.None);

        Assert.Empty(report.Rows);
        Assert.Equal("0.0000", report.Totals.Budget);
    }

    [Fact]
    public async Task BuildAsync_RejectsANullBudget() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Variance.BuildAsync(null!, 1, 12, costCenterId: null, CancellationToken.None));
}
