// <copyright file="LeaveManagementRequestRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The arithmetic of the leave requests of leave management.</summary>
public sealed class LeaveManagementRequestRulesTests
{
    private static readonly DateOnly Monday = new(2027, 3, 8);

    /// <summary>The days and hours follow the part of the day, the explicit values or the working days.</summary>
    [Fact]
    public void Resolve_UsesThePartOfTheDay_TheExplicitValues_OrTheWorkingDays()
    {
        Assert.Equal((0.25m, 2m), LmRequestRules.Resolve(Monday, Monday, 8m, "hourly:2", null, null));
        Assert.Equal((0.03m, 0.25m), LmRequestRules.Resolve(Monday, Monday, 8m, "hourly:abc", null, null));
        Assert.Equal((0.5m, 4m), LmRequestRules.Resolve(Monday, Monday, 8m, "morning", null, null));
        Assert.Equal((1.5m, 12m), LmRequestRules.Resolve(Monday, Monday, 8m, null, null, 12m));
        Assert.Equal((2m, 12m), LmRequestRules.Resolve(Monday, Monday, 8m, null, 2m, 12m));
        Assert.Equal((2.5m, 20m), LmRequestRules.Resolve(Monday, Monday, 8m, null, 2.5m, null));
        Assert.Equal((5m, 40m), LmRequestRules.Resolve(Monday, Monday.AddDays(6), 8m, null, null, null));
        Assert.Equal((2m, 16m), LmRequestRules.Resolve(Monday.AddDays(5), Monday.AddDays(6), 8m, null, null, null));
        Assert.Equal((1m, 8m), LmRequestRules.Resolve(Monday, Monday, 8m, "other", 0m, 0m));
    }

    /// <summary>Only the days from Monday to Friday are working days.</summary>
    [Fact]
    public void WorkingDays_SkipsTheWeekend()
    {
        Assert.Equal(5, LmRequestRules.WorkingDays(Monday, Monday.AddDays(6)));
        Assert.Equal(0, LmRequestRules.WorkingDays(Monday.AddDays(5), Monday.AddDays(6)));
        Assert.True(LmRequestRules.IsWeekday(Monday.AddDays(4)));
        Assert.False(LmRequestRules.IsWeekday(Monday.AddDays(5)));
        Assert.False(LmRequestRules.IsWeekday(Monday.AddDays(6)));
    }

    /// <summary>The ledger moves the hours of a request in hours and its days otherwise.</summary>
    [Fact]
    public void LedgerAmount_FollowsTheDurationUnit()
    {
        Assert.Equal(8m, LmRequestRules.LedgerAmount(new LmLeaveRequest { DurationUnit = LmUnitModes.Hours, RequestedHours = 8m, RequestedDays = 1m }));
        Assert.Equal(1m, LmRequestRules.LedgerAmount(new LmLeaveRequest { DurationUnit = LmUnitModes.Days, RequestedHours = 8m, RequestedDays = 1m }));
        Assert.Throws<ArgumentNullException>(() => LmRequestRules.LedgerAmount(null!));
    }

    /// <summary>A stored value is read back and an unreadable one is null.</summary>
    [Fact]
    public void RequestJson_RoundTrips_AndToleratesGarbage()
    {
        var check = new LmStaffingCheckDto { Breached = true, EffectiveMinRequired = 2 };
        var read = LmRequestJson.Read<LmStaffingCheckDto>(LmRequestJson.Serialize(check));
        Assert.NotNull(read);
        Assert.True(read.Breached);
        Assert.Equal(2, read.EffectiveMinRequired);
        Assert.Null(LmRequestJson.Read<LmStaffingCheckDto>(null));
        Assert.Null(LmRequestJson.Read<LmStaffingCheckDto>("not json"));
    }
}
