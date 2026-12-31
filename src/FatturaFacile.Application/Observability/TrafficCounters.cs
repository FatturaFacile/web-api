// <copyright file="TrafficCounters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Observability;

/// <summary>Counts every API request of this instance; each metric snapshot takes and resets the counts.</summary>
/// <param name="clock">The clock.</param>
public sealed class TrafficCounters(IDateTimeProvider clock)
{
    private readonly Lock _gate = new();
    private long[] _buckets = new long[LatencyHistogram.Bounds.Count + 1];
    private long _requests;
    private long _errors;
    private long _authRequests;
    private long _authErrors;
    private long _slowQueries;
    private DateTime _since = clock.UtcNow;

    /// <summary>Counts a finished request.</summary>
    /// <param name="route">The route template.</param>
    /// <param name="statusCode">The status.</param>
    /// <param name="durationMs">The duration.</param>
    /// <param name="slowQueries">Its slow statements.</param>
    public void Record(string route, int statusCode, double durationMs, int slowQueries)
    {
        ArgumentNullException.ThrowIfNull(route);
        var failed = statusCode >= 500 ? 1 : 0;
        lock (_gate)
        {
            _requests++;
            _errors += failed;
            if (route.Contains("/auth", StringComparison.OrdinalIgnoreCase))
            {
                _authRequests++;
                _authErrors += failed;
            }

            _buckets[LatencyHistogram.IndexOf(durationMs)]++;
            _slowQueries += slowQueries;
        }
    }

    /// <summary>Takes the counts and starts again.</summary>
    /// <returns>The counts.</returns>
    public CounterTotals Drain()
    {
        var now = clock.UtcNow;
        lock (_gate)
        {
            var totals = new CounterTotals(_requests, _errors, _authRequests, _authErrors, _buckets, _slowQueries, _since);
            _buckets = new long[LatencyHistogram.Bounds.Count + 1];
            _requests = _errors = _authRequests = _authErrors = _slowQueries = 0;
            _since = now;
            return totals;
        }
    }
}
