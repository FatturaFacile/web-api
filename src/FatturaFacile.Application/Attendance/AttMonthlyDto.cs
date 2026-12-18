// <copyright file="AttMonthlyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The monthly timesheet of an employee.</summary>
public sealed record AttMonthlyDto
{
    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto Employee { get; init; } = new();

    /// <summary>Gets the rules of the employee.</summary>
    public AttProfileDto Profile { get; init; } = new();

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<AttMonthDayDto> Days { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public AttMonthTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the balances.</summary>
    public AttTimeBankLedgerDto TimeBank { get; init; } = new();

    /// <summary>Gets the closure of the month, when closed.</summary>
    public AttClosureDto? Closure { get; init; }
}
