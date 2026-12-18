// <copyright file="EarnedValueTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Earned value figures, completion ratios and health.</summary>
public sealed class EarnedValueTests
{
    private static readonly DateOnly Today = new(2026, 1, 15);

    /// <summary>The PMI figures of a project over cost and behind schedule.</summary>
    [Fact]
    public void Compute_OverCost_ForecastsTheOverrun()
    {
        var figures = EarnedValue.Compute(1000m, 0.5m, 0.4m, 600m);

        Assert.Equal(50m, figures.PercentComplete);
        Assert.Equal(40m, figures.PlannedPercentComplete);
        Assert.Equal(400m, figures.PlannedValue);
        Assert.Equal(500m, figures.EarnedValue);
        Assert.Equal(-100m, figures.CostVariance);
        Assert.Equal(100m, figures.ScheduleVariance);
        Assert.Equal(0.8333m, figures.CostPerformanceIndex);
        Assert.Equal(1.25m, figures.SchedulePerformanceIndex);
        Assert.Equal(1200m, figures.EstimateAtCompletion);
        Assert.Equal(600m, figures.EstimateToComplete);
        Assert.Equal(-200m, figures.VarianceAtCompletion);
        Assert.Equal("red", figures.Health);
    }

    /// <summary>Without cost or planned value the indices are undefined and the forecast is the budget.</summary>
    [Fact]
    public void Compute_NothingSpent_LeavesIndicesUndefined()
    {
        var figures = EarnedValue.Compute(1000m, 0m, 0m, 0m);

        Assert.Null(figures.CostPerformanceIndex);
        Assert.Null(figures.SchedulePerformanceIndex);
        Assert.Equal(1000m, figures.EstimateAtCompletion);
        Assert.Equal(1000m, figures.EstimateToComplete);
        Assert.Equal(0m, figures.VarianceAtCompletion);
        Assert.Equal("green", figures.Health);
    }

    /// <summary>Cost without any earned value forecasts the larger of the budget and the cost, and never a negative remainder.</summary>
    [Fact]
    public void Compute_CostWithoutProgress_ForecastsTheLargerFigure()
    {
        var overspent = EarnedValue.Compute(100m, 0m, 0.5m, 150m);
        var within = EarnedValue.Compute(100m, 0m, 0.5m, 40m);

        Assert.Equal(150m, overspent.EstimateAtCompletion);
        Assert.Equal(0m, overspent.EstimateToComplete);
        Assert.Equal(100m, within.EstimateAtCompletion);
        Assert.Equal(60m, within.EstimateToComplete);
    }

    /// <summary>Health is red below 0.85, yellow below 0.95 and green otherwise, on either index.</summary>
    [Fact]
    public void Health_Thresholds()
    {
        Assert.Equal("red", EarnedValue.Health(0.84m, 1m));
        Assert.Equal("red", EarnedValue.Health(1m, 0.5m));
        Assert.Equal("yellow", EarnedValue.Health(0.9m, 1m));
        Assert.Equal("yellow", EarnedValue.Health(null, 0.94m));
        Assert.Equal("green", EarnedValue.Health(0.95m, 1.2m));
        Assert.Equal("green", EarnedValue.Health(null, null));
    }

    /// <summary>The summary keeps an index with two decimals, capped, and 1.00 when undefined.</summary>
    [Fact]
    public void ForSummary_FitsTheColumn()
    {
        Assert.Equal(1m, EarnedValue.ForSummary(null));
        Assert.Equal(0.83m, EarnedValue.ForSummary(0.8333m));
        Assert.Equal(999.99m, EarnedValue.ForSummary(5000m));
    }

    /// <summary>The elapsed share counts both ends of the period.</summary>
    [Fact]
    public void ElapsedRatio_BeforeDuringAfter()
    {
        var start = new DateOnly(2026, 1, 1);
        var end = new DateOnly(2026, 1, 10);

        Assert.Equal(0m, EarnedValue.ElapsedRatio(start, end, new DateOnly(2025, 12, 31)));
        Assert.Equal(0.5m, EarnedValue.ElapsedRatio(start, end, new DateOnly(2026, 1, 5)));
        Assert.Equal(1m, EarnedValue.ElapsedRatio(start, end, end));
        Assert.Equal(1m, EarnedValue.ElapsedRatio(start, end, end.AddDays(5)));
    }

    /// <summary>Without estimated tasks the project progress and dates are used.</summary>
    [Fact]
    public void Ratios_WithoutTasks_UseTheProject()
    {
        var project = new PrjProject { ProgressPercentage = 25m, PlannedStartDate = new DateOnly(2026, 1, 1), PlannedEndDate = new DateOnly(2026, 1, 30) };

        var (actual, planned) = EarnedValue.Ratios(project, [new PrjTask { EstimatedHours = 0m }], Today);

        Assert.Equal(0.25m, actual);
        Assert.Equal(0.5m, planned);
    }

    /// <summary>With estimated tasks the progress is weighted by the estimated hours and the plan follows the baseline dates.</summary>
    [Fact]
    public void Ratios_WithTasks_AreWeightedByHours()
    {
        var project = new PrjProject { ProgressPercentage = 99m };
        PrjTask[] tasks =
        [
            new()
            {
                EstimatedHours = 30m,
                ProgressPercentage = 100m,
                PlannedStartDate = new DateOnly(2026, 1, 1),
                PlannedEndDate = new DateOnly(2026, 1, 10),
            },
            new()
            {
                EstimatedHours = 10m,
                ProgressPercentage = 0m,
                PlannedStartDate = new DateOnly(2026, 1, 1),
                PlannedEndDate = new DateOnly(2026, 1, 20),
                BaselineStartDate = new DateOnly(2026, 1, 11),
                BaselineEndDate = new DateOnly(2026, 1, 20),
            },
        ];

        var (actual, planned) = EarnedValue.Ratios(project, tasks, Today);

        Assert.Equal(0.75m, actual);
        Assert.Equal(((30m * 1m) + (10m * 0.5m)) / 40m, planned);
    }
}
