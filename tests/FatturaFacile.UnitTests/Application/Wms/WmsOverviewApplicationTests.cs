// <copyright file="WmsOverviewApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Application.Wms.Map;
using FatturaFacile.Application.Wms.Overview;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsOverviewApplicationTests
{
    [Fact]
    public void TheMetrics_ListEveryAcceptedValue() =>
        Assert.Equal(["occupancy", "abc", "temperature", "blocked"], WarehouseMapMetrics.All);

    [Fact]
    public void TheOccupancy_IsTheHighestRatioCappedAtOneHundred()
    {
        var bin = Bin();
        bin.SetCapacity(null, 100m, 10m, 4);

        Assert.Equal(25d, WarehouseMapMetrics.OccupancyPercent(bin, 25m, 1m, 0, 0));
        Assert.Equal(50d, WarehouseMapMetrics.OccupancyPercent(bin, 25m, 5m, 0, 0));
        Assert.Equal(75d, WarehouseMapMetrics.OccupancyPercent(bin, 25m, 5m, 1, 3));
        Assert.Equal(100d, WarehouseMapMetrics.OccupancyPercent(bin, 500m, 5m, 1, 0));
        Assert.Equal(33.3d, WarehouseMapMetrics.OccupancyPercent(bin, 33.33m, 0m, 0, 0));
    }

    [Fact]
    public void TheOccupancy_OfABinWithoutLimits_IsEmptyOrUnknown()
    {
        var bin = Bin();

        Assert.Equal(0d, WarehouseMapMetrics.OccupancyPercent(bin, 0m, 0m, 0, 0));
        Assert.Null(WarehouseMapMetrics.OccupancyPercent(bin, 5m, 0m, 1, 0));
        Assert.Null(WarehouseMapMetrics.OccupancyPercent(bin, 0m, 0m, 0, 1));
        Assert.Throws<ArgumentNullException>(() => WarehouseMapMetrics.OccupancyPercent(null!, 0m, 0m, 0, 0));
    }

    [Theory]
    [InlineData(false, null, "unknown")]
    [InlineData(false, 0d, "empty")]
    [InlineData(false, 10d, "low")]
    [InlineData(false, 50d, "medium")]
    [InlineData(false, 79.9d, "medium")]
    [InlineData(false, 80d, "high")]
    [InlineData(false, 99.9d, "high")]
    [InlineData(false, 100d, "full")]
    [InlineData(true, 100d, "blocked")]
    [InlineData(true, null, "blocked")]
    public void TheOccupancyBuckets_FollowTheFillLevel(bool locked, double? percent, string expected)
    {
        var bin = Bin();
        bin.SetLock(locked, locked ? "damaged" : null);

        Assert.Equal(expected, WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Occupancy, bin, percent));
        Assert.Equal(expected, WarehouseMapMetrics.Bucket("anything else", bin, percent));
    }

    [Fact]
    public void TheOtherBuckets_FollowTheClassTheLockAndTheTemperature()
    {
        var plain = Bin();
        var fast = Bin();
        fast.SetRules(true, true, false, null, null, "a");
        var locked = Bin();
        locked.SetLock(true, "damaged");

        Assert.Equal(("none", "A"), (WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Abc, plain, null), WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Abc, fast, null)));
        Assert.Equal(("free", "blocked"), (WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Blocked, plain, null), WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Blocked, locked, null)));
        Assert.Equal("none", WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Temperature, plain, null));
        Assert.Throws<ArgumentNullException>(() => WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Abc, null!, null));
    }

    [Theory]
    [InlineData(-25, -15, "frozen")]
    [InlineData(-10, -10, "frozen")]
    [InlineData(2, 8, "chilled")]
    [InlineData(null, 10, "chilled")]
    [InlineData(26, 30, "warm")]
    [InlineData(25, null, "warm")]
    [InlineData(15, 20, "ambient")]
    [InlineData(null, 20, "ambient")]
    [InlineData(15, null, "ambient")]
    public void TheTemperatureBuckets_FollowTheRangeOfTheBin(int? min, int? max, string expected)
    {
        var bin = Bin();
        bin.SetRules(true, true, false, min, max, null);

        Assert.Equal(expected, WarehouseMapMetrics.Bucket(WarehouseMapMetrics.Temperature, bin, null));
    }

    [Fact]
    public void TheDashboardFormat_WritesNumbersAndDatesLikeLaravel()
    {
        Assert.Equal("12.5000", DashboardFormat.Quantity(12.5m));
        Assert.Equal("0.0001", DashboardFormat.Quantity(0.00005m));
        Assert.Equal("12.35", DashboardFormat.TwoDecimals(12.345m));
        Assert.Equal("2026-03-07", DashboardFormat.Day(new DateOnly(2026, 3, 7)));
    }

    [Fact]
    public void TheDashboardCounts_AreZeroWhenNothingIsOpen()
    {
        Assert.Equal(new TaskCountsDto(0, 0, 0, 0, 0), TaskCountsDto.Empty);
        Assert.Equal(new TaskStatusCountsDto(0, 0, 0), TaskStatusCountsDto.Empty);
        Assert.Equal(new ThroughputDayDto("2026-01-01", 0, 0, 0, 0, 0, 0), ThroughputDayDto.Quiet("2026-01-01"));
        Assert.Equal(new LoadUnitCountsDto(0, 0, 0, 0, 0, 0, 0, 0, 0), LoadUnitCountsDto.Empty);
        Assert.Equal(new ShipmentCountsDto(0, 0, 0, 0, 0), ShipmentCountsDto.Empty);
    }

    [Fact]
    public void TheDockBays_AreFreeWhenActiveAndBlockedOtherwise()
    {
        var warehouse = Guid.CreateVersion7();
        var open = new DockDoor(warehouse, "D1", "Gate", WmsDockDirections.Inbound, isActive: true, notes: null);
        var closed = new DockDoor(warehouse, "D2", null, WmsDockDirections.Both, isActive: false, notes: null);

        var now = DateTime.UtcNow;
        var period = new DockPeriod(now.Date.AddDays(-1), now, 2);
        var bays = DockBaysReader.Present([open, closed], [], now);
        var utilization = DockBaysReader.PresentUtilization([open, closed], [], period, 8);

        Assert.Equal((1, 0, 1, 2), (bays.Totals.Free, bays.Totals.Occupied, bays.Totals.Blocked, bays.Totals.Total));
        Assert.Equal(["free", "blocked"], bays.Doors.Select(d => d.Status));
        Assert.All(bays.Doors, d => Assert.Null(d.Current));
        Assert.Equal("0.00", utilization.OverallPercent);
        Assert.Equal(["D1"], utilization.Doors.Select(d => d.Code));
        Assert.Throws<ArgumentNullException>(() => DockBaysReader.Present(null!, [], now));
        Assert.Throws<ArgumentNullException>(() => DockBaysReader.Present([open], null!, now));
        Assert.Throws<ArgumentNullException>(() => DockBaysReader.PresentUtilization(null!, [], period, 8));
        Assert.Throws<ArgumentNullException>(() => DockBaysReader.PresentUtilization([open], null!, period, 8));
        Assert.Throws<ArgumentNullException>(() => DockBaysReader.PresentUtilization([open], [], null!, 8));
    }

    [Fact]
    public void TheNewErrors_CarryTheirCodes()
    {
        Assert.Equal(WmsErrors.WaveRuleNotFoundCode, WmsErrors.WaveRuleNotFound().Code);
        Assert.Equal(WmsErrors.SlottingRuleNotFoundCode, WmsErrors.SlottingRuleNotFound().Code);
        Assert.Equal(WmsErrors.WarehouseNotFoundCode, WmsErrors.WarehouseNotFound().Code);
        Assert.Equal(WmsErrors.WaveRuleBoundsCode, WmsErrors.WaveRuleBounds().Code);
        Assert.Equal(WmsErrors.SlottingRuleBoundsCode, WmsErrors.SlottingRuleBounds().Code);
    }

    [Fact]
    public void TheValidators_OfTheCommandCenterQueries_CheckTheirFilters()
    {
        var map = new GetWarehouseMapQueryValidator();
        var overview = new GetEnterpriseOverviewQueryValidator();
        var dashboard = new GetWmsDashboardQueryValidator();

        Assert.False(map.Validate(new GetWarehouseMapQuery(Guid.NewGuid(), "colour")).IsValid);
        Assert.True(map.Validate(new GetWarehouseMapQuery(Guid.NewGuid(), null)).IsValid);
        Assert.False(overview.Validate(new GetEnterpriseOverviewQuery("x", "0")).IsValid);
        Assert.True(overview.Validate(new GetEnterpriseOverviewQuery(Guid.NewGuid().ToString(), "31")).IsValid);
        Assert.False(dashboard.Validate(new GetWmsDashboardQuery("91", "x", "25")).IsValid);
        Assert.True(dashboard.Validate(new GetWmsDashboardQuery(null, null, null)).IsValid);
    }

    private static WarehouseBin Bin() => new(Guid.CreateVersion7(), "B1", "BC-B1");
}
