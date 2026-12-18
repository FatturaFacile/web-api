// <copyright file="RpCapacityEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.UnitTests.ResourceCapacity;

/// <summary>The capacity calculator, the load grid and the saturation bands of the resource planning.</summary>
public sealed class RpCapacityEngineTests
{
    private static readonly DateOnly Monday = new(2026, 12, 21);

    /// <summary>The load is the booked share of the net hours; a booking without capacity is capped.</summary>
    [Fact]
    public void LoadPercent_IsTheBookedShare_AndCapped()
    {
        Assert.Equal(0m, RpSaturation.LoadPercent(0m, 0m));
        Assert.Equal(0m, RpSaturation.LoadPercent(40m, 0m));
        Assert.Equal(999m, RpSaturation.LoadPercent(0m, 5m));
        Assert.Equal(50m, RpSaturation.LoadPercent(40m, 20m));
        Assert.Equal(125m, RpSaturation.LoadPercent(40m, 50m));
        Assert.Equal(999m, RpSaturation.LoadPercent(0.01m, 500m));
    }

    /// <summary>The bands are none, green, yellow from 80 % and red above 100 %.</summary>
    [Fact]
    public void Band_FollowsTheThresholds()
    {
        Assert.Equal(RpSaturation.None, RpSaturation.Band(0m, 0m, 0m));
        Assert.Equal(RpSaturation.Green, RpSaturation.Band(40m, 31.99m, 79.98m));
        Assert.Equal(RpSaturation.Yellow, RpSaturation.Band(40m, 32m, 80m));
        Assert.Equal(RpSaturation.Yellow, RpSaturation.Band(40m, 40m, 100m));
        Assert.Equal(RpSaturation.Red, RpSaturation.Band(40m, 40.1m, 100.25m));
        Assert.Equal(RpSaturation.Red, RpSaturation.Band(0m, 4m, 999m));
        Assert.Equal(1.01m, RpSaturation.Round(1.005m));
    }

    /// <summary>The contractual week is spread over the weekdays worked.</summary>
    [Fact]
    public void ContractualHours_AreSpreadOverTheWeekdaysWorked()
    {
        var partTime = Resource(weeklyHours: 24m, weekdays: [1, 2, 3]);

        Assert.Equal(8m, RpCapacityCalculator.ContractualHoursOn(partTime, Monday));
        Assert.Equal(0m, RpCapacityCalculator.ContractualHoursOn(partTime, Monday.AddDays(3)));
        Assert.Equal(0m, RpCapacityCalculator.ContractualHoursOn(Resource(weeklyHours: 0m), Monday));
        Assert.Equal(0m, RpCapacityCalculator.ContractualHoursOn(Resource(weekdays: []), Monday));
        Assert.Equal(7, RpCapacityCalculator.IsoDay(Monday.AddDays(6)));
        Assert.Equal(1, RpCapacityCalculator.IsoDay(Monday));
    }

    /// <summary>A public holiday removes the day from the capacity and from the bookable days.</summary>
    [Fact]
    public void Daily_RemovesPublicHolidays()
    {
        var calculator = new RpCapacityCalculator([]);

        var days = calculator.Daily(Resource(), Monday, Monday.AddDays(6), []);

        Assert.Equal(7, days.Count);
        Assert.Equal(8m, days[Monday].NetHours);
        Assert.Equal(0m, days[new DateOnly(2026, 12, 25)].NetHours);
        Assert.True(days[new DateOnly(2026, 12, 25)].IsFullHoliday);
        Assert.False(days[new DateOnly(2026, 12, 25)].IsBookable);
        Assert.False(days[Monday.AddDays(5)].IsBookable);
        Assert.True(days[Monday].IsBookable);
        Assert.NotNull(calculator.HolidayOn(Resource(), new DateOnly(2026, 12, 25)));
        Assert.Null(calculator.HolidayOn(Resource(), Monday));
    }

    /// <summary>A recorded local holiday of half a day takes half of the hours but keeps the day bookable.</summary>
    [Fact]
    public void Daily_AppliesLocalHalfDayHolidays()
    {
        var local = new RpLocalHoliday { Country = "CH", RegionCode = "TI", Month = 12, Day = 23, Name = "Local feast", DayFraction = 0.5m };
        var calculator = new RpCapacityCalculator([local]);

        var days = calculator.Daily(Resource(), Monday, Monday.AddDays(4), []);

        var day = days[new DateOnly(2026, 12, 23)];
        Assert.Equal(4m, day.HolidayHours);
        Assert.Equal(4m, day.NetHours);
        Assert.True(day.IsBookable);
    }

    /// <summary>Whole-day leave takes the remaining hours; an hourly leave takes its share of the span.</summary>
    [Fact]
    public void Daily_AppliesLeave()
    {
        var calculator = new RpCapacityCalculator([]);
        var whole = new RpLeaveSpan(Monday, Monday.AddDays(1));
        var hourly = new RpLeaveSpan(Monday.AddDays(2), Monday.AddDays(2), 4m);
        var outside = new RpLeaveSpan(Monday.AddDays(-10), Monday.AddDays(-9));
        var empty = new RpLeaveSpan(Monday.AddDays(5), Monday.AddDays(6), 3m);
        var lengthy = new RpLeaveSpan(Monday.AddDays(-1), Monday.AddDays(7), 16m);

        var days = calculator.Daily(Resource(), Monday, Monday.AddDays(6), [whole, hourly, outside, empty]);
        var spread = calculator.Daily(Resource(), Monday, Monday.AddDays(6), [lengthy]);

        Assert.Equal(8m, days[Monday].LeaveHours);
        Assert.Equal(0m, days[Monday].NetHours);
        Assert.True(days[Monday].IsBookable);
        Assert.Equal(4m, days[Monday.AddDays(2)].LeaveHours);
        Assert.Equal(4m, days[Monday.AddDays(2)].NetHours);
        Assert.Equal(0m, days[Monday.AddDays(5)].LeaveHours);
        Assert.True(spread[Monday].LeaveHours > 0m);
        Assert.True(spread[Monday].LeaveHours < 8m);
    }

    /// <summary>The weekly grid sums capacity and bookings, counting bookings only on bookable days.</summary>
    [Fact]
    public void Grid_SumsCapacityAndBookings()
    {
        var calculator = new RpCapacityCalculator([]);
        var resource = Resource();
        var friday = Monday.AddDays(4);
        var committed = new RpPlannedBooking(resource.EmployeeId, Monday, friday, 8m, Committed: true, Billable: true);
        var tentative = new RpPlannedBooking(resource.EmployeeId, Monday, Monday.AddDays(2), 4m, Committed: false, Billable: false);
        var stranger = new RpPlannedBooking(Guid.NewGuid(), Monday, friday, 8m, Committed: true, Billable: true);
        var leave = new Dictionary<Guid, IReadOnlyList<RpLeaveSpan>>();

        var weekly = RpLoadGrid.Build(calculator, [resource], [committed, tentative, stranger], leave, Monday.AddDays(2), Monday.AddDays(3), weekly: true);
        var daily = RpLoadGrid.Build(calculator, [resource], [committed], leave, Monday, Monday.AddDays(1), weekly: false);

        var cell = weekly[resource.EmployeeId][Monday];
        Assert.Single(weekly[resource.EmployeeId]);
        Assert.Equal(40m, cell.ContractualHours);
        Assert.Equal(8m, cell.LeaveAndHolidayHours);
        Assert.Equal(32m, cell.NetHours);
        Assert.Equal(32m, cell.HardHours);
        Assert.Equal(12m, cell.SoftHours);
        Assert.Equal(32m, cell.BillableHours);
        Assert.Equal(32m, cell.BillableCommittedHours);
        Assert.Equal(12m, cell.InternalHours);
        Assert.Equal(44m, cell.BookedHours);
        Assert.Equal(137.5m, cell.LoadPercent);
        Assert.Equal(RpSaturation.Red, cell.Band);
        Assert.True(cell.IsOverloaded);
        Assert.Equal(2, daily[resource.EmployeeId].Count);
        Assert.Equal(100m, daily[resource.EmployeeId][Monday].LoadPercent);
        Assert.False(daily[resource.EmployeeId][Monday].IsOverloaded);
        Assert.Equal(0m, RpLoadCell.Blank(Monday).NetHours);
        Assert.Equal(Monday, RpLoadGrid.WeekStart(Monday.AddDays(6)));
        Assert.Equal(Monday, RpLoadGrid.WeekStart(Monday));
    }

    /// <summary>A booking adds its hours on every day the employee would work.</summary>
    [Fact]
    public void TotalHours_CountsTheBookableDays()
    {
        var calculator = new RpCapacityCalculator([]);
        var resource = Resource();

        Assert.Equal(32m, RpLoadGrid.TotalHours(calculator, resource, Monday, Monday.AddDays(4), 8m, []));
        Assert.Equal(0m, RpLoadGrid.TotalHours(calculator, resource, Monday.AddDays(5), Monday.AddDays(6), 8m, []));
        Assert.Equal(10.5m, RpLoadGrid.TotalHours(calculator, resource, Monday, Monday.AddDays(1), 5.25m, []));
    }

    private static RpResource Resource(decimal weeklyHours = 40m, IReadOnlyList<int>? weekdays = null) => new()
    {
        EmployeeId = Guid.NewGuid(),
        FullName = "Ada Rossi",
        WeeklyHours = weeklyHours,
        WorkWeekdays = weekdays ?? [1, 2, 3, 4, 5],
        FteRatio = 1m,
        Location = new RpWorkLocation("CH", "TI", Municipality: null),
    };
}
