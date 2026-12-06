// <copyright file="PaymentScheduleCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// Splits an amount into due dates according to a payment term (Laravel "PaymentScheduler").
/// </summary>
public static class PaymentScheduleCalculator
{
    /// <summary>
    /// Computes the schedule: one entry per installment (or a single entry for the whole amount when the term has none);
    /// each due date is the base date plus the days, moved to the end of the month for an end-of-month term; amounts are
    /// rounded to two decimals and the last entry absorbs the rounding difference.
    /// </summary>
    /// <param name="term">The payment term.</param>
    /// <param name="installments">The installments of the term, in any order.</param>
    /// <param name="amount">The amount to split.</param>
    /// <param name="baseDate">The date the days count from.</param>
    /// <returns>The schedule.</returns>
    public static PaymentSchedule Compute(PaymentTerm term, IEnumerable<PaymentTermInstallment> installments, decimal amount, DateOnly baseDate)
    {
        ArgumentNullException.ThrowIfNull(term);
        ArgumentNullException.ThrowIfNull(installments);

        var shares = installments.OrderBy(i => i.Sequence).Select(i => (i.Percent, i.Days)).ToList();
        if (shares.Count == 0)
        {
            shares.Add((100m, term.Days));
        }

        var entries = new List<PaymentScheduleEntry>(shares.Count);
        var allocated = 0m;
        for (var index = 0; index < shares.Count; index++)
        {
            var (percent, days) = shares[index];
            var isLast = index == shares.Count - 1;
            var share = isLast ? Round(amount - allocated) : Round(amount * percent / 100m);
            allocated += share;
            entries.Add(new PaymentScheduleEntry(index + 1, DueDate(baseDate, days, term.EndOfMonth), percent, share));
        }

        var discount = term.DiscountPercent is { } discountPercent && term.DiscountDays is { } discountDays
            ? new EarlyPaymentDiscount(discountPercent, discountDays, baseDate.AddDays(discountDays), Round(amount * discountPercent / 100m))
            : null;

        return new PaymentSchedule(amount, entries, discount);
    }

    private static DateOnly DueDate(DateOnly baseDate, int days, bool endOfMonth)
    {
        var due = baseDate.AddDays(days);
        return endOfMonth ? new DateOnly(due.Year, due.Month, DateTime.DaysInMonth(due.Year, due.Month)) : due;
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
