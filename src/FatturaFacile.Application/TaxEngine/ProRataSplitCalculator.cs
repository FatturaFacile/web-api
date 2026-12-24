// <copyright file="ProRataSplitCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Allocates a supply across the rate intervals its service period crosses (Art. 115 MWSTG, AFC Info 19): the net amount is shared by time,
/// every part takes the rate of its days, the VAT is rounded per part (0.05 for francs) and the last part absorbs the rounding.
/// </summary>
public static class ProRataSplitCalculator
{
    /// <summary>Splits an amount.</summary>
    /// <param name="code">The code whose intervals apply.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day, not before the first.</param>
    /// <param name="netAmount">The net amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="method">The allocation method.</param>
    /// <returns>The allocation.</returns>
    public static ProRataDto Split(TaxCodeData code, DateOnly start, DateOnly end, decimal netAmount, string currency, string method)
    {
        ArgumentNullException.ThrowIfNull(code);
        var segments = Segments(code, start, end);
        var units = segments.ConvertAll(s => Units(s.Start, s.End, method));
        var totalUnits = units.Sum();
        var divisor = Math.Max(1, totalUnits);
        var total = Money(netAmount);
        var lines = new List<TaxLineDto>();
        var allocated = 0m;
        var exact = 0m;
        var vatSum = 0m;
        for (var index = 0; index < segments.Count; index++)
        {
            var (interval, from, to) = segments[index];
            var net = index == segments.Count - 1 ? total - allocated : Money(total * units[index] / divisor);
            allocated += net;
            var vat = RoundVat(net * interval.Rate / 100m, currency);
            exact += net * interval.Rate / 100m;
            vatSum += vat;
            lines.Add(new TaxLineDto(
                from,
                to,
                to.DayNumber - from.DayNumber + 1,
                units[index],
                Math.Round(units[index] * 100m / divisor, 4, MidpointRounding.AwayFromZero),
                code.Code,
                interval.Rate,
                net,
                vat,
                net + vat,
                interval.EstvFormCode,
                interval.SdiNaturaCode));
        }

        return new ProRataDto(
            segments.Count > 1,
            [.. segments.Skip(1).Select(s => s.Start)],
            method,
            totalUnits,
            total,
            vatSum,
            total + vatSum,
            Math.Round(vatSum - exact, 4, MidpointRounding.AwayFromZero),
            lines);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal RoundVat(decimal vat, string currency) =>
        string.Equals(currency, "CHF", StringComparison.Ordinal)
            ? Math.Round(Money(vat) * 20m, 0, MidpointRounding.AwayFromZero) / 20m
            : Money(vat);

    private static List<(TaxEngineVatRateInterval Interval, DateOnly Start, DateOnly End)> Segments(TaxCodeData code, DateOnly start, DateOnly end)
    {
        var segments = new List<(TaxEngineVatRateInterval, DateOnly, DateOnly)>();
        var cursor = start;
        while (cursor <= end)
        {
            var interval = code.IntervalAt(cursor) ?? throw TaxEngineErrors.NoRateForDate();
            var segmentEnd = interval.ValidTo is { } to && to < end ? to : end;
            segments.Add((interval, cursor, segmentEnd));
            if (segmentEnd == end)
            {
                break;
            }

            cursor = segmentEnd.AddDays(1);
        }

        return segments;
    }

    private static int Units(DateOnly start, DateOnly end, string method)
    {
        if (!string.Equals(method, TaxAllocationMethods.Month30, StringComparison.Ordinal))
        {
            return end.DayNumber - start.DayNumber + 1;
        }

        // European 30/360 over [start, end + 1 day): a full calendar month is 30 units.
        var exclusiveEnd = end.AddDays(1);
        return ((exclusiveEnd.Year - start.Year) * 360) + ((exclusiveEnd.Month - start.Month) * 30) + (Math.Min(30, exclusiveEnd.Day) - Math.Min(30, start.Day));
    }
}
