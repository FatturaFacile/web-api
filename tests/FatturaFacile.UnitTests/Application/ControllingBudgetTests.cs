// <copyright file="ControllingBudgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Controlling.Variance;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The arithmetic of the budgets and of the variance analysis.</summary>
public sealed class ControllingBudgetTests
{
    [Fact]
    public void Lines_KeepTheirTotals_AndTakeTwelveMonths()
    {
        var line = new ControllingBudgetLine();
        line.SetMonths([.. Enumerable.Range(1, 12).Select(m => (decimal)m)]);

        Assert.Equal((1m, 12m, 78m, 78m), (line.Month01, line.Month12, line.AnnualTotal, line.TargetAmount));
        Assert.Equal(78m, line.GetMonths().Sum());
        Assert.Throws<ArgumentException>(() => line.SetMonths([1m]));
    }

    [Fact]
    public void Distribute_FollowsTheWeights_AndFallsBackToEqualMonths()
    {
        var weighted = BudgetMath.Distribute(100m, [1m, 3m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m]);
        var equal = BudgetMath.Distribute(100m, []);

        Assert.Equal((25m, 75m), (weighted[0], weighted[1]));
        Assert.Equal(100m, equal.Sum());
        Assert.Equal(8.3333m, equal[1]);
        Assert.Equal(1.1m, BudgetMath.Factor(10m));
    }

    [Fact]
    public void Assign_GivesEachPostingToTheMostDetailedLine()
    {
        var center = Guid.NewGuid();
        ControllingBudgetLine general = new() { NatureType = "opex" };
        ControllingBudgetLine detailed = new() { NatureType = "opex", CostCenterId = center };
        ControllingLedgerEntry[] entries =
        [
            new() { NatureType = "opex", CostCenterId = center, Amount = 10m },
            new() { NatureType = "opex", Amount = 5m },
            new() { NatureType = "revenue", Amount = 7m },
        ];

        var assigned = BudgetMath.Assign([general, detailed], entries);

        Assert.Equal(10m, assigned[detailed.Id].Sum(e => e.Amount));
        Assert.Equal(5m, assigned[general.Id].Sum(e => e.Amount));
    }

    [Theory]
    [InlineData("run_rate", 30)]
    [InlineData("budget", 1)]
    public void Forecast_KeepsTheClosedMonths_AndProjectsTheOpenOnes(string method, int projected)
    {
        var line = new ControllingBudgetLine { NatureType = "opex", TargetQuantity = 12m };
        line.SetMonths([.. Enumerable.Repeat(1m, 12)]);
        ControllingLedgerEntry[] actuals = [.. Enumerable.Range(1, 4).Select(m => new ControllingLedgerEntry { FiscalMonth = m, Amount = m * 10m, Quantity = 2m })];

        var (months, quantity) = BudgetMath.Forecast(line, actuals, 4, method, new Dictionary<int, decimal> { [12] = 99m });

        Assert.Equal((10m, 40m, projected, 99m), (months[0], months[3], months[4], months[11]));
        Assert.Equal(string.Equals(method, "budget", StringComparison.Ordinal) ? 15m : 22m, quantity);
        Assert.Throws<ArgumentOutOfRangeException>(() => BudgetMath.Forecast(line, actuals, 0, method, overrides: null));
    }

    [Fact]
    public void Bridge_WalksFromBudgetToActual()
    {
        var budget = VarianceCalculator.Figures([("revenue", 1000m, 3m), ("direct_material", 400m, 0m), ("opex", 100m, 0m)]);
        var actual = VarianceCalculator.Figures([("revenue", 1300m, 7m), ("direct_labor", 500m, 0m), ("fixed_overhead", 90m, 0m)]);

        var (steps, _) = VarianceCalculator.Bridge(budget, actual);
        var (flat, residual) = VarianceCalculator.Bridge(VarianceCalculator.Figures([]), actual);

        Assert.Equal(["budget_margin", "volume", "price_mix", "direct_cogs", "overhead_opex", "actual_margin"], steps.Select(s => s.Key));
        Assert.Equal(steps[^1].Value, steps.Take(5).Sum(s => s.Value));
        Assert.Equal(flat[^1].Value, flat.Take(5).Sum(s => s.Value));
        Assert.Equal(0m, residual);
    }

    [Fact]
    public void Groups_SeparateRevenueFromCost_AndAdd()
    {
        var first = VarianceCalculator.Group([("a", "revenue", 10m), ("a", "opex", 4m)]);
        var second = VarianceCalculator.Group([("b", "opex", 1m)]);

        var sum = VarianceCalculator.Add(first, second);

        Assert.Equal(new VarianceFigureDto(10m, 4m, 6m), sum["a"]);
        Assert.Equal(new VarianceFigureDto(0m, 1m, -1m), sum["b"]);
    }

    [Fact]
    public void Active_PrefersTheStatus_ThenTheVersion()
    {
        ControllingBudgetPlan draft = new() { Status = "draft", VersionNumber = 9 };
        ControllingBudgetPlan approved = new() { Status = "approved", VersionNumber = 1 };
        ControllingBudgetPlan newer = new() { Status = "approved", VersionNumber = 2 };

        Assert.Same(newer, PlanBaselineReader.Active([draft, approved, newer]));
        Assert.Null(PlanBaselineReader.Active([]));
    }
}
