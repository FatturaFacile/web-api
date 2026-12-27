// <copyright file="SloReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The indicators of a component against its objective.</summary>
public sealed record SloReportDto
{
    /// <summary>Gets the component.</summary>
    public required string Component { get; init; }

    /// <summary>Gets the objective.</summary>
    public required SloObjectiveDto Objective { get; init; }

    /// <summary>Gets the availability in percent; <see langword="null"/> without data.</summary>
    public double? AvailabilityPercent { get; init; }

    /// <summary>Gets the share of fast requests in percent; <see langword="null"/> without data.</summary>
    public double? LatencyCompliancePercent { get; init; }

    /// <summary>Gets whether the latency objective is met.</summary>
    public bool? LatencyMet { get; init; }

    /// <summary>Gets the error budget.</summary>
    public required ErrorBudgetDto ErrorBudget { get; init; }

    /// <summary>Gets "meeting", "at_risk", "breached" or "no_data".</summary>
    public required string Status { get; init; }
}
