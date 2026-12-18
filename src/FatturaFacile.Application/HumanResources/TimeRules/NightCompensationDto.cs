// <copyright file="NightCompensationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The night work compensation of an employee for a period, with the balance of the year so far.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="YtdNightShifts">The days with night work so far.</param>
/// <param name="IsRegularNightWorker">Whether the employee is a regular night worker.</param>
/// <param name="CompensationMode">The compensation mode.</param>
/// <param name="PeriodNightMinutes">The night minutes of the period.</param>
/// <param name="TimeCompensationMinutes">The compensatory rest earned by the period (regular night workers).</param>
/// <param name="CashSupplementMinutes">The night minutes of the period the cash supplement is paid on (occasional night workers).</param>
/// <param name="YtdAccruedRestMinutes">The compensatory rest accrued so far.</param>
/// <param name="YtdTakenRestMinutes">The compensatory rest taken so far.</param>
/// <param name="YtdRemainingRestMinutes">The compensatory rest still to take.</param>
public sealed record NightCompensationDto(
    int Year,
    int YtdNightShifts,
    bool IsRegularNightWorker,
    string CompensationMode,
    int PeriodNightMinutes,
    int TimeCompensationMinutes,
    int CashSupplementMinutes,
    int YtdAccruedRestMinutes,
    int YtdTakenRestMinutes,
    int YtdRemainingRestMinutes);
