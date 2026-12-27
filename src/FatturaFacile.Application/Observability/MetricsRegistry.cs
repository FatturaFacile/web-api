// <copyright file="MetricsRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The counters of this instance that the Prometheus scrape reads; they only grow until the process ends.</summary>
public sealed class MetricsRegistry
{
    private const int MaxSeries = 5000;
    private static readonly HashSet<string> Methods = new(["GET", "HEAD", "POST", "PUT", "PATCH", "DELETE", "OPTIONS"], StringComparer.Ordinal);
    private readonly Lock _gate = new();
    private readonly Dictionary<(string Method, string Route, int Status), Series> _series = [];
    private long _slowQueries;

    /// <summary>Gets the slow statements counted.</summary>
    public long SlowQueries => Interlocked.Read(ref _slowQueries);

    /// <summary>Counts a finished request; the label values are bounded.</summary>
    /// <param name="method">The method.</param>
    /// <param name="route">The route template.</param>
    /// <param name="status">The status.</param>
    /// <param name="durationMs">The duration.</param>
    public void Record(string method, string route, int status, double durationMs)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(route);
        var key = (Methods.Contains(method) ? method : "OTHER", route, status);
        lock (_gate)
        {
            if (!_series.TryGetValue(key, out var series))
            {
                if (_series.Count >= MaxSeries)
                {
                    return;
                }

                _series[key] = series = new Series();
            }

            series.Count++;
            series.SumMs += durationMs;
            series.Buckets[LatencyHistogram.IndexOf(durationMs)]++;
        }
    }

    /// <summary>Counts slow statements.</summary>
    /// <param name="count">How many.</param>
    public void RecordSlowQueries(int count) => _ = Interlocked.Add(ref _slowQueries, count);

    /// <summary>A copy of the request series, in a stable order.</summary>
    /// <returns>The series.</returns>
    public IReadOnlyList<HttpRequestSeries> Requests()
    {
        lock (_gate)
        {
            return
            [
                .. _series
                    .Select(p => new HttpRequestSeries(p.Key.Method, p.Key.Route, p.Key.Status, p.Value.Count, p.Value.SumMs / 1000, [.. p.Value.Buckets]))
                    .OrderBy(s => s.Route, StringComparer.Ordinal)
                    .ThenBy(s => s.Method, StringComparer.Ordinal)
                    .ThenBy(s => s.Status),
            ];
        }
    }

    private sealed class Series
    {
        public long Count { get; set; }

        public double SumMs { get; set; }

        public long[] Buckets { get; } = new long[LatencyHistogram.Bounds.Count + 1];
    }
}
