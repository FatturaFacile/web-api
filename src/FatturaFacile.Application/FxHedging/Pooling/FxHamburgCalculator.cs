// <copyright file="FxHamburgCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// The Hamburg scalar method (saldo scalare amburghese) on the intercompany current account of a participant (Laravel "HamburgScalarCalculator"): the
/// balance is kept by value date, every interval between two movements yields a number = balance x days / 100, credit numbers (numeri creditori) for
/// a positive balance and debit numbers (numeri debitori) for a negative one. Interest = numbers x annual rate (%) / divisor (360 for ACT/360 and
/// 30/360, 365 for ACT/365). A positive balance means the participant lends to the pool (lending rate), a negative one that it borrows (borrowing rate).
/// </summary>
public static class FxHamburgCalculator
{
    private const decimal Hundred = 100m;
    private const int NumberDecimals = 4;
    private const int ThirtyDay = 30;
    private const int ThirtyMonth = 30;
    private const int ThirtyYear = 360;

    /// <summary>Gets the divisor of the interest formula.</summary>
    /// <param name="convention">The day count convention.</param>
    /// <returns>365 for ACT/365, otherwise 360.</returns>
    public static decimal Divisor(string convention) => string.Equals(convention, FxDayCountConventions.Act365, StringComparison.Ordinal) ? 365m : 360m;

    /// <summary>Counts the days from a day up to, but not including, another one.</summary>
    /// <param name="convention">The day count convention.</param>
    /// <param name="from">The first day.</param>
    /// <param name="toExclusive">The day the count stops at.</param>
    /// <returns>The days, never negative.</returns>
    public static int Days(string convention, DateOnly from, DateOnly toExclusive)
    {
        if (!string.Equals(convention, FxDayCountConventions.Thirty360, StringComparison.Ordinal))
        {
            return Math.Max(0, toExclusive.DayNumber - from.DayNumber);
        }

        var d1 = Math.Min(ThirtyDay, from.Day);
        var d2 = toExclusive.Day;
        if (d2 == 31 && d1 == ThirtyDay)
        {
            d2 = ThirtyDay;
        }

        return Math.Max(0, ((toExclusive.Year - from.Year) * ThirtyYear) + ((toExclusive.Month - from.Month) * ThirtyMonth) + (d2 - d1));
    }

    /// <summary>Builds the statement of a period.</summary>
    /// <param name="movements">The movements in booking order; the last movement of a day sets the balance of that day.</param>
    /// <param name="openingBalance">The balance the day before the period.</param>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="convention">The day count convention.</param>
    /// <param name="creditRatePercent">The lending rate, in percent.</param>
    /// <param name="debitRatePercent">The borrowing rate, in percent.</param>
    /// <returns>The statement.</returns>
    public static FxScalarResult Statement(
        IReadOnlyList<FxScalarMovement> movements,
        decimal openingBalance,
        DateOnly from,
        DateOnly to,
        string convention,
        decimal creditRatePercent,
        decimal debitRatePercent)
    {
        ArgumentNullException.ThrowIfNull(movements);
        var end = to.AddDays(1);
        var points = new List<(DateOnly Date, decimal Balance)> { (from, openingBalance) };
        foreach (var movement in movements)
        {
            if (movement.ValueDate <= from)
            {
                points[0] = (from, movement.BalanceAfter);
            }
            else if (movement.ValueDate <= to)
            {
                points.Add((movement.ValueDate, movement.BalanceAfter));
            }
        }

        var intervals = new List<FxScalarInterval>();
        var creditor = 0m;
        var debtor = 0m;
        for (var i = 0; i < points.Count; i++)
        {
            var start = points[i].Date;
            var stop = i + 1 < points.Count ? points[i + 1].Date : end;
            var days = Days(convention, start, stop);
            if (days == 0)
            {
                continue;
            }

            var balance = points[i].Balance;
            var numbers = balance * days / Hundred;
            var side = "none";
            if (balance > 0m)
            {
                side = "credit";
                creditor += numbers;
            }
            else if (balance < 0m)
            {
                side = "debit";
                debtor += Math.Abs(numbers);
            }

            intervals.Add(new FxScalarInterval(start, stop.AddDays(-1), days, FxFormat.Money(balance), FxFormat.Round(numbers, NumberDecimals), side));
        }

        var divisor = Divisor(convention);
        var credit = FxFormat.Money(creditor * creditRatePercent / divisor);
        var debit = FxFormat.Money(debtor * debitRatePercent / divisor);
        return new FxScalarResult(
            intervals,
            FxFormat.Round(creditor, NumberDecimals),
            FxFormat.Round(debtor, NumberDecimals),
            credit,
            debit,
            FxFormat.Money(credit - debit),
            FxFormat.Money(points[^1].Balance));
    }
}
