// <copyright file="TravelPerDiemCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// The per-diem arithmetic, free of the database: the hours away on each day of a trip and the allowance of a day from a rate
/// row. A day counts in full from the full-day threshold of the rate, in half from the half-day threshold and not at all below
/// it. The deductions for the meals and the lodging the employer provided reduce the allowance and, with the same proportion,
/// the tax-free threshold. A rate without a tax-free threshold is entirely tax free.
/// </summary>
public static class TravelPerDiemCalculator
{
    private const int MinutesPerDay = 1440;
    private const int MinutesPerHour = 60;
    private const decimal Hundred = 100m;

    /// <summary>
    /// The hours the employee is away on every calendar day of the trip. Without a departure time the first day counts from
    /// midnight, without a return time the last day to midnight.
    /// </summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="departureTime">The departure time (HH:mm), if any.</param>
    /// <param name="returnTime">The return time (HH:mm), if any.</param>
    /// <returns>The hours of every day, in calendar order.</returns>
    public static IReadOnlyList<KeyValuePair<DateOnly, decimal>> HoursPerDay(DateOnly start, DateOnly end, string? departureTime, string? returnTime)
    {
        var departure = Minutes(departureTime) ?? 0;
        var back = Minutes(returnTime) ?? MinutesPerDay;
        if (start == end)
        {
            return [new(start, Hours(Math.Max(0, back - departure)))];
        }

        var days = new List<KeyValuePair<DateOnly, decimal>>();
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            var minutes = MinutesPerDay;
            if (day == start)
            {
                minutes -= departure;
            }
            else if (day == end)
            {
                minutes = back;
            }

            days.Add(new(day, Hours(minutes)));
        }

        return days;
    }

    /// <summary>The share of the daily amount a day counts for: 1 from the full-day threshold, 0.5 from the half-day threshold, otherwise 0.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="hoursAway">The hours away.</param>
    /// <returns>The factor.</returns>
    public static decimal DayFactor(TravelPerDiemRate rate, decimal hoursAway)
    {
        ArgumentNullException.ThrowIfNull(rate);
        return hoursAway switch
        {
            _ when hoursAway >= rate.FullDayMinHours => 1m,
            _ when hoursAway >= rate.HalfDayMinHours => 0.5m,
            _ => 0m,
        };
    }

    /// <summary>The share of the daily amount the meals and the lodging of the employer take away, never above 100.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="provided">The meals and lodging provided.</param>
    /// <returns>The percentage.</returns>
    public static decimal DeductionPercent(TravelPerDiemRate rate, TravelProvidedMeals provided)
    {
        ArgumentNullException.ThrowIfNull(rate);
        ArgumentNullException.ThrowIfNull(provided);
        var percent = 0m;
        if (provided.Lodging)
        {
            percent += rate.LodgingDeductionPercent;
        }

        if (provided.Breakfast)
        {
            percent += rate.BreakfastDeductionPercent;
        }

        var meals = (provided.Lunch ? 1 : 0) + (provided.Dinner ? 1 : 0);
        percent += rate.MealDeductionPercent * (rate.DeductEachMeal ? meals : Math.Min(1, meals));
        return Math.Min(Hundred, percent);
    }

    /// <summary>Calculates the allowance of one day.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="hoursAway">The hours away.</param>
    /// <param name="provided">The meals and lodging provided.</param>
    /// <returns>The calculation.</returns>
    public static TravelPerDiemLine CalculateDay(TravelPerDiemRate rate, decimal hoursAway, TravelProvidedMeals provided)
    {
        ArgumentNullException.ThrowIfNull(rate);
        var factor = DayFactor(rate, hoursAway);
        var gross = TravelRules.Money(rate.DailyAmount * factor);
        var percent = DeductionPercent(rate, provided);
        var deduction = Percentage(gross, percent);
        var amount = gross - deduction;
        var taxFree = rate.TaxFreeDailyAmount is { } threshold
            ? Math.Min(amount, Percentage(TravelRules.Money(threshold * factor), Hundred - percent))
            : amount;
        return new TravelPerDiemLine(hoursAway, factor, gross, deduction, amount, taxFree, amount - taxFree);
    }

    private static decimal Percentage(decimal amount, decimal percent) => TravelRules.Money(amount * percent / Hundred);

    private static decimal Hours(int minutes) => Math.Truncate(minutes * 100m / MinutesPerHour) / 100m;

    private static int? Minutes(string? time) =>
        time is { Length: 5 } && TimeOnly.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? (parsed.Hour * MinutesPerHour) + parsed.Minute
            : null;
}
