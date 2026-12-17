// <copyright file="QualityIndicatorCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Kpis;
using FatturaFacile.Application.Quality.Spc;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>Control charts and quality and maintenance indicators.</summary>
public sealed class QualityIndicatorCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    /// <summary>A single subgroup gives no limits.</summary>
    [Fact]
    public void Chart_WithOneSubgroup_HasNoLimits()
    {
        var chart = Build(null, null, (10m, 2m));

        Assert.Null(chart.Limits);
        Assert.Null(chart.Capability);
        Assert.True(chart.InControl);
    }

    /// <summary>Limits, indices and the first rule follow the Shewhart constants.</summary>
    [Fact]
    public void Chart_ComputesLimitsAndCapability()
    {
        var chart = Build(4m, 16m, [.. Enumerable.Repeat((10m, 2m), 8), (20m, 2m)]);

        Assert.Equal(2m, chart.Limits!.Range.Center);
        Assert.Equal(6.534m, chart.Limits.Range.Ucl);
        Assert.NotNull(chart.Capability!.Cp);
        Assert.NotNull(chart.Capability.Ppk);
        Assert.Contains(chart.Violations, v => v.Index == 8 && v.Rule == 1 && string.Equals(v.Chart, "xbar", StringComparison.Ordinal));
        Assert.False(chart.InControl);
    }

    /// <summary>Each pattern rule is reported.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="means">The subgroup means.</param>
    [Theory]
    [InlineData(2, new[] { 11, 11, 11, 11, 11, 11, 11, 11, 11, 1 })]
    [InlineData(3, new[] { 1, 2, 3, 4, 5, 6 })]
    [InlineData(4, new[] { 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2 })]
    [InlineData(5, new[] { 10, 10, 10, 10, 10, 10, 10, 13, 13 })]
    [InlineData(6, new[] { 10, 10, 10, 10, 12, 12, 12, 12 })]
    public void Chart_ReportsPatterns(int rule, int[] means)
    {
        ArgumentNullException.ThrowIfNull(means);
        var chart = Build(null, null, [.. means.Select(m => ((decimal)m, 1m))]);

        Assert.Contains(chart.Violations, v => v.Rule == rule);
    }

    /// <summary>Ages, on time closure and effectiveness checks are counted.</summary>
    [Fact]
    public void Indicators_CountAgesAndActions()
    {
        QualityNonconformity[] open =
        [
            new() { Source = "internal", Severity = "minor", Status = "open", DetectedAt = Today.AddDays(-100), DueDate = Today.AddDays(-1) },
            new() { Source = "audit", Severity = "major", Status = "containment", DetectedAt = Today },
        ];
        QualityCapaAction[] actions =
        [
            new() { Status = "open", DueDate = Today.AddDays(-1) },
            new() { Status = "completed", DueDate = Today, CompletedAt = Today.ToDateTime(new TimeOnly(23, 0), DateTimeKind.Utc), EffectivenessCheckDueDate = Today.AddDays(5) },
            new() { Status = "ineffective", DueDate = Today.AddDays(-9), CompletedAt = Today.ToDateTime(default, DateTimeKind.Utc) },
            new() { Status = "cancelled", DueDate = Today },
        ];

        var found = QualityKpiCalculator.Nonconformities(open, Today);
        var capa = QualityKpiCalculator.Capa(actions, Today);
        var checks = QualityKpiCalculator.Effectiveness(actions, Today);

        Assert.Equal(1, found.ByAge["90+"]);
        Assert.Equal(1, found.Overdue);
        Assert.Equal(100, found.OldestDays);
        Assert.Equal(3, capa.Total);
        Assert.Equal(33.3m, capa.OnTimeRate);
        Assert.Equal(1, checks.Upcoming30Days);
        Assert.Equal(1, checks.NotEffective);
    }

    /// <summary>Compliance, repair time and time between failures come from the work orders.</summary>
    [Fact]
    public void Maintenance_SummarizesWorkOrders()
    {
        var start = new DateTime(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);
        MaintenanceWorkOrder[] orders =
        [
            new() { MaintenanceType = "preventive", Status = "completed", ScheduledDate = Today, CompletedAt = start, TotalCost = 10m },
            new() { MaintenanceType = "corrective", Status = "completed", StartedAt = start, CompletedAt = start.AddHours(2) },
            new() { MaintenanceType = "emergency", Status = "completed", StartedAt = start.AddDays(4), CompletedAt = start.AddDays(4).AddHours(4) },
            new() { MaintenanceType = "corrective", Status = "scheduled" },
        ];

        var summary = MaintenanceKpiCalculator.Summarize(orders, Today);

        Assert.Equal(100m, summary.PmCompliancePercent);
        Assert.Equal(3m, summary.MttrHours);
        Assert.Equal(4.1m, summary.MtbfDays);
        Assert.Equal(1, summary.OpenBreakdownWorkOrders);
        Assert.Equal("10.00", summary.TotalMaintenanceCost);
    }

    private static SpcChartDto Build(decimal? lower, decimal? upper, params (decimal Mean, decimal Range)[] groups) =>
        SpcControlChart.Build(
            Guid.NewGuid(),
            2,
            lower,
            upper,
            [.. groups.Select((g, i) => new SpcSubgroup(Guid.NewGuid(), DateTime.UnixEpoch.AddHours(i), null, g.Mean, g.Range, [g.Mean - (g.Range / 2), g.Mean + (g.Range / 2)]))]);
}
