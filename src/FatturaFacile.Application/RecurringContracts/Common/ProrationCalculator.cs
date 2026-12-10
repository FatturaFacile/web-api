// <copyright file="ProrationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// Prorates the price of a billing cycle when only part of it is billed (Laravel "ProrationCalculatorService::calculateProratedAmount").
/// Like the PHP "bcmath" functions, every quotient and product is truncated: the ratio to eight decimals, the amount to four.
/// </summary>
public static class ProrationCalculator
{
    private const int RatioScale = 8;
    private const int AmountScale = 4;
    private const int DaysPerThirtyDayMonth = 30;
    private const int DaysPerThirtyDayYear = 360;

    /// <summary>Gets the part of a cycle price that a period covers.</summary>
    /// <param name="fullPrice">The line subtotal of the whole cycle.</param>
    /// <param name="mode">The proration mode, see <see cref="ProrationModes"/>.</param>
    /// <param name="periodStart">The first day billed.</param>
    /// <param name="periodEnd">The last day billed.</param>
    /// <param name="cycleStart">The first day of the regular cycle.</param>
    /// <param name="cycleEnd">The last day of the regular cycle.</param>
    /// <returns>The prorated amount, truncated to four decimals.</returns>
    public static decimal Prorate(decimal fullPrice, string mode, DateOnly periodStart, DateOnly periodEnd, DateOnly cycleStart, DateOnly cycleEnd)
    {
        ArgumentNullException.ThrowIfNull(mode);
        return mode switch
        {
            ProrationModes.None => ContractAmounts.Truncate(fullPrice, AmountScale),
            _ when periodStart > periodEnd => 0m,
            _ when periodStart == cycleStart && periodEnd == cycleEnd => ContractAmounts.Truncate(fullPrice, AmountScale),
            ProrationModes.DailyExact => ByDays(fullPrice, periodStart, periodEnd, cycleStart, cycleEnd),
            ProrationModes.ThirtyDayMonth => ByThirtyDayMonth(fullPrice, periodStart, periodEnd),
            _ => ContractAmounts.Truncate(fullPrice, AmountScale),
        };
    }

    private static decimal ByDays(decimal fullPrice, DateOnly periodStart, DateOnly periodEnd, DateOnly cycleStart, DateOnly cycleEnd)
    {
        var actualDays = periodEnd.DayNumber - periodStart.DayNumber + 1;
        var cycleDays = cycleEnd.DayNumber - cycleStart.DayNumber + 1;
        if (cycleDays <= 0)
        {
            return 0m;
        }

        var ratio = ContractAmounts.Truncate((decimal)actualDays / cycleDays, RatioScale);
        return ContractAmounts.Truncate(fullPrice * ratio, AmountScale);
    }

    private static decimal ByThirtyDayMonth(decimal fullPrice, DateOnly periodStart, DateOnly periodEnd)
    {
        var firstDay = Math.Min(DaysPerThirtyDayMonth, periodStart.Day);
        var lastDay = Math.Min(DaysPerThirtyDayMonth, periodEnd.Day);
        if (periodEnd.Day >= 28 && periodEnd.Day == DateTime.DaysInMonth(periodEnd.Year, periodEnd.Month))
        {
            lastDay = DaysPerThirtyDayMonth;
        }

        var days = ((periodEnd.Year - periodStart.Year) * DaysPerThirtyDayYear)
            + ((periodEnd.Month - periodStart.Month) * DaysPerThirtyDayMonth)
            + (lastDay - firstDay) + 1;
        var ratio = ContractAmounts.Truncate((decimal)Math.Max(0, days) / DaysPerThirtyDayMonth, RatioScale);
        return ContractAmounts.Truncate(fullPrice * ratio, AmountScale);
    }
}
