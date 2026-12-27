// <copyright file="SiemKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The indicators of the last 24 hours.</summary>
public sealed record SiemKpisDto
{
    /// <summary>Gets the open sessions.</summary>
    public int ActiveSessions { get; init; }

    /// <summary>Gets the failed sign-ins.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("failed_logins_24h")]
    public int FailedLogins { get; init; }

    /// <summary>Gets the alerts.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("security_alerts_24h")]
    public int SecurityAlerts { get; init; }

    /// <summary>Gets the brute force records.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("brute_force_24h")]
    public int BruteForce { get; init; }

    /// <summary>Gets the impossible travels.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("impossible_travel_24h")]
    public int ImpossibleTravel { get; init; }

    /// <summary>Gets the client errors.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("http_4xx_24h")]
    public int Http4xx { get; init; }

    /// <summary>Gets the server errors.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("http_5xx_24h")]
    public int Http5xx { get; init; }

    /// <summary>Gets the average failed requests per hour.</summary>
    public double ErrorsPerHour { get; init; }

    /// <summary>Gets the failed jobs.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("dead_letter_jobs_24h")]
    public int DeadLetterJobs { get; init; }
}
