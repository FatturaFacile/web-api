// <copyright file="ObservabilityOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Observability settings (section "Observability").</summary>
public sealed class ObservabilityOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Observability";

    /// <summary>Gets or sets a value indicating whether requests and statements are sampled.</summary>
    public bool CaptureEnabled { get; set; } = true;

    /// <summary>Gets or sets the share of the fast requests that are sampled; slow requests always are.</summary>
    public double EndpointSampleRatio { get; set; } = 0.25;

    /// <summary>Gets or sets the default slow statement threshold in milliseconds.</summary>
    public int SlowQueryThresholdMs { get; set; } = 250;

    /// <summary>Gets or sets the default number of equal reads that make an N+1 pattern.</summary>
    public int NPlusOneThreshold { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether execution plans are captured by default.</summary>
    public bool ExplainEnabled { get; set; } = true;

    /// <summary>Gets or sets the default endpoint p95 alert threshold in milliseconds.</summary>
    public int AlertEndpointP95Ms { get; set; } = 1500;

    /// <summary>Gets or sets the default database time share that flags a company, percent.</summary>
    public double AlertTenantSharePct { get; set; } = 40;

    /// <summary>Gets or sets the default connector latency that means degraded, in milliseconds.</summary>
    public int AlertConnectorLatencyMs { get; set; } = 3000;

    /// <summary>Gets or sets the default retention of the diagnostics in days.</summary>
    public int RetentionDays { get; set; } = 14;

    /// <summary>Gets or sets the most slow statements stored per request.</summary>
    public int MaxCapturesPerRequest { get; set; } = 20;

    /// <summary>Gets or sets the most plans captured per request.</summary>
    public int MaxExplainsPerRequest { get; set; } = 3;

    /// <summary>Gets or sets the timeout of a plan request in milliseconds.</summary>
    public int ExplainTimeoutMs { get; set; } = 2000;

    /// <summary>Gets or sets the cost below which no index is suggested.</summary>
    public double AdvisorMinTotalCost { get; set; } = 1000;

    /// <summary>Gets or sets the requests below which a company is never flagged as noisy.</summary>
    public int NoisyNeighborMinRequests { get; set; } = 50;

    /// <summary>Gets or sets a value indicating whether the connectors are probed periodically.</summary>
    public bool ProbesEnabled { get; set; } = true;

    /// <summary>Gets or sets the minutes between two probe rounds.</summary>
    public int ProbeIntervalMinutes { get; set; } = 5;

    /// <summary>Gets or sets the timeout of a probe in seconds.</summary>
    public int ProbeTimeoutSeconds { get; set; } = 8;

    /// <summary>Gets or sets the certificate days below which a connector is degraded.</summary>
    public int TlsWarningDays { get; set; } = 7;

    /// <summary>Gets or sets the consecutive failures that make an outage.</summary>
    public int OutageAfterFailures { get; set; } = 3;

    /// <summary>Gets or sets the 24 hour availability below which a connector is degraded.</summary>
    public double DegradedUptimePct { get; set; } = 95;

    /// <summary>Gets or sets a value indicating whether metric snapshots are recorded and alert rules evaluated.</summary>
    public bool SnapshotsEnabled { get; set; } = true;

    /// <summary>Gets or sets the seconds between two snapshots.</summary>
    public int SnapshotIntervalSeconds { get; set; } = 60;

    /// <summary>Gets or sets the seconds the public status page is cached; 0 builds it on every request.</summary>
    public int StatusPageCacheSeconds { get; set; } = 60;

    /// <summary>Gets or sets a value indicating whether requests are counted and "/metrics" can be scraped.</summary>
    public bool MetricsEnabled { get; set; } = true;

    /// <summary>Gets or sets the bearer token of the scraper.</summary>
    public string? MetricsToken { get; set; }

    /// <summary>Gets the addresses and CIDR ranges that may scrape without a token.</summary>
    public IList<string> MetricsAllowedIps { get; } = [];

    /// <summary>Gets the addresses that replace the built-in ones, by connector key.</summary>
    public IDictionary<string, string> ConnectorUrls { get; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
