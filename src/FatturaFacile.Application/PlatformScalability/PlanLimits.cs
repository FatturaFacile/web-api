// <copyright file="PlanLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The ceilings of a plan.</summary>
public sealed class PlanLimits
{
    /// <summary>Gets or sets the plan code.</summary>
    public string PlanCode { get; set; } = "default";

    /// <summary>Gets or sets the API requests per minute of the tenant.</summary>
    public int ApiRequestsPerMinute { get; set; } = 600;

    /// <summary>Gets or sets the API requests per minute of one user.</summary>
    public int ApiRequestsPerUserPerMinute { get; set; } = 300;

    /// <summary>Gets or sets the background tasks of one tenant that may run at once.</summary>
    public int ConcurrentHeavyJobs { get; set; } = 2;

    /// <summary>Gets or sets the most rows of one import.</summary>
    public int MaxBatchRows { get; set; } = 50_000;

    /// <summary>Gets or sets the largest request payload in kilobytes.</summary>
    [JsonPropertyName("max_payload_kb")]
    public int MaxPayloadKb { get; set; } = 10_240;

    /// <summary>Gets or sets the most rows of one export.</summary>
    public int MaxExportRows { get; set; } = 1_000_000;
}
