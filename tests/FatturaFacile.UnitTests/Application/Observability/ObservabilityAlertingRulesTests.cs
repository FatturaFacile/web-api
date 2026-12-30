// <copyright file="ObservabilityAlertingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Observability;

namespace FatturaFacile.UnitTests.Application.Observability;

/// <summary>The pure rules of the signals and the alerting.</summary>
public sealed class ObservabilityAlertingRulesTests
{
    [Fact]
    public void Histogram_InterpolatesQuantilesAndShares()
    {
        var counts = new long[LatencyHistogram.Bounds.Count + 1];
        counts[LatencyHistogram.IndexOf(3)] += 50;
        counts[LatencyHistogram.IndexOf(80)] += 50;

        Assert.Equal(5, LatencyHistogram.Quantile(counts, 0.5));
        Assert.Equal(95, LatencyHistogram.Quantile(counts, 0.95));
        Assert.Equal(50, LatencyHistogram.PercentWithin(counts, 50));
        Assert.Equal(100, LatencyHistogram.PercentWithin(counts, 20_000));
        Assert.Null(LatencyHistogram.Quantile(new long[3], 0.5));
        Assert.Null(LatencyHistogram.PercentWithin(new long[3], 5));
    }

    [Theory]
    [InlineData(">", 2, true)]
    [InlineData(">=", 1, true)]
    [InlineData("<", 0, true)]
    [InlineData("<=", 2, false)]
    [InlineData("=", 1, true)]
    [InlineData("!", 1, false)]
    public void Operators_CompareAgainstTheThreshold(string comparison, double value, bool expected) =>
        Assert.Equal(expected, AlertOperators.Breaches(value, comparison, 1));

    [Theory]
    [InlineData("https://hooks.example.com/a", true)]
    [InlineData("http://hooks.example.com/a", false)]
    [InlineData("https://user:secret@hooks.example.com/a", false)]
    [InlineData("https://localhost/a", false)]
    [InlineData("https://intranet/a", false)]
    [InlineData("https://db.internal/a", false)]
    [InlineData("https://10.0.0.1/a", false)]
    [InlineData("https://[::1]/a", false)]
    [InlineData("https://8.8.8.8/a", true)]
    [InlineData("nonsense", false)]
    public void WebhookTargets_MustBePublicHttps(string target, bool expected) => Assert.Equal(expected, WebhookTarget.IsAllowed(target));

    [Fact]
    public void Aggregate_AddsSnapshotsAndKeepsTheNewestGauges()
    {
        var older = new MetricSnapshot { Requests = 10, Errors = 1, IntervalSeconds = 60, DbHealthy = false, RecordedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
        var newer = new MetricSnapshot { Requests = 30, IntervalSeconds = 60, DbHealthy = true, DbConnections = 9, DbMaxConnections = 10, RecordedAt = older.RecordedAt.AddMinutes(1) };

        var stats = WindowStatsCalculator.Aggregate([older, newer]);

        Assert.Equal(40, stats.Requests);
        Assert.Equal(2.5, stats.ErrorRatePercent);
        Assert.Equal(90, stats.ValueOf(AlertMetrics.DbConnectionSaturation));
        Assert.Equal(0, stats.ValueOf(AlertMetrics.HealthCheckFailures));
        Assert.Null(stats.ValueOf("queue_depth"));
        Assert.False(WindowStatsCalculator.Aggregate([]).HasData);
    }
}
