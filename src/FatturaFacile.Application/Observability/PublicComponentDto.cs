// <copyright file="PublicComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A component on the public status page.</summary>
public sealed record PublicComponentDto
{
    /// <summary>Gets the component key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the status: operational, degraded, outage or maintenance.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the availability over the objective window.</summary>
    public double? UptimePercent { get; init; }

    /// <summary>Gets the availability objective.</summary>
    public double SloTargetPercent { get; init; }

    /// <summary>Gets the standing against the objective.</summary>
    public string SloStatus { get; init; } = string.Empty;

    /// <summary>Gets the remaining error budget in percent.</summary>
    public double ErrorBudgetRemainingPercent { get; init; }

    /// <summary>Gets the daily availability, oldest first.</summary>
    public IReadOnlyList<PublicUptimeDayDto> History { get; init; } = [];
}
