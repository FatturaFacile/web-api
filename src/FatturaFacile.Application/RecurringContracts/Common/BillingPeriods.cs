// <copyright file="BillingPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The billing cycles of a recurring contract (Laravel "ProrationCalculatorService::advancePeriod" and
/// "PeriodicBillingBatchProcessor::resolveBillingPeriod"): month ends are clamped, so a cycle that starts on the 31st ends on the
/// last day of the shorter month.
/// </summary>
public static class BillingPeriods
{
    private const int DefaultCustomDays = 30;
    private const int QuarterMonths = 3;
    private const int HalfYearMonths = 6;

    /// <summary>Gets the cycle that starts on a day.</summary>
    /// <param name="start">The first day of the cycle.</param>
    /// <param name="frequency">The billing cycle, see <see cref="BillingFrequencies"/>.</param>
    /// <param name="customIntervalDays">The length of a custom cycle in days.</param>
    /// <returns>The cycle.</returns>
    public static BillingPeriod Advance(DateOnly start, string frequency, int? customIntervalDays)
    {
        ArgumentNullException.ThrowIfNull(frequency);
        var anchor = start.Day;
        var end = frequency switch
        {
            BillingFrequencies.Quarterly => EndAfter(start.AddMonths(QuarterMonths), anchor),
            BillingFrequencies.SemiAnnual => EndAfter(start.AddMonths(HalfYearMonths), anchor),
            BillingFrequencies.Annual => EndAfter(start.AddYears(1), anchor),
            BillingFrequencies.CustomDays => start.AddDays(Math.Max(1, customIntervalDays ?? DefaultCustomDays) - 1),
            BillingFrequencies.Monthly => EndAfter(start.AddMonths(1), anchor),
            _ => start.AddMonths(1).AddDays(-1),
        };

        return new BillingPeriod(start, end, end.AddDays(1));
    }

    /// <summary>Gets the cycle a contract bills next: from its next billing day, or, in arrears, from the day after the last cycle.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The cycle.</returns>
    public static BillingPeriod Resolve(RecurringContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var start = string.Equals(contract.BillingTiming, BillingTimings.InArrears, StringComparison.Ordinal)
            ? contract.LastBilledDate?.AddDays(1) ?? contract.StartDate
            : contract.NextBillingDate;
        return Advance(start, contract.BillingFrequency, contract.CustomIntervalDays);
    }

    /// <summary>Writes the key that makes a cycle of a contract billable once.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="period">The cycle.</param>
    /// <returns>The key, "contract:{id}:{start}:{end}".</returns>
    public static string IdempotencyKey(Guid contractId, BillingPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return string.Create(CultureInfo.InvariantCulture, $"contract:{contractId:D}:{period.Start:yyyy-MM-dd}:{period.End:yyyy-MM-dd}");
    }

    private static DateOnly EndAfter(DateOnly shifted, int anchor)
    {
        var day = Math.Min(anchor, DateTime.DaysInMonth(shifted.Year, shifted.Month));
        return new DateOnly(shifted.Year, shifted.Month, day).AddDays(-1);
    }
}
