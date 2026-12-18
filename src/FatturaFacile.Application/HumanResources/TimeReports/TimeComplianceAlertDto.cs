// <copyright file="TimeComplianceAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>A violation of the legal working time rules found in a period.</summary>
public sealed record TimeComplianceAlertDto
{
    /// <summary>Gets the kind: rest_11h, weekly_48h_avg, break_missing or qualifying_break_missing.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the day (or the first day of the period) of the violation.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the hours measured, for the Italian rules.</summary>
    public decimal? ActualHours { get; init; }

    /// <summary>Gets the legal limit in hours, for the Italian rules.</summary>
    public decimal? LimitHours { get; init; }

    /// <summary>Gets the hours worked on the day, for the Swiss rules.</summary>
    public decimal? WorkedHours { get; init; }

    /// <summary>Gets the break the law requires, in minutes, for the Swiss rules.</summary>
    public int? RequiredBreakMinutes { get; init; }

    /// <summary>Gets the break taken, in minutes, for the Swiss rules.</summary>
    public int? ActualBreakMinutes { get; init; }

    /// <summary>Gets the qualifying break taken (30 minutes or more), in minutes, for the Swiss rules.</summary>
    public int? QualifyingBreakMinutes { get; init; }
}
