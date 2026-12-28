// <copyright file="ObservabilityMetricsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;

namespace FatturaFacile.UnitTests.Application.Observability;

/// <summary>The scrape countersand the exposition format.</summary>
public sealed class ObservabilityMetricsTests
{
    /// <summary>Requests are grouped by method, route and status; unknown verbs share a label.</summary>
    [Fact]
    public void Registry_GroupsRequests()
    {
        var registry = new MetricsRegistry();
        registry.Record("GET", "/api/a", 200, 3);
        registry.Record("GET", "/api/a", 200, 20000);
        registry.Record("BREW", "/api/a", 200, 1);
        registry.RecordSlowQueries(2);

        var series = registry.Requests();

        Assert.Equal(2, series.Count);
        var get = series.Single(s => string.Equals(s.Method, "GET", StringComparison.Ordinal));
        Assert.Equal(2, get.Count);
        Assert.Equal(1, get.Buckets[0]);
        Assert.Equal(1, get.Buckets[^1]);
        Assert.Contains(series, s => string.Equals(s.Method, "OTHER", StringComparison.Ordinal));
        Assert.Equal(2, registry.SlowQueries);
    }

    /// <summary>Labels are escaped and numbers use the invariant culture.</summary>
    [Fact]
    public void Writer_EscapesLabels()
    {
        var writer = new PrometheusWriter();
        writer.Family("x", "gauge", "Help.");
        writer.Sample("x", 0.5, ("a", "q\"\\\n"));

        Assert.Equal("# HELP x Help.\n# TYPE x gauge\nx{a=\"q\\\"\\\\\\n\"} 0.5\n", writer.ToString());
    }
}
