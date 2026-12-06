// <copyright file="SkontoCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The cash-discount engine (Skonto). The deadline is the document date plus the discount days; the discount is a percentage
/// of the open balance rounded to the cent, and only an invoice that was not paid yet can earn it: a partial payment, a
/// credit note or an expired deadline leave the standard amount.
/// </summary>
public static class SkontoCalculator
{
    /// <summary>
    /// Works out the discount of an item at a date.
    /// </summary>
    /// <param name="terms">The terms, or <see langword="null"/> when the item has none.</param>
    /// <param name="documentDate">The document date.</param>
    /// <param name="openAmount">The open balance.</param>
    /// <param name="isCreditNote">Whether the item is a credit note.</param>
    /// <param name="hasPayments">Whether the supplier was already paid something on the item.</param>
    /// <param name="asOf">The reference day.</param>
    /// <returns>The discount figures.</returns>
    public static SkontoResult Calculate(SkontoTerms? terms, DateOnly documentDate, decimal openAmount, bool isCreditNote, bool hasPayments, DateOnly asOf)
    {
        var standard = PayableMoney.Round(openAmount);
        if (terms?.IsUsable != true)
        {
            return new SkontoResult(Eligible: false, Percentage: null, DeadlineDate: null, DaysRemaining: null, SavingsAmount: 0m, standard, standard, TermsSource: null, NetDays: null);
        }

        var deadline = documentDate.AddDays(terms.Days);
        var remaining = deadline.DayNumber - asOf.DayNumber;
        var discount = PayableMoney.Round(standard * terms.Percentage / 100m);
        var canEarn = !isCreditNote && !hasPayments && remaining >= 0;
        var eligible = canEarn && standard > 0m && discount > 0m;
        var savings = eligible ? discount : 0m;
        return new SkontoResult(
            eligible,
            PayableMoney.Round(terms.Percentage),
            deadline,
            remaining,
            savings,
            PayableMoney.Round(standard - savings),
            standard,
            terms.Source,
            terms.NetDays);
    }
}
