// <copyright file="BudgetForecastServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetForecastServiceTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task BuildAsync_BudgetMethodKeepsTheBudgetOfTheRemainingPeriods()
    {
        var budget = Seed();

        var report = await _harness.Forecast.BuildAsync(budget, 2, BudgetForecastMethods.Budget, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("60.0000", "100.0000", "160.0000", "120.0000", "40.0000"), (row.ActualToDate, row.ForecastRemaining, row.FullYearForecast, row.AnnualBudget, row.Variance));
        Assert.Equal(12, row.Periods.Count);
        Assert.Equal(("20.0000", "actual"), (row.Periods[0].Amount, row.Periods[0].Basis));
        Assert.Equal(("10.0000", "forecast"), (row.Periods[2].Amount, row.Periods[2].Basis));
        Assert.Equal(("160.0000", "120.0000", "40.0000"), (report.Totals.FullYearForecast, report.Totals.AnnualBudget, report.Totals.Variance));
        Assert.Equal(("60.0000", "100.0000"), (report.Totals.ActualToDate, report.Totals.ForecastRemaining));
        Assert.Equal((budget.Id, "Plan", 1, 2, "budget"), (report.BudgetId, report.Name, report.Version, report.AsOfPeriod, report.Method));
    }

    [Fact]
    public async Task BuildAsync_RunRateRepeatsTheAverageOfThePeriodsThatAreOver()
    {
        var report = await _harness.Forecast.BuildAsync(Seed(), 2, BudgetForecastMethods.RunRate, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("300.0000", "360.0000"), (row.ForecastRemaining, row.FullYearForecast));
        Assert.Equal("run_rate", report.Method);
    }

    [Fact]
    public async Task BuildAsync_RunRateWithoutAPeriodThatIsOverFallsBackToTheBudget()
    {
        var report = await _harness.Forecast.BuildAsync(Seed(), 0, BudgetForecastMethods.RunRate, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("0.0000", "120.0000", "120.0000", "0.0000"), (row.ActualToDate, row.ForecastRemaining, row.FullYearForecast, row.Variance));
    }

    [Fact]
    public async Task BuildAsync_AtTheEndOfTheYearEverythingIsActual()
    {
        var report = await _harness.Forecast.BuildAsync(Seed(), 12, "unknown", CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("60.0000", "0.0000", "budget"), (row.FullYearForecast, row.ForecastRemaining, report.Method));
        Assert.All(row.Periods, p => Assert.Equal("actual", p.Basis));
    }

    [Fact]
    public async Task BuildAsync_AccountsOnlyInTheActualsAreListedAndRevenueIsOnTheCreditSide()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddPosting(_harness.Revenue, 1, 0m, 30m);

        var report = await _harness.Forecast.BuildAsync(budget, 1, method: null, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal(("4000", "30.0000", "0.0000"), (row.AccountCode, row.ActualToDate, row.AnnualBudget));
    }

    [Fact]
    public async Task BuildAsync_WithoutDataReportsNothing()
    {
        var report = await _harness.Forecast.BuildAsync(_harness.AddBudget(), 3, method: null, CancellationToken.None);

        Assert.Empty(report.Rows);
        Assert.Equal("0.0000", report.Totals.FullYearForecast);
    }

    [Fact]
    public async Task BuildAsync_RejectsANullBudget() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Forecast.BuildAsync(null!, 1, method: null, CancellationToken.None));

    private LedgerBudget Seed()
    {
        var budget = _harness.AddBudget();
        for (var period = 1; period <= 12; period++)
        {
            _ = _harness.AddLine(budget, _harness.Expense, period, 10m);
        }

        _ = _harness.AddPosting(_harness.Expense, 1, 20m, 0m);
        _ = _harness.AddPosting(_harness.Expense, 2, 40m, 0m);
        return budget;
    }
}
