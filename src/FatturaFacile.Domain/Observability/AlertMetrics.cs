// <copyright file="AlertMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>What an alert rule can watch, computed over the evaluation window of the rule.</summary>
public static class AlertMetrics
{
    /// <summary>The 95th percentile of the request duration in milliseconds.</summary>
    public const string HttpP95Ms = "http_p95_ms";

    /// <summary>The 99th percentile of the request duration in milliseconds.</summary>
    public const string HttpP99Ms = "http_p99_ms";

    /// <summary>The share of 5xx responses in percent.</summary>
    public const string HttpErrorRate = "http_error_rate";

    /// <summary>The number of slow database statements.</summary>
    public const string DbSlowQueries = "db_slow_queries";

    /// <summary>The database connections in use in percent of the maximum.</summary>
    public const string DbConnectionSaturation = "db_connection_saturation";

    /// <summary>The institutional connectors in outage.</summary>
    public const string ConnectorsDown = "connectors_down";

    /// <summary>The failing health checks.</summary>
    public const string HealthCheckFailures = "health_check_failures";

    /// <summary>The longest metric name.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every metric.</summary>
    public static IReadOnlyList<string> All { get; } =
        [HttpP95Ms, HttpP99Ms, HttpErrorRate, DbSlowQueries, DbConnectionSaturation, ConnectorsDown, HealthCheckFailures];

    /// <summary>Tells whether a metric can be computed for one company from its request samples.</summary>
    /// <param name="metric">The metric.</param>
    /// <returns><see langword="true"/> for the request metrics.</returns>
    public static bool IsTenantScopable(string? metric) =>
        string.Equals(metric, HttpP95Ms, StringComparison.Ordinal) || string.Equals(metric, HttpP99Ms, StringComparison.Ordinal) || string.Equals(metric, HttpErrorRate, StringComparison.Ordinal);

    /// <summary>The status component an incident degrades unless the rule names another one.</summary>
    /// <param name="metric">The metric.</param>
    /// <returns>One of <see cref="StatusComponents"/>.</returns>
    public static string DefaultComponent(string metric) => metric switch
    {
        DbSlowQueries or DbConnectionSaturation => StatusComponents.Database,
        ConnectorsDown => StatusComponents.ElectronicInvoicing,
        _ => StatusComponents.CoreApi,
    };
}
