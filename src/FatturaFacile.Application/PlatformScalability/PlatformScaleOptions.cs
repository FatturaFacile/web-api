// <copyright file="PlatformScaleOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Settings of the background tasks and datasets (section "PlatformScalability").</summary>
public sealed class PlatformScaleOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "PlatformScalability";

    /// <summary>Gets or sets the largest page of a dataset.</summary>
    public int MaxPageSize { get; set; } = 200;

    /// <summary>Gets or sets the most rows of one synchronous stream.</summary>
    public int MaxSyncRows { get; set; } = 200_000;

    /// <summary>Gets or sets the most pending or running tasks of a tenant.</summary>
    public int MaxQueuedTasks { get; set; } = 50;

    /// <summary>Gets or sets the most rows listed in an import error report.</summary>
    public int MaxErrorRows { get; set; } = 1000;

    /// <summary>Gets or sets how many days a finished task and its files are kept.</summary>
    public int RetentionDays { get; set; } = 30;

    /// <summary>Gets or sets after how many minutes a running task is considered abandoned.</summary>
    public int StaleMinutes { get; set; } = 60;

    /// <summary>Gets the limits by plan code; the configuration may override or add plans.</summary>
    public IDictionary<string, PlanLimits> Plans { get; } = new Dictionary<string, PlanLimits>(StringComparer.OrdinalIgnoreCase)
    {
        ["default"] = new(),
        ["starter"] = new() { ApiRequestsPerMinute = 300, ApiRequestsPerUserPerMinute = 120, ConcurrentHeavyJobs = 1, MaxBatchRows = 5_000, MaxPayloadKb = 2_048, MaxExportRows = 100_000 },
        ["business"] = new() { ApiRequestsPerMinute = 900, ConcurrentHeavyJobs = 3 },
        ["enterprise"] = new() { ApiRequestsPerMinute = 3000, ApiRequestsPerUserPerMinute = 600, ConcurrentHeavyJobs = 6, MaxBatchRows = 500_000, MaxPayloadKb = 51_200, MaxExportRows = 10_000_000 },
    };
}
