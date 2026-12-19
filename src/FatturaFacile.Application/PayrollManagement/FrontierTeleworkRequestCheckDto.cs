// <copyright file="FrontierTeleworkRequestCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The check of a planned period of teleworking against the 25 % threshold.</summary>
public sealed record FrontierTeleworkRequestCheckDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year of the period.</summary>
    public int Year { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets a value indicating whether Saturdays and Sundays were counted.</summary>
    public bool IncludeWeekends { get; init; }

    /// <summary>Gets the days the period adds to the remote days.</summary>
    public double RequestedDays { get; init; }

    /// <summary>Gets a value indicating whether the period keeps the worker below the threshold.</summary>
    public bool Allowed { get; init; }

    /// <summary>Gets the level of the threshold after the period.</summary>
    public string Level { get; init; } = FrontierTeleworkLevels.Ok;

    /// <summary>Gets the position before the period.</summary>
    public FrontierTeleworkSummaryDto Current { get; init; } = new();

    /// <summary>Gets the position after the period.</summary>
    public FrontierTeleworkSummaryDto Projected { get; init; } = new();
}
