// <copyright file="ConnectorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Observability;

/// <summary>The current view of a connector.</summary>
public sealed record ConnectorDto
{
    /// <summary>Gets the key.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the translation key of the name.</summary>
    public required string NameCode { get; init; }

    /// <summary>Gets the country.</summary>
    public required string Country { get; init; }

    /// <summary>Gets the group.</summary>
    public required string Group { get; init; }

    /// <summary>Gets the state.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the availability of 24 hours, percent.</summary>
    [JsonPropertyName("uptime_24h")]
    public double Uptime24H { get; init; }

    /// <summary>Gets the availability of 7 days, percent.</summary>
    [JsonPropertyName("uptime_7d")]
    public double Uptime7D { get; init; }

    /// <summary>Gets the average latency in milliseconds.</summary>
    public int? AvgLatencyMs { get; init; }

    /// <summary>Gets the last latency in milliseconds.</summary>
    public int? LastLatencyMs { get; init; }

    /// <summary>Gets the instant of the last probe.</summary>
    public DateTime? LastCheckedAt { get; init; }

    /// <summary>Gets the failure of the last probe; platform administrators only.</summary>
    public string? LastError { get; init; }

    /// <summary>Gets the days of certificate left; platform administrators only.</summary>
    public int? TlsDaysRemaining { get; init; }

    /// <summary>Gets the maintenance announcement.</summary>
    public string? MaintenanceMessage { get; init; }

    /// <summary>Gets the states of the last 24 hours.</summary>
    public required IReadOnlyList<ConnectorBucketDto> History { get; init; }
}
