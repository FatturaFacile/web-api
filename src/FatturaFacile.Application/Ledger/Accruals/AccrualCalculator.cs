// <copyright file="AccrualCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The deterministic multi-period accrual and deferral engine (Laravel "AccrualCalculator", Swiss CO 958b and Italian Art. 2423-bis
/// c.c. / OIC 18): exact inclusive calendar day counts and a largest-remainder (Hamilton) apportionment in integer cents, so the
/// parts of a multi-year split always add up to the exact total.
/// </summary>
public static class AccrualCalculator
{
    private const string Cost = "cost";
    private const string Revenue = "revenue";

    /// <summary>
    /// Counts the calendar days between two dates, both ends included.
    /// </summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The days, zero when the end is before the start.</returns>
    public static int InclusiveDays(DateOnly start, DateOnly end) => end < start ? 0 : end.DayNumber - start.DayNumber + 1;

    /// <summary>
    /// Counts the days of one range that overlap another range, both ends included.
    /// </summary>
    /// <param name="start">The first day of the range.</param>
    /// <param name="end">The last day of the range.</param>
    /// <param name="windowStart">The first day of the window.</param>
    /// <param name="windowEnd">The last day of the window.</param>
    /// <returns>The days of the overlap.</returns>
    public static int OverlapDays(DateOnly start, DateOnly end, DateOnly windowStart, DateOnly windowEnd) =>
        InclusiveDays(start > windowStart ? start : windowStart, end < windowEnd ? end : windowEnd);

    /// <summary>
    /// Infers the transitory classification (rateo or risconto, attivo or passivo) from the direction, the document date, the
    /// competence window and the fiscal window.
    /// </summary>
    /// <param name="start">The first day of the competence.</param>
    /// <param name="end">The last day of the competence.</param>
    /// <param name="fyStart">The first day of the fiscal window.</param>
    /// <param name="fyEnd">The last day of the fiscal window.</param>
    /// <param name="documentDate">The date of the document, if known.</param>
    /// <param name="direction">The direction: "cost" or "revenue".</param>
    /// <returns>The accrual type, or <see langword="null"/> when no transitory adjustment applies.</returns>
    public static string? InferClassification(DateOnly start, DateOnly end, DateOnly fyStart, DateOnly fyEnd, DateOnly? documentDate, string? direction)
    {
        if (!string.Equals(direction, Cost, StringComparison.Ordinal) && !string.Equals(direction, Revenue, StringComparison.Ordinal))
        {
            return null;
        }

        var isRevenue = string.Equals(direction, Revenue, StringComparison.Ordinal);

        // Recorded after the fiscal window, it is a rateo when the competence covers days inside the window; recorded on or before
        // its end, the share after the window is a risconto.
        var recordedAfter = documentDate is { } document && document > fyEnd;
        var applies = recordedAfter ? start <= fyEnd && end >= fyStart : end > fyEnd;
        return (applies, recordedAfter, isRevenue) switch
        {
            (false, _, _) => null,
            (true, true, true) => AccrualTypes.AccruedRevenue,
            (true, true, false) => AccrualTypes.AccruedExpense,
            (true, false, true) => AccrualTypes.DeferredRevenue,
            _ => AccrualTypes.PrepaidExpense,
        };
    }

    /// <summary>
    /// Computes the exact day ratios, the multi-year schedule, the amount recognised in the fiscal window and the amount of the
    /// transitory adjustment at its end.
    /// </summary>
    /// <param name="totalAmount">The total amount.</param>
    /// <param name="start">The first day of the competence.</param>
    /// <param name="end">The last day of the competence.</param>
    /// <param name="fyStart">The first day of the fiscal window.</param>
    /// <param name="fyEnd">The last day of the fiscal window, the cut-off.</param>
    /// <param name="documentDate">The date of the document, if known.</param>
    /// <param name="direction">The direction: "cost" or "revenue".</param>
    /// <param name="explicitType">The accrual type, when stated instead of inferred.</param>
    /// <returns>The calculation.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The figures of one competence split, as the Laravel calculator takes them.")]
    public static AccrualCalculation Calculate(
        decimal totalAmount,
        DateOnly start,
        DateOnly end,
        DateOnly fyStart,
        DateOnly fyEnd,
        DateOnly? documentDate = null,
        string? direction = null,
        string? explicitType = null)
    {
        var normalized = AccrualAmounts.Round2(totalAmount);
        var totalDays = InclusiveDays(start, end);
        var periodDays = OverlapDays(start, end, fyStart, fyEnd);
        var type = explicitType ?? InferClassification(start, end, fyStart, fyEnd, documentDate, direction);
        var slices = BuildYearSlices(start, end, fyStart, fyEnd);
        var cents = Allocate(normalized, totalDays, [.. slices.Select(s => s.Days)]);

        var schedule = new List<AccrualScheduleSlice>();
        var recognized = 0L;
        var future = 0L;
        var futureDays = 0;
        for (var index = 0; index < slices.Count; index++)
        {
            var slice = slices[index];
            if (slice.IsCurrentYear)
            {
                recognized += cents[index];
            }
            else if (slice.IsFuture)
            {
                future += cents[index];
                futureDays += slice.Days;
            }

            schedule.Add(new AccrualScheduleSlice(slice.Label, Day(slice.Start), Day(slice.End), slice.Days, CentsText(cents[index]), slice.IsCurrentYear, slice.IsFuture));
        }

        var (transitoryDays, transitoryCents) = type switch
        {
            AccrualTypes.AccruedRevenue or AccrualTypes.AccruedExpense => (periodDays, recognized),
            AccrualTypes.PrepaidExpense or AccrualTypes.DeferredRevenue => (futureDays, future),
            _ => (0, 0L),
        };

        return new AccrualCalculation(
            type,
            AccrualAmounts.Text(normalized),
            Day(start),
            Day(end),
            Day(fyEnd),
            Day(fyEnd.AddDays(1)),
            totalDays,
            periodDays,
            transitoryDays,
            CentsText(recognized),
            CentsText(transitoryCents),
            schedule);
    }

    private static string Day(DateOnly value) => LedgerDateFormat.Day(value);

    private static string CentsText(long cents)
    {
        var abs = Math.Abs(cents);
        return string.Create(CultureInfo.InvariantCulture, $"{(cents < 0 ? "-" : string.Empty)}{abs / 100}.{abs % 100:00}");
    }

    private static long[] Allocate(decimal total, int totalDays, IReadOnlyList<int> sliceDays)
    {
        var result = new long[sliceDays.Count];
        if (sliceDays.Count == 0 || totalDays <= 0)
        {
            return result;
        }

        var totalCents = (long)decimal.Truncate(total * 100m);
        var absolute = Math.Abs(totalCents);
        var remainders = new List<(int Index, long Remainder)>();
        var floorSum = 0L;
        for (var index = 0; index < sliceDays.Count; index++)
        {
            var numerator = absolute * sliceDays[index];
            result[index] = numerator / totalDays;
            remainders.Add((index, numerator % totalDays));
            floorSum += result[index];
        }

        var residual = absolute - floorSum;
        var ordered = remainders.OrderByDescending(r => r.Remainder).ThenBy(r => r.Index).ToList();
        for (var position = 0; position < residual && position < ordered.Count; position++)
        {
            result[ordered[position].Index]++;
        }

        return totalCents < 0 ? [.. result.Select(c => -c)] : result;
    }

    private static List<YearSlice> BuildYearSlices(DateOnly start, DateOnly end, DateOnly fyStart, DateOnly fyEnd)
    {
        if (end < start)
        {
            return [];
        }

        var isCalendarYear = fyStart is { Month: 1, Day: 1 } && fyEnd is { Month: 12, Day: 31 } && fyStart.Year == fyEnd.Year;
        return isCalendarYear ? BuildCalendarYearSlices(start, end, fyStart.Year) : BuildFiscalYearSlices(start, end, fyStart, fyEnd);
    }

    private static List<YearSlice> BuildFiscalYearSlices(DateOnly start, DateOnly end, DateOnly fyStart, DateOnly fyEnd)
    {
        var slices = new List<YearSlice>();
        var cursorStart = fyStart;
        var cursorEnd = fyEnd;
        while (cursorStart > start)
        {
            cursorEnd = cursorStart.AddDays(-1);
            cursorStart = cursorStart.AddYears(-1);
        }

        while (cursorStart <= end)
        {
            var overlapStart = start > cursorStart ? start : cursorStart;
            var overlapEnd = end < cursorEnd ? end : cursorEnd;
            if (overlapEnd >= overlapStart)
            {
                var label = cursorStart.Year == cursorEnd.Year
                    ? cursorStart.Year.ToString(CultureInfo.InvariantCulture)
                    : string.Create(CultureInfo.InvariantCulture, $"{cursorStart.Year}/{cursorEnd.Year % 100:00}");
                slices.Add(new YearSlice(label, overlapStart, overlapEnd, overlapEnd.DayNumber - overlapStart.DayNumber + 1, cursorStart == fyStart && cursorEnd == fyEnd, cursorStart > fyEnd));
            }

            cursorStart = cursorEnd.AddDays(1);
            cursorEnd = cursorStart.AddYears(1).AddDays(-1);
        }

        return slices;
    }

    private static List<YearSlice> BuildCalendarYearSlices(DateOnly start, DateOnly end, int targetYear)
    {
        var slices = new List<YearSlice>();
        for (var year = start.Year; year <= end.Year; year++)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = new DateOnly(year, 12, 31);
            var overlapStart = start > yearStart ? start : yearStart;
            var overlapEnd = end < yearEnd ? end : yearEnd;
            slices.Add(new YearSlice(year.ToString(CultureInfo.InvariantCulture), overlapStart, overlapEnd, overlapEnd.DayNumber - overlapStart.DayNumber + 1, year == targetYear, year > targetYear));
        }

        return slices;
    }

    private sealed record YearSlice(string Label, DateOnly Start, DateOnly End, int Days, bool IsCurrentYear, bool IsFuture);
}
