// <copyright file="AttLaborInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>Everything the labour law evaluation needs to judge one working day, assembled by the application layer.</summary>
public sealed record AttLaborInput
{
    /// <summary>Gets the labour regime, CH or IT.</summary>
    public string Jurisdiction { get; init; } = AttJurisdictions.Switzerland;

    /// <summary>Gets the recording regime, null for Italy.</summary>
    public string? Regime { get; init; }

    /// <summary>Gets the work mode of the day.</summary>
    public string WorkMode { get; init; } = AttWorkModes.OnSiteOffice;

    /// <summary>Gets the worked minutes before the deduction of a missing mandatory break.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the minutes of break.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the first clock in, in UTC.</summary>
    public DateTime? FirstInAt { get; init; }

    /// <summary>Gets the end of the shift before this day, in UTC.</summary>
    public DateTime? PreviousShiftEndAt { get; init; }

    /// <summary>Gets a value indicating whether the shift has no clock out.</summary>
    public bool MissingClockOut { get; init; }

    /// <summary>Gets the net worked minutes of the earlier days of the same week.</summary>
    public int WeekMinutesBefore { get; init; }

    /// <summary>Gets the net worked minutes of the 119 days before this day (the Italian reference period of four months).</summary>
    public int RollingWindowMinutesBefore { get; init; }

    /// <summary>Gets the contractual week in minutes.</summary>
    public int WeeklyContractualMinutes { get; init; }

    /// <summary>Gets the legal weekly maximum in minutes (Switzerland).</summary>
    public int SwissMaxWeeklyLegalMinutes { get; init; }

    /// <summary>Gets a value indicating whether the missing mandatory break is deducted from the worked time.</summary>
    public bool AutoDeductMandatoryBreak { get; init; }

    /// <summary>Gets a value indicating whether the employee earns meal vouchers.</summary>
    public bool MealVoucherEligible { get; init; }

    /// <summary>Gets the minutes a day must last to earn a meal voucher.</summary>
    public int MealVoucherMinWorkedMinutes { get; init; }

    /// <summary>Gets a value indicating whether the employee is a cross-border commuter.</summary>
    public bool CrossBorderCommuter { get; init; }

    /// <summary>Gets the telework quota in percent.</summary>
    public decimal TeleworkMaxPercentage { get; init; }

    /// <summary>Gets the remote days of the year, this day included.</summary>
    public int TeleworkDaysYtd { get; init; }

    /// <summary>Gets the days with worked time of the year, this day included.</summary>
    public int WorkingDaysYtd { get; init; }

    /// <summary>Gets a value indicating whether an on-site punch was outside every geofence.</summary>
    public bool OutsideGeofence { get; init; }

    /// <summary>Gets the overtime minutes of the year before this day (Italy).</summary>
    public int YtdOvertimeMinutesBefore { get; init; }

    /// <summary>Gets the annual overtime cap in minutes.</summary>
    public int AnnualOvertimeCapMinutes { get; init; } = 15000;

    /// <summary>Gets the longest consecutive rest of the last seven days in minutes (Italy), null when unknown.</summary>
    public int? MaxConsecutiveRestMinutesLast7Days { get; init; }
}
