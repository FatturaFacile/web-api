// <copyright file="GetMetricsExpositionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetMetricsExpositionQuery"/>. The gauges are read at scrape time.</summary>
/// <param name="registry">The counters.</param>
/// <param name="connectors">The connector states.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="gauges">The database gauges.</param>
public sealed class GetMetricsExpositionQueryHandler(
    MetricsRegistry registry,
    IRepository<ConnectorStatus> connectors,
    IRepository<AlertIncident> incidents,
    IDatabaseGaugeReader gauges)
    : IRequestHandler<GetMetricsExpositionQuery, string>
{
    private const string Prefix = "fatturafacile_";

    /// <inheritdoc/>
    public async Task<string> Handle(GetMetricsExpositionQuery request, CancellationToken cancellationToken)
    {
        var writer = new PrometheusWriter();
        WriteRequests(writer);
        writer.Family(Prefix + "db_slow_queries_total", "counter", "Queries slower than the configured threshold.");
        writer.Sample(Prefix + "db_slow_queries_total", registry.SlowQueries);
        writer.Family(Prefix + "process_memory_bytes", "gauge", "Working set of the process.");
        writer.Sample(Prefix + "process_memory_bytes", Environment.WorkingSet);

        var database = await gauges.ReadAsync(cancellationToken).ConfigureAwait(false);
        Gauge(writer, "database_up", "1 when the database answers.", database.Healthy ? 1 : 0);
        Gauge(writer, "pg_connections", "PostgreSQL connections.", database.Connections);
        Gauge(writer, "pg_max_connections", "PostgreSQL max_connections.", database.MaxConnections);
        Gauge(writer, "pg_cache_hit_ratio", "PostgreSQL buffer cache hit ratio (0..1).", database.CacheHitRatio);
        Gauge(writer, "pg_database_size_bytes", "Size of the database in bytes.", database.SizeBytes);
        Gauge(writer, "pg_deadlocks", "Deadlocks detected since the statistics reset.", database.Deadlocks);
        if (database.Healthy)
        {
            await WriteStoredAsync(writer, cancellationToken).ConfigureAwait(false);
        }

        return writer.ToString();
    }

    private static void Gauge(PrometheusWriter writer, string name, string help, double? value)
    {
        if (value is { } number)
        {
            writer.Family(Prefix + name, "gauge", help);
            writer.Sample(Prefix + name, number);
        }
    }

    private void WriteRequests(PrometheusWriter writer)
    {
        const string Total = Prefix + "http_requests_total";
        const string Duration = Prefix + "http_request_duration_seconds";
        var series = registry.Requests();
        writer.Family(Total, "counter", "HTTP requests served.");
        foreach (var s in series)
        {
            writer.Sample(Total, s.Count, ("method", s.Method), ("route", s.Route), ("status", s.Status.ToString(CultureInfo.InvariantCulture)));
        }

        writer.Family(Duration, "histogram", "HTTP request duration in seconds.");
        foreach (var group in series.GroupBy(s => (s.Method, s.Route, Class: (s.Status / 100).ToString(CultureInfo.InvariantCulture) + "xx")))
        {
            var (method, route, statusClass) = group.Key;
            var count = group.Sum(s => s.Count);
            long below = 0;
            for (var i = 0; i < LatencyHistogram.Bounds.Count; i++)
            {
                below += group.Sum(s => s.Buckets[i]);
                var bound = (LatencyHistogram.Bounds[i] / 1000).ToString(CultureInfo.InvariantCulture);
                writer.Sample(Duration + "_bucket", below, ("method", method), ("route", route), ("status_class", statusClass), ("le", bound));
            }

            writer.Sample(Duration + "_bucket", count, ("method", method), ("route", route), ("status_class", statusClass), ("le", "+Inf"));
            writer.Sample(Duration + "_sum", group.Sum(s => s.SumSeconds), ("method", method), ("route", route), ("status_class", statusClass));
            writer.Sample(Duration + "_count", count, ("method", method), ("route", route), ("status_class", statusClass));
        }
    }

    private async Task WriteStoredAsync(PrometheusWriter writer, CancellationToken cancellationToken)
    {
        var states = (await connectors.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.ConnectorKey, StringComparer.Ordinal).ToList();
        writer.Family(Prefix + "connector_up", "gauge", "1 unless the institutional connector is in outage.");
        foreach (var c in states)
        {
            writer.Sample(Prefix + "connector_up", string.Equals(c.Status, ConnectorStates.Outage, StringComparison.Ordinal) ? 0 : 1, ("connector", c.ConnectorKey));
        }

        writer.Family(Prefix + "connector_latency_seconds", "gauge", "Latency of the last probe in seconds.");
        foreach (var c in states.Where(c => c.LastLatencyMs is not null))
        {
            writer.Sample(Prefix + "connector_latency_seconds", c.LastLatencyMs!.Value / 1000d, ("connector", c.ConnectorKey));
        }

        writer.Family(Prefix + "connector_status", "gauge", "Connector status: 0 outage, 1 degraded, 2 operational, 3 maintenance.");
        foreach (var c in states)
        {
            var code = c.Status switch
            {
                ConnectorStates.Outage => 0,
                ConnectorStates.Degraded => 1,
                ConnectorStates.Maintenance => 3,
                _ => 2,
            };
            writer.Sample(Prefix + "connector_status", code, ("connector", c.ConnectorKey));
        }

        var open = await incidents.ListAsync(i => i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        writer.Family(Prefix + "alert_incidents", "gauge", "Unresolved alert incidents by severity.");
        foreach (var severity in AlertSeverities.All)
        {
            writer.Sample(Prefix + "alert_incidents", open.Count(i => string.Equals(i.Severity, severity, StringComparison.Ordinal)), ("severity", severity));
        }
    }
}
