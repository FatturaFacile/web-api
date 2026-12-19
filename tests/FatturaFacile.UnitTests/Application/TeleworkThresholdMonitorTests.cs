// <copyright file="TeleworkThresholdMonitorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The teleworking ratio against the 25 % threshold of the Italy-Switzerland agreement.</summary>
public sealed class TeleworkThresholdMonitorTests
{
    private static readonly FrontierRules Rules = FrontierRules.Default;

    /// <summary>The expected working days are the weekdays of the employment inside the year, times the part-time percentage.</summary>
    [Fact]
    public void ExpectedWorkingDays_CountTheWeekdaysOfTheEmployment()
    {
        Assert.Equal(261m, TeleworkThresholdMonitor.ExpectedWorkingDays(2026, null, null, 1m));
        Assert.Equal(130.5m, TeleworkThresholdMonitor.ExpectedWorkingDays(2026, null, null, 0.5m));
        Assert.Equal(23m, TeleworkThresholdMonitor.ExpectedWorkingDays(2026, new DateOnly(2026, 12, 1), null, 1m));
        Assert.Equal(22m, TeleworkThresholdMonitor.ExpectedWorkingDays(2026, new DateOnly(2018, 1, 1), new DateOnly(2026, 1, 30), 1m));
        Assert.Equal(0m, TeleworkThresholdMonitor.ExpectedWorkingDays(2026, null, new DateOnly(2025, 12, 31), 1m));
    }

    /// <summary>The level is ok below 20 %, warning from 20 %, critical from 23 % and breach from 25 %.</summary>
    [Fact]
    public void Level_FollowsTheThresholds()
    {
        Assert.Equal(FrontierTeleworkLevels.Ok, TeleworkThresholdMonitor.Level(19.99m, Rules));
        Assert.Equal(FrontierTeleworkLevels.Warning, TeleworkThresholdMonitor.Level(20m, Rules));
        Assert.Equal(FrontierTeleworkLevels.Warning, TeleworkThresholdMonitor.Level(22.99m, Rules));
        Assert.Equal(FrontierTeleworkLevels.Critical, TeleworkThresholdMonitor.Level(23m, Rules));
        Assert.Equal(FrontierTeleworkLevels.Critical, TeleworkThresholdMonitor.Level(24.99m, Rules));
        Assert.Equal(FrontierTeleworkLevels.Breach, TeleworkThresholdMonitor.Level(25m, Rules));
        Assert.Throws<ArgumentNullException>(() => TeleworkThresholdMonitor.Level(1m, null!));
    }

    /// <summary>The summary counts the days by location and keeps the remote days against the whole year.</summary>
    [Fact]
    public void Summary_CountsTheDaysByLocation()
    {
        FrontierWorkEntry[] logs =
        [
            Entry("2026-03-02", PayrollFrontierWorkLocations.SwissOffice),
            Entry("2026-03-03", PayrollFrontierWorkLocations.SwissOffice),
            Entry("2026-03-09", PayrollFrontierWorkLocations.ItalyRemote),
            Entry("2026-03-10", PayrollFrontierWorkLocations.ItalyRemote),
            Entry("2026-03-11", PayrollFrontierWorkLocations.LeaveHoliday),
            Entry("2026-03-12", PayrollFrontierWorkLocations.BusinessTravelCh),
            Entry("2026-03-13", PayrollFrontierWorkLocations.BusinessTravelOther),
            Entry("2026-03-16", PayrollFrontierWorkLocations.SwissOffice, 0.5m),
            Entry("2025-03-16", PayrollFrontierWorkLocations.ItalyRemote),
        ];

        var summary = TeleworkThresholdMonitor.Summarize(2026, new DateOnly(2018, 1, 1), null, 1m, logs, Rules);

        Assert.Equal(1d, summary.FteRatio);
        Assert.Equal(261d, summary.ExpectedWorkingDays);
        Assert.Equal(6.5d, summary.TotalWorkingDays);
        Assert.Equal(2d, summary.RemoteDays);
        Assert.Equal(3.5d, summary.ChDays);
        Assert.Equal(1d, summary.LeaveDays);
        Assert.Equal(30.77d, summary.RemoteRatioPercent);
        Assert.Equal(0.77d, summary.ProjectedRatioPercent);
        Assert.Equal(65d, summary.AllowedRemoteDays);
        Assert.Equal(63d, summary.RemainingRemoteDays);
        Assert.Equal(FrontierTeleworkLevels.Ok, summary.Level);
    }

    /// <summary>A short employment with many remote days breaches the threshold and has no remote days left.</summary>
    [Fact]
    public void ShortEmployment_BreachesTheThreshold()
    {
        FrontierWorkEntry[] logs = [.. Enumerable.Range(5, 5).Select(day => Entry(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"2026-01-{day:00}"), PayrollFrontierWorkLocations.ItalyRemote)), Entry("2026-01-12", PayrollFrontierWorkLocations.ItalyRemote)];

        var summary = TeleworkThresholdMonitor.Summarize(2026, new DateOnly(2024, 2, 1), new DateOnly(2026, 1, 30), 1m, logs, Rules);

        Assert.Equal(22d, summary.ExpectedWorkingDays);
        Assert.Equal(6d, summary.RemoteDays);
        Assert.Equal(27.27d, summary.ProjectedRatioPercent);
        Assert.Equal(5.5d, summary.AllowedRemoteDays);
        Assert.Equal(0d, summary.RemainingRemoteDays);
        Assert.Equal(FrontierTeleworkLevels.Breach, summary.Level);
    }

    /// <summary>Days logged beyond the expected working days are the base of the ratio.</summary>
    [Fact]
    public void LoggedDays_BeyondTheExpectedOnes_AreTheBase()
    {
        FrontierWorkEntry[] logs = [Entry("2026-01-31", PayrollFrontierWorkLocations.ItalyRemote), Entry("2026-01-30", PayrollFrontierWorkLocations.SwissOffice)];

        var summary = TeleworkThresholdMonitor.Summarize(2026, null, new DateOnly(2025, 12, 31), 1m, logs, Rules);

        Assert.Equal(0d, summary.ExpectedWorkingDays);
        Assert.Equal(50d, summary.RemoteRatioPercent);
        Assert.Equal(50d, summary.ProjectedRatioPercent);
        Assert.Equal(FrontierTeleworkLevels.Breach, summary.Level);
    }

    /// <summary>With nothing to measure the ratios are zero.</summary>
    [Fact]
    public void NoDays_HaveNoRatio()
    {
        var summary = TeleworkThresholdMonitor.Summarize(2026, null, new DateOnly(2025, 12, 31), 1m, [], Rules);

        Assert.Equal(0d, summary.RemoteRatioPercent);
        Assert.Equal(0d, summary.ProjectedRatioPercent);
        Assert.Equal(0d, summary.AllowedRemoteDays);
        Assert.Equal(0d, summary.RemainingRemoteDays);
        Assert.Equal(FrontierTeleworkLevels.Ok, summary.Level);
        Assert.Throws<ArgumentNullException>(() => TeleworkThresholdMonitor.Summarize(2026, null, null, 1m, null!, Rules));
        Assert.Throws<ArgumentNullException>(() => TeleworkThresholdMonitor.Summarize(2026, null, null, 1m, [], null!));
    }

    /// <summary>The severity of a level orders ok, warning, critical and breach.</summary>
    [Fact]
    public void Severity_OrdersTheLevels()
    {
        Assert.Equal(
            [0, 1, 2, 3, 0],
            new[] { FrontierTeleworkLevels.Ok, FrontierTeleworkLevels.Warning, FrontierTeleworkLevels.Critical, FrontierTeleworkLevels.Breach, "unknown" }.Select(FrontierTeleworkLevels.Severity));
    }

    private static FrontierWorkEntry Entry(string day, string location, decimal fraction = 1m) =>
        new(DateOnly.ParseExact(day, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), location, fraction);
}
