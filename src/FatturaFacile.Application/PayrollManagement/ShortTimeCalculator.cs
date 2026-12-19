// <copyright file="ShortTimeCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Calculates the short-time work compensation of an employee for a month: 80 percent of the wage of the hours of work lost, on a
/// monthly salary capped to the insured maximum. The waiting period and the maximum number of hours of the authorities are not applied.
/// </summary>
public static class ShortTimeCalculator
{
    /// <summary>The share of the wage that is compensated, in percent.</summary>
    public const decimal CompensationRatePercent = 80m;

    /// <summary>The highest monthly salary the compensation is based on (the insured annual maximum of 148 200 over twelve months).</summary>
    public const decimal MaximumMonthlySalary = 12_350m;

    private const decimal Hundred = 100m;

    /// <summary>Calculates the compensation.</summary>
    /// <param name="baseMonthlySalary">The monthly salary of the employee.</param>
    /// <param name="input">The hours of the month; the missing ones count as zero.</param>
    /// <returns>The compensation; none when the employee did not consent.</returns>
    public static ShortTimeResult Calculate(decimal baseMonthlySalary, ShortTimeEmployeeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var target = input.TargetHours ?? 0m;
        var insured = Math.Min(Math.Max(0m, baseMonthlySalary) + (input.RegularAllowances ?? 0m), MaximumMonthlySalary);
        var hourly = target > 0m ? insured / target : 0m;
        if (input.Consented != true)
        {
            return new ShortTimeResult(FrontierDecimals.Round(insured), 0m, FrontierDecimals.Round(hourly, 4), 0m);
        }

        var lost = target - (input.WorkedHours ?? 0m) - (input.AbsenceHours ?? 0m) - (input.OvertimeHours ?? 0m);
        lost = FrontierDecimals.Round(Math.Clamp(lost, 0m, target));
        var compensation = FrontierDecimals.Round(lost * hourly * CompensationRatePercent / Hundred);
        return new ShortTimeResult(FrontierDecimals.Round(insured), lost, FrontierDecimals.Round(hourly, 4), compensation);
    }
}
