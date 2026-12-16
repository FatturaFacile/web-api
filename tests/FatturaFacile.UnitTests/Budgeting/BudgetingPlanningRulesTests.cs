// <copyright file="BudgetingPlanningRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Cells;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Revisions;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Budgeting;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Budgeting;

/// <summary>The reforecast, grid and driver rules of the budgets.</summary>
public sealed class BudgetingPlanningRulesTests
{
    [Fact]
    public void Reforecast_KeepRemaining_ScalesTheBaseOfTheOpenPeriods()
    {
        var result = BudgetReforecast.Open(Base(), [2, 3], BudgetReforecastModes.KeepRemaining, 999m, 1.1m);

        Assert.Equal([220m, 330m], result.Values);
    }

    [Fact]
    public void Reforecast_KeepAnnualTarget_SpreadsWhatIsLeftInTheProportionOfTheBase()
    {
        var result = BudgetReforecast.Open(Base(), [2, 3], BudgetReforecastModes.KeepAnnualTarget, 100m, 1m);

        Assert.Equal([200m, 300m], result.Values);
    }

    [Fact]
    public void Reforecast_KeepAnnualTarget_NeverGoesBelowZeroAndSpreadsEvenlyWithoutWeights()
    {
        var overspent = BudgetReforecast.Open(Base(), [2, 3], BudgetReforecastModes.KeepAnnualTarget, 700m, 1m);
        var unweighted = BudgetReforecast.Open(Base(), [4, 5, 6], BudgetReforecastModes.KeepAnnualTarget, 500m, 1m);

        Assert.All(overspent.Values, a => Assert.Equal(0m, a));
        Assert.Equal([33.33m, 33.33m, 33.34m], unweighted.Values);
    }

    [Fact]
    public void Split_GivesTheRemainderToTheLastPart()
    {
        Assert.Equal([33.33m, 33.33m, 33.34m], BudgetGridSlots.Split(100.009m, 3, 2));
        Assert.Equal([5m], BudgetGridSlots.Split(5m, 1, 2));
    }

    [Fact]
    public void Slots_FollowTheGranularity()
    {
        var version = new BudgetVersion { YearStart = new DateOnly(2026, 4, 1) };
        var months = BudgetGridSlots.Of(version);
        version.Granularity = BudgetGranularities.Quarterly;
        var quarters = BudgetGridSlots.Of(version);

        Assert.Equal((12, "2026-04", "2027-03"), (months.Count, months[0].Label, months[11].Label));
        Assert.Equal((4, "Q4", 10, 12), (quarters.Count, quarters[3].Label, quarters[3].FromPeriod, quarters[3].ToPeriod));
        Assert.Equal(-2, BudgetPeriods.MonthsBetween(new DateOnly(2026, 3, 1), new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public void Driver_ApplyKeepsThePercentagesOnlyForThePercentageRule()
    {
        var driver = new BudgetDriver();
        var body = new CreateBudgetDriverCommand
        {
            SpreadMethod = new(BudgetSpreadMethods.Percentage),
            Percentages = new Optional<IReadOnlyList<decimal>?>([100m]),
            Quantity = new(1.23456m),
        };
        BudgetDriverRules.Apply(driver, body);
        var kept = driver.PercentagesJson;
        BudgetDriverRules.Apply(driver, new UpdateBudgetDriverCommand { SpreadMethod = new(BudgetSpreadMethods.Even) });

        Assert.Equal("[100]", kept);
        Assert.Null(driver.PercentagesJson);
        Assert.Equal(1.235m, driver.Quantity);
    }

    [Fact]
    public void Driver_CheckRefusesTooManyOrOutOfRangePercentages()
    {
        var failures = new List<ValidationFailure>();
        var percentages = Enumerable.Repeat(1m, 12).Append(101m).ToArray();

        BudgetDriverRules.Check(failures, new UpdateBudgetDriverCommand { Percentages = new Optional<IReadOnlyList<decimal>?>(percentages) }, creating: false);

        Assert.Equal(["percentages", "percentages.12"], failures.Select(f => f.PropertyName));
    }

    [Theory]
    [InlineData(BudgetVersionStatuses.Draft, false)]
    [InlineData(BudgetVersionStatuses.Submitted, false)]
    [InlineData(BudgetVersionStatuses.Approved, true)]
    [InlineData(BudgetVersionStatuses.Locked, true)]
    public void IsApproved_FollowsTheStatus(string status, bool expected)
        => Assert.Equal(expected, BudgetVersionRules.IsApproved(new BudgetVersion { Status = status }));

    private static Dictionary<int, decimal> Base() => new() { [1] = 100m, [2] = 200m, [3] = 300m };
}
