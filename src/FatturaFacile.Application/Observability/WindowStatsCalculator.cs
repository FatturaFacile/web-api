// <copyright file="WindowStatsCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>
/// Window figures: the platform from its snapshots, one company from its request samples (every slow request plus a share
/// of the others, so its error rate is an estimate).
/// </summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="samples">The request samples.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class WindowStatsCalculator(
    IRepository<MetricSnapshot> snapshots,
    IRepository<EndpointSample> samples,
    IQueryExecutor executor,
    IDateTimeProvider clock)
{
    private const int MaxSamples = 50_000;

    /// <summary>Adds up snapshots; the gauges come from the newest.</summary>
    /// <param name="rows">The snapshots.</param>
    /// <returns>The figures.</returns>
    public static WindowStats Aggregate(IReadOnlyList<MetricSnapshot> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Count == 0)
        {
            return new WindowStats();
        }

        var newest = rows.MaxBy(r => r.RecordedAt)!;
        var requests = rows.Sum(r => r.Requests);
        var errors = rows.Sum(r => r.Errors);
        var seconds = rows.Sum(r => r.IntervalSeconds);
        var buckets = Buckets(rows.Select(r => r.DurationBucketsJson));
        return new WindowStats
        {
            HasData = true,
            Requests = requests,
            RequestsPerSecond = seconds > 0 ? Math.Round((double)requests / seconds, 4, MidpointRounding.ToEven) : 0,
            Errors = errors,
            ErrorRatePercent = Percent(errors, requests),
            P50Ms = LatencyHistogram.Quantile(buckets, 0.50),
            P95Ms = LatencyHistogram.Quantile(buckets, 0.95),
            P99Ms = LatencyHistogram.Quantile(buckets, 0.99),
            SlowQueries = rows.Sum(r => r.SlowQueries),
            DbSaturationPercent = newest is { DbConnections: { } used, DbMaxConnections: { } max } && max > 0
                ? Math.Round(used * 100d / max, 2, MidpointRounding.ToEven)
                : null,
            HealthFailures = newest.DbHealthy ? 0 : 1,
            ConnectorsDown = newest.ConnectorsDown,
            MemoryMb = newest.MemoryMb,
            WindowSeconds = seconds,
        };
    }

    /// <summary>Adds up the histograms of some snapshots.</summary>
    /// <param name="histograms">The JSON arrays.</param>
    /// <returns>The requests per bucket.</returns>
    public static IReadOnlyList<long> Buckets(IEnumerable<string> histograms)
    {
        ArgumentNullException.ThrowIfNull(histograms);
        var total = new long[LatencyHistogram.Bounds.Count + 1];
        foreach (var json in histograms)
        {
            var counts = JsonSerializer.Deserialize<long[]>(json) ?? [];
            for (var i = 0; i < counts.Length && i < total.Length; i++)
            {
                total[i] += counts[i];
            }
        }

        return total;
    }

    /// <summary>The snapshots of the last minutes.</summary>
    /// <param name="minutes">The window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshots.</returns>
    public Task<IReadOnlyList<MetricSnapshot>> SnapshotsAsync(int minutes, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var since = now.AddMinutes(-minutes);
        return snapshots.ListAsync(s => s.RecordedAt > since && s.RecordedAt <= now, cancellationToken);
    }

    /// <summary>The figures of one company over the last minutes.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="minutes">The window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public async Task<WindowStats> TenantAsync(Guid tenantId, int minutes, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddMinutes(-minutes);
        var rows = await executor.ToListAsync(
            samples.Query()
                .Where(s => s.TenantId == tenantId && s.CapturedAt > since)
                .OrderByDescending(s => s.CapturedAt)
                .Take(MaxSamples)
                .Select(s => new { s.StatusCode, s.DurationMs }),
            cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return new WindowStats();
        }

        var ordered = rows.Select(r => r.DurationMs).Order().ToList();
        var errors = rows.Count(r => r.StatusCode >= 500);
        return new WindowStats
        {
            HasData = true,
            Requests = rows.Count,
            Errors = errors,
            ErrorRatePercent = Percent(errors, rows.Count),
            P50Ms = Percentile(ordered, 0.50),
            P95Ms = Percentile(ordered, 0.95),
            P99Ms = Percentile(ordered, 0.99),
            WindowSeconds = minutes * 60,
        };
    }

    private static double Percent(long part, long total) => total > 0 ? Math.Round(part * 100d / total, 4, MidpointRounding.ToEven) : 0;

    private static double Percentile(List<double> ordered, double quantile) =>
        Math.Round(ordered[Math.Clamp((int)Math.Ceiling(quantile * ordered.Count) - 1, 0, ordered.Count - 1)], 2, MidpointRounding.ToEven);
}
