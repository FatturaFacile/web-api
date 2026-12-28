// <copyright file="LiquidityProjector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Builds the daily cash buckets. The uncertainty comes from the collection of the receivables: the pessimistic path collects every
/// invoice at its latest date, the expected path at its expected date and the optimistic path at its earliest. Payables, recurring
/// items and statutory events are certain. A date on or before today falls on the first day; a date after the horizon is ignored.
/// </summary>
public static class LiquidityProjector
{
    private const int Bands = 3;

    /// <summary>Projects the cash.</summary>
    /// <param name="input">The data.</param>
    /// <returns>One bucket for each day of the horizon.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static IReadOnlyList<DailyProjectionDto> Project(ProjectionInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.HorizonDays < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "The horizon must be at least one day.");
        }

        var factor = 1m + (input.WhatIf.RevenueGrowthPercentage / 100m);
        var days = input.HorizonDays + 1;
        var inflows = new decimal[Bands][];
        for (var band = 0; band < Bands; band++)
        {
            inflows[band] = new decimal[days];
        }

        var outflows = new decimal[days];
        foreach (var receivable in input.Receivables)
        {
            var dates = new[] { receivable.Latest, receivable.Expected, receivable.Earliest };
            for (var band = 0; band < Bands; band++)
            {
                if (DayIndex(input, dates[band], input.WhatIf.GlobalCustomerDelayShiftDays) is { } day)
                {
                    inflows[band][day] += receivable.Amount * factor;
                }
            }
        }

        foreach (var payable in input.Payables)
        {
            if (DayIndex(input, payable.Date, input.WhatIf.SupplierPaymentExtensionDays) is { } day)
            {
                outflows[day] += payable.Amount;
            }
        }

        foreach (var item in input.Recurring)
        {
            if (DayIndex(input, item.Date, 0) is not { } day)
            {
                continue;
            }

            if (!item.IsInflow)
            {
                outflows[day] += item.Amount;
                continue;
            }

            for (var band = 0; band < Bands; band++)
            {
                inflows[band][day] += item.Amount * factor;
            }
        }

        return Buckets(input, inflows, outflows);
    }

    private static List<DailyProjectionDto> Buckets(ProjectionInput input, decimal[][] inflows, decimal[] outflows)
    {
        var statutory = input.Statutory
            .Select(e => (Day: DayIndex(input, DateOnly.ParseExact(e.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture), 0), Event: e))
            .Where(e => e.Day is not null)
            .ToLookup(e => e.Day!.Value, e => e.Event);
        var dailyRate = Math.Max(0m, input.WhatIf.InterestRateDelta) / 100m / 365m;
        var balances = new[] { input.StartingCash, input.StartingCash, input.StartingCash };
        var buckets = new List<DailyProjectionDto>(input.HorizonDays);
        for (var day = 1; day <= input.HorizonDays; day++)
        {
            var events = statutory[day].ToList();
            var total = events.Sum(e => e.Amount);
            var costs = new decimal[Bands];
            for (var band = 0; band < Bands; band++)
            {
                costs[band] = balances[band] < 0m ? -balances[band] * dailyRate : 0m;
                balances[band] += inflows[band][day] - outflows[day] - total - costs[band];
            }

            var outflow = Money(outflows[day]);
            buckets.Add(new DailyProjectionDto
            {
                Date = input.Today.AddDays(day).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Inflows = new BandDto(Money(inflows[0][day]), Money(inflows[1][day]), Money(inflows[2][day])),
                Outflows = new BandDto(outflow, outflow, outflow),
                StatutoryOutflows = events,
                StatutoryTotal = Money(total),
                FinancingCost = new BandDto(Money(costs[0]), Money(costs[1]), Money(costs[2])),
                Balance = new BandDto(Money(balances[0]), Money(balances[1]), Money(balances[2])),
            });
        }

        return buckets;
    }

    private static int? DayIndex(ProjectionInput input, DateOnly date, int shiftDays)
    {
        var day = Math.Max(1, date.DayNumber + shiftDays - input.Today.DayNumber);
        return day > input.HorizonDays ? null : day;
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
