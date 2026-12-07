// <copyright file="VatPeriodRange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The days a VAT settlement period covers: a month, a quarter or a half of a calendar year.
/// </summary>
/// <param name="PeriodType">The periodicity.</param>
/// <param name="Year">The year.</param>
/// <param name="Period">The number of the month, quarter or half.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record VatPeriodRange(string PeriodType, int Year, int Period, DateOnly From, DateOnly To)
{
    /// <summary>
    /// Gets the highest number a period of a type can have.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <returns>12 for monthly, 4 for quarterly, 2 for semiannual.</returns>
    public static int MaxPeriod(string periodType) => periodType switch
    {
        VatPeriodicities.Quarterly => 4,
        VatPeriodicities.Semiannual => 2,
        _ => 12,
    };

    /// <summary>
    /// Builds the range of a numbered calendar period.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <returns>The range, or <see langword="null"/> when the number does not exist for the type.</returns>
    public static VatPeriodRange? Calendar(string periodType, int year, int period)
    {
        if (period < 1 || period > MaxPeriod(periodType))
        {
            return null;
        }

        var months = 12 / MaxPeriod(periodType);
        var first = new DateOnly(year, ((period - 1) * months) + 1, 1);
        return new VatPeriodRange(periodType, year, period, first, first.AddMonths(months).AddDays(-1));
    }

    /// <summary>
    /// Builds the range of a fiscal period: it keeps the dates of the fiscal period and takes the number from its first day.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="fiscalPeriod">The fiscal period.</param>
    /// <returns>The range.</returns>
    public static VatPeriodRange FromFiscalPeriod(string periodType, FiscalPeriod fiscalPeriod)
    {
        ArgumentNullException.ThrowIfNull(fiscalPeriod);
        var start = fiscalPeriod.StartDate;
        var number = periodType switch
        {
            VatPeriodicities.Quarterly => ((start.Month - 1) / 3) + 1,
            VatPeriodicities.Semiannual => ((start.Month - 1) / 6) + 1,
            _ => start.Month,
        };
        return new VatPeriodRange(periodType, start.Year, number, start, fiscalPeriod.EndDate);
    }
}
