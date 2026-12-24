// <copyright file="TaxLegalInterest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Day-by-day simple interest (Laravel "DayCountInterestCalculator"), split at every calendar year and at every change of the rate. Interest
/// accrues from the day after the start up to and including the end.
/// </summary>
public static class TaxLegalInterest
{
    /// <summary>Computes the interest of a principal.</summary>
    /// <param name="principal">The principal.</param>
    /// <param name="from">The day the principal was due.</param>
    /// <param name="to">The day it is paid.</param>
    /// <param name="rates">The rates.</param>
    /// <returns>The total and the breakdown by year.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">No rate covers a day.</exception>
    public static (decimal Total, IReadOnlyList<TaxInterestYearDto> Years) Compute(decimal principal, DateOnly from, DateOnly to, IReadOnlyList<TaxLegalInterestRate> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        var exact = new List<(TaxInterestSegmentDto Segment, decimal Exact)>();
        var day = from.AddDays(1);
        while (principal > 0m && day <= to)
        {
            var rate = rates.FirstOrDefault(r => day >= r.ValidFrom && (r.ValidTo == null || day <= r.ValidTo))
                ?? throw TaxPaymentErrors.InterestRateMissing(day);
            var end = new DateOnly(day.Year, 12, 31);
            end = end < to ? end : to;
            end = rate.ValidTo is { } last && last < end ? last : end;
            var days = end.DayNumber - day.DayNumber + 1;
            var daysInYear = DateTime.IsLeapYear(day.Year) ? 366 : 365;
            var amount = principal * rate.AnnualPercent * days / (100m * daysInYear);
            exact.Add((new TaxInterestSegmentDto(day.Year, day, end, days, daysInYear, rate.AnnualPercent, Round(amount)), amount));
            day = end.AddDays(1);
        }

        IReadOnlyList<TaxInterestYearDto> years =
        [
            .. exact.GroupBy(e => e.Segment.Year).Select(g => new TaxInterestYearDto(g.Key, g.Sum(e => e.Segment.Days), Round(g.Sum(e => e.Exact)), [.. g.Select(e => e.Segment)])),
        ];
        return (Round(exact.Sum(e => e.Exact)), years);
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
