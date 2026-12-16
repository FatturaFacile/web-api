// <copyright file="InterestCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Late-payment interest to the cent (Laravel "InterestCalculator"). Interest runs for every day after the due date up to and
/// including the calculation date, so a due date of 1 January and a calculation date of 11 January count 10 days. The period is cut
/// wherever the rate changes (the ECB reference rate of D.Lgs. 231/2002 changes every semester) and, on the actual/actual basis, at the
/// turn of the year. Each piece is principal x rate x days / denominator at ten decimals; the sum is rounded once, half away from zero.
/// </summary>
public static class InterestCalculator
{
    private const int Scale = 10;

    /// <summary>Rounds an amount to the cent, half away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    /// <summary>Calculates the interest of a principal.</summary>
    /// <param name="principal">The principal.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="asOf">The calculation date.</param>
    /// <param name="basis">The day-count basis.</param>
    /// <param name="periods">The rate periods.</param>
    /// <param name="contractualRate">The contractual rate in percent, charged when higher than the period rate.</param>
    /// <returns>The interest and its breakdown.</returns>
    /// <exception cref="BusinessRuleViolationException">The basis is unknown or no rate period covers a day of the interest.</exception>
    public static InterestResult Calculate(decimal principal, DateOnly dueDate, DateOnly asOf, string basis, IReadOnlyList<InterestRatePeriod> periods, decimal? contractualRate)
    {
        ArgumentNullException.ThrowIfNull(basis);
        ArgumentNullException.ThrowIfNull(periods);
        if (!InterestBases.All.Contains(basis, StringComparer.Ordinal))
        {
            throw DebtCollectionErrors.InvalidInterestBasis(basis);
        }

        var cursor = dueDate.AddDays(1);
        if (principal <= 0m || cursor > asOf)
        {
            return new InterestResult(0m, 0, LatestRate(periods, asOf, contractualRate), basis, []);
        }

        var total = 0m;
        var days = 0;
        var segments = new List<InterestSegment>();
        while (cursor <= asOf)
        {
            var period = PeriodOn(periods, cursor);
            var rate = contractualRate is { } agreed && agreed > period.Rate ? agreed : period.Rate;
            var segmentEnd = SegmentEnd(periods, period, cursor, asOf, basis);
            var count = segmentEnd.DayNumber - cursor.DayNumber + 1;
            var piece = Math.Round(principal * (rate / 100m) * count / Denominator(basis, cursor), Scale, MidpointRounding.AwayFromZero);
            total += piece;
            days += count;
            segments.Add(new InterestSegment(cursor, segmentEnd, count, rate, Round2(piece)));
            cursor = segmentEnd.AddDays(1);
        }

        return new InterestResult(Round2(total), days, LatestRate(periods, asOf, contractualRate), basis, segments);
    }

    private static DateOnly SegmentEnd(IReadOnlyList<InterestRatePeriod> periods, InterestRatePeriod period, DateOnly cursor, DateOnly asOf, string basis)
    {
        var end = asOf;
        if (period.To is { } closes && closes < end)
        {
            end = closes;
        }

        if (NextPeriodStart(periods, cursor) is { } next && next.AddDays(-1) < end)
        {
            end = next.AddDays(-1);
        }

        var endOfYear = new DateOnly(cursor.Year, 12, 31);
        if (string.Equals(basis, InterestBases.ActualActual, StringComparison.Ordinal) && endOfYear < end)
        {
            end = endOfYear;
        }

        return end;
    }

    private static decimal Denominator(string basis, DateOnly day) => basis switch
    {
        InterestBases.Actual360 => 360m,
        InterestBases.ActualActual => DateTime.IsLeapYear(day.Year) ? 366m : 365m,
        _ => 365m,
    };

    private static bool Covers(InterestRatePeriod period, DateOnly day) => period.From <= day && (period.To is null || period.To >= day);

    private static InterestRatePeriod PeriodOn(IReadOnlyList<InterestRatePeriod> periods, DateOnly day)
    {
        InterestRatePeriod? found = null;
        foreach (var period in periods.Where(p => Covers(p, day)))
        {
            if (found is null || period.From > found.From)
            {
                found = period;
            }
        }

        return found ?? throw DebtCollectionErrors.NoInterestRate(day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static DateOnly? NextPeriodStart(IReadOnlyList<InterestRatePeriod> periods, DateOnly day)
    {
        DateOnly? next = null;
        foreach (var period in periods.Where(p => p.From > day))
        {
            if (next is null || period.From < next)
            {
                next = period.From;
            }
        }

        return next;
    }

    private static decimal LatestRate(IReadOnlyList<InterestRatePeriod> periods, DateOnly day, decimal? contractualRate)
    {
        var rate = 0m;
        var covered = periods.Where(p => Covers(p, day)).OrderByDescending(p => p.From).FirstOrDefault();
        if (covered is not null)
        {
            rate = covered.Rate;
        }
        else if (periods.Count > 0)
        {
            rate = periods[^1].Rate;
        }

        return contractualRate is { } agreed && agreed > rate ? agreed : rate;
    }
}
