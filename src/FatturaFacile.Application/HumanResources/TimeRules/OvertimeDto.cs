// <copyright file="OvertimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The overtime of an employee by day, ISO week and rule.</summary>
public sealed record OvertimeDto
{
    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the first day, as yyyy-MM-dd.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day, as yyyy-MM-dd.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<OvertimeDayDto> Days { get; init; } = [];

    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<OvertimeWeekDto> Weeks { get; init; } = [];

    /// <summary>Gets the overtime of the period by rule.</summary>
    public IReadOnlyList<OvertimeBandDto> Totals { get; init; } = [];
}
