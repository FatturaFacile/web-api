// <copyright file="PayrollTimeTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The totals of a payroll view.</summary>
public sealed record PayrollTimeTotalsDto
{
    /// <summary>Gets the recorded minutes.</summary>
    public int RecordedMinutes { get; init; }

    /// <summary>Gets the minutes the payroll reads.</summary>
    public int PayrollMinutes { get; init; }

    /// <summary>Gets the night work minutes.</summary>
    public int NightMinutes { get; init; }

    /// <summary>Gets the night allowance minutes.</summary>
    public int NightAllowanceMinutes { get; init; }

    /// <summary>Gets the Sunday allowance minutes.</summary>
    public int SundayAllowanceMinutes { get; init; }

    /// <summary>Gets the holiday allowance minutes.</summary>
    public int HolidayAllowanceMinutes { get; init; }

    /// <summary>Gets the daily allowances, as a decimal text.</summary>
    public string DailyAllowanceAmount { get; init; } = "0.00";

    /// <summary>Gets a value indicating whether the user regularly works at night.</summary>
    public bool IsRegularNightWorker { get; init; }

    /// <summary>Gets how the night work is compensated: none, time or cash.</summary>
    public string NightCompensationMode { get; init; } = "none";

    /// <summary>Gets the compensation in time for the night work, in minutes.</summary>
    public int NightTimeCompensationMinutes { get; init; }

    /// <summary>Gets the cash supplement for the night work, in minutes.</summary>
    public int NightCashSupplementMinutes { get; init; }
}
