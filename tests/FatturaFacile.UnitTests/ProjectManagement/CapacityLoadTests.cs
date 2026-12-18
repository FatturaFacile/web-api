// <copyright file="CapacityLoadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Resources;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The weekly load of people against their capacity.</summary>
public sealed class CapacityLoadTests
{
    private static readonly DateOnly Monday = new(2026, 1, 5);

    /// <summary>A week has five working days.</summary>
    [Fact]
    public void WorkingDays_SkipTheWeekend()
    {
        var days = CapacityLoad.WorkingDays(Monday, Monday.AddDays(6));

        Assert.Equal(5, days.Count);
        Assert.DoesNotContain(days, d => d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);
        Assert.Empty(CapacityLoad.WorkingDays(Monday.AddDays(5), Monday.AddDays(6)));
    }

    /// <summary>The hours of a task are spread evenly over its working days, by week, inside the window.</summary>
    [Fact]
    public void Spread_DividesTheHoursOverWorkingDaysAndWeeks()
    {
        var load = new Dictionary<DateOnly, decimal>();

        CapacityLoad.Spread(load, 100m, Monday, Monday.AddDays(11), Monday, Monday.AddDays(6));

        Assert.Equal(50m, load[Monday]);
        Assert.Single(load);
    }

    /// <summary>A task over a weekend only adds nothing.</summary>
    [Fact]
    public void Spread_WeekendOnlyTask_AddsNothing()
    {
        var load = new Dictionary<DateOnly, decimal>();

        CapacityLoad.Spread(load, 10m, Monday.AddDays(5), Monday.AddDays(6), Monday, Monday.AddDays(20));

        Assert.Empty(load);
    }

    /// <summary>The weeks flag over-allocation and report the utilisation.</summary>
    [Fact]
    public void Weeks_FlagOverAllocation()
    {
        var load = new Dictionary<DateOnly, decimal> { [Monday] = 50m, [Monday.AddDays(7)] = 20m };

        var weeks = CapacityLoad.Weeks(load, 40m, Monday, Monday.AddDays(20));

        Assert.Equal(["2026-W02", "2026-W03", "2026-W04"], weeks.Select(w => w.Week));
        Assert.True(weeks[0].IsOverAllocated);
        Assert.Equal(125m, weeks[0].UtilisationPercentage);
        Assert.Equal(-10m, weeks[0].AvailableHours);
        Assert.False(weeks[1].IsOverAllocated);
        Assert.Equal(20m, weeks[1].AvailableHours);
        Assert.Equal(0m, weeks[2].AllocatedHours);
    }

    /// <summary>Without capacity the utilisation is unknown and any load is too much.</summary>
    [Fact]
    public void Weeks_ZeroCapacity_HasNoUtilisation()
    {
        var weeks = CapacityLoad.Weeks(new Dictionary<DateOnly, decimal> { [Monday] = 1m }, 0m, Monday, Monday);

        Assert.Null(weeks[0].UtilisationPercentage);
        Assert.True(weeks[0].IsOverAllocated);
    }
}
