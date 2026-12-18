// <copyright file="AttMonthTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The totals of a month.</summary>
public sealed record AttMonthTotalsDto
{
    /// <summary>Gets the scheduled minutes.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the worked minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the break minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the difference to the scheduled minutes.</summary>
    public int DeltaFlextimeMinutes { get; init; }

    /// <summary>Gets the contractual overtime.</summary>
    public int UeberstundenMinutes { get; init; }

    /// <summary>Gets the statutory overtime.</summary>
    public int UeberzeitMinutes { get; init; }

    /// <summary>Gets the Italian overtime.</summary>
    public int ItalianOvertimeMinutes { get; init; }

    /// <summary>Gets the night minutes.</summary>
    public int NightMinutes { get; init; }

    /// <summary>Gets the Sunday and holiday minutes.</summary>
    public int SundayHolidayMinutes { get; init; }

    /// <summary>Gets the meal vouchers.</summary>
    public int MealVouchers { get; init; }

    /// <summary>Gets the days with findings.</summary>
    public int AnomalyDays { get; init; }
}
