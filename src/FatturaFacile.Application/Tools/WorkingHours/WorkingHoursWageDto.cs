// <copyright file="WorkingHoursWageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The pay of the worked hours.</summary>
/// <param name="HourlyRate">The hourly rate.</param>
/// <param name="VacationPercent">The holiday compensation in percent.</param>
/// <param name="HolidayPercent">The public holiday supplement in percent.</param>
/// <param name="ThirteenthPercent">The 13th salary share in percent (0 when not paid).</param>
/// <param name="Base">Hours times rate.</param>
/// <param name="Vacation">The holiday compensation.</param>
/// <param name="Holiday">The public holiday supplement.</param>
/// <param name="Thirteenth">The 13th salary share, on base and supplements.</param>
/// <param name="Gross">The gross pay.</param>
/// <param name="EffectiveHourlyRate">The gross pay per worked hour.</param>
public sealed record WorkingHoursWageDto(
    decimal HourlyRate,
    decimal VacationPercent,
    decimal HolidayPercent,
    decimal ThirteenthPercent,
    decimal Base,
    decimal Vacation,
    decimal Holiday,
    decimal Thirteenth,
    decimal Gross,
    decimal EffectiveHourlyRate);
