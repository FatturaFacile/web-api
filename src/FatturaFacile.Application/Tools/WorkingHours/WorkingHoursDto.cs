// <copyright file="WorkingHoursDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The result of a timesheet.</summary>
/// <param name="From">The first day of the period.</param>
/// <param name="To">The last day of the period.</param>
/// <param name="Days">Every day of the period.</param>
/// <param name="TotalMinutes">The worked minutes.</param>
/// <param name="TotalDecimalHours">The worked hours as a decimal number.</param>
/// <param name="DaysWorked">The counted days.</param>
/// <param name="HolidayCount">The public holidays from Monday to Friday in the period.</param>
/// <param name="TargetMinutes">The contractual minutes; <see langword="null"/> without contractual hours.</param>
/// <param name="BalanceMinutes">Worked minus target: positive for overtime.</param>
/// <param name="Wage">The pay; <see langword="null"/> without an hourly rate.</param>
public sealed record WorkingHoursDto(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<WorkingHoursDayDto> Days,
    int TotalMinutes,
    decimal TotalDecimalHours,
    int DaysWorked,
    int HolidayCount,
    int? TargetMinutes,
    int? BalanceMinutes,
    WorkingHoursWageDto? Wage);
