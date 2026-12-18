// <copyright file="PayrollTimeDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>One day of the payroll view: the recorded minutes and, derived from them, the minutes the payroll reads.</summary>
public sealed record PayrollTimeDayDto
{
    /// <summary>Gets the local day.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the minutes as recorded: the working time evidence, never changed.</summary>
    public int RecordedMinutes { get; init; }

    /// <summary>Gets the minutes after tolerance and rounding.</summary>
    public int PayrollMinutes { get; init; }

    /// <summary>Gets the difference between the payroll and the recorded minutes.</summary>
    public int AdjustmentMinutes { get; init; }

    /// <summary>Gets the night work minutes.</summary>
    public int NightMinutes { get; init; }

    /// <summary>Gets the night allowance in minutes.</summary>
    public int NightAllowanceMinutes { get; init; }

    /// <summary>Gets the Sunday allowance in minutes.</summary>
    public int SundayAllowanceMinutes { get; init; }

    /// <summary>Gets the holiday allowance in minutes.</summary>
    public int HolidayAllowanceMinutes { get; init; }

    /// <summary>Gets the daily allowance, as a decimal text.</summary>
    public string DailyAllowanceAmount { get; init; } = "0";

    /// <summary>Gets the rule of the schedule group that was applied.</summary>
    public Guid? RuleId { get; init; }
}
