// <copyright file="ShopControlRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Application.ShopControl.Oee;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The OEE buckets, tolerances and subcontract quantities.</summary>
public sealed class ShopControlRulesTests
{
    private static readonly DateTimeOffset Start = new(2026, 3, 2, 6, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("custom_range", 1)]
    [InlineData("real_time", 49)]
    [InlineData("shift", 3)]
    [InlineData("daily", 3)]
    [InlineData("weekly", 1)]
    [InlineData("monthly", 1)]
    public void Split_AroundTheClock_FollowsTheGranularity(string granularity, int expected)
    {
        var buckets = new OeeBuckets(calendar: null, TimeZoneInfo.Utc).Split(Start, Start.AddHours(48), granularity);

        Assert.Equal(expected, buckets.Count);
        Assert.Equal(Start, buckets[0].From);
        Assert.Equal(Start.AddHours(48), buckets[^1].To);
    }

    [Fact]
    public void ScheduledMinutes_FollowTheShiftsOfTheCalendar()
    {
        var calendar = new ManufacturingWorkingCalendar { Code = "C", Name = "C", Timezone = "UTC", CountryCode = "IT" };
        var shift = new ManufacturingCalendarShift { DayOfWeek = 1, ShiftCode = "A", StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(16, 0) };
        var buckets = new OeeBuckets(new WorkingCalendarResolver(calendar, [shift], []), TimeZoneInfo.Utc);
        var monday = new DateTimeOffset(2026, 3, 2, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(480d, buckets.ScheduledMinutes(monday, monday.AddDays(7)));
        Assert.Equal(240d, buckets.ScheduledMinutes(monday, monday.AddHours(12)));
        var shifts = buckets.Split(monday, monday.AddDays(8).AddHours(10), "shift");
        Assert.Equal(2, shifts.Count);
        Assert.Equal(monday.AddDays(7).AddHours(10), shifts[^1].To);
    }

    [Fact]
    public void Characteristic_IsConformingWithinItsTolerances()
    {
        var bounded = new ManufacturingQualityCharacteristic { MinTolerance = 1m, MaxTolerance = 2m };
        var open = new ManufacturingQualityCharacteristic();

        Assert.True(bounded.IsWithinTolerance(1m));
        Assert.True(bounded.IsWithinTolerance(2m));
        Assert.False(bounded.IsWithinTolerance(0.5m));
        Assert.False(bounded.IsWithinTolerance(2.5m));
        Assert.True(open.IsWithinTolerance(100m));
    }

    [Fact]
    public void Subcontract_HoldsWhatIsNeitherReceivedNorReturned()
    {
        var order = new ManufacturingSubcontractOrder { Quantity = 10m, ReceivedQuantity = 3m, ScrappedQuantity = 1m };
        var line = new ManufacturingSubcontractLine { QuantitySent = 8m, QuantityConsumed = 6m, QuantityReturned = 4m };

        Assert.Equal(6m, order.HeldQuantity);
        Assert.True(order.IsOpen);
        order.Status = ManufacturingSubcontractStatuses.Cancelled;
        Assert.False(order.IsOpen);
        Assert.Equal(0m, line.QuantityHeld);
    }
}
