// <copyright file="RebateRunPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Works out the period of an accrual run (Laravel "SupplierAccrualRunService::periodFor").
/// </summary>
public static class RebateRunPeriods
{
    private const int MonthsInQuarter = 3;

    /// <summary>Gets the period that ends at a date for the accrual frequency of an agreement.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="end">The last day of the period.</param>
    /// <param name="customStart">The first day of a custom period, or <see langword="null"/>.</param>
    /// <returns>The first and the last day of the period, never before the start of the agreement.</returns>
    public static (DateOnly Start, DateOnly End) For(RebateAgreement agreement, DateOnly end, DateOnly? customStart)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        var start = agreement.AccrualFrequency switch
        {
            RebateAccrualFrequencies.Quarterly => new DateOnly(end.Year, ((end.Month - 1) / MonthsInQuarter * MonthsInQuarter) + 1, 1),
            RebateAccrualFrequencies.Custom => customStart ?? agreement.StartsOn,
            _ => new DateOnly(end.Year, end.Month, 1),
        };
        return (start < agreement.StartsOn ? agreement.StartsOn : start, end);
    }
}
