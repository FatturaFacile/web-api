// <copyright file="BillDiscountCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The bank terms of a presentation list (Laravel "BillDiscountCalculator"). Bank days are the days from the presentation to the
/// maturity plus the value days of the bank.
/// </summary>
public static class BillDiscountCalculator
{
    private const int SwissBasis = 365;
    private const int CommercialBasis = 360;

    /// <summary>Gets the bank days of an effect.</summary>
    /// <param name="presentation">The presentation date.</param>
    /// <param name="due">The maturity.</param>
    /// <param name="valueDays">The value days.</param>
    /// <returns>The days.</returns>
    public static int BankDays(DateOnly presentation, DateOnly due, int valueDays) =>
        Math.Max(0, due.DayNumber - presentation.DayNumber) + Math.Max(0, valueDays);

    /// <summary>Gets the day basis of the interest: 365 for Swiss francs, 360 otherwise.</summary>
    /// <param name="currency">The currency.</param>
    /// <returns>The basis.</returns>
    public static int DayBasis(string currency) => string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase) ? SwissBasis : CommercialBasis;

    /// <summary>
    /// Quotes one effect. Discount: interest on the nominal. SBF: interest on the advance. After collection: commissions only,
    /// nothing is credited. Cheque deposit: the nominal less the commissions.
    /// </summary>
    /// <param name="type">The list type.</param>
    /// <param name="nominal">The amount of the effect.</param>
    /// <param name="due">The maturity.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="terms">The bank terms.</param>
    /// <returns>The quote.</returns>
    public static EffectQuote Quote(string type, decimal nominal, DateOnly due, string currency, ListTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var days = BankDays(terms.PresentationDate, due, terms.ValueDays);
        var commission = Round(nominal * terms.CommissionPercentage / 100m) + Round(terms.CommissionFixedPerEffect);
        switch (type)
        {
            case ListTypes.AfterCollection:
                return new EffectQuote(0m, days, 0m, commission, 0m);
            case ListTypes.CheckDeposit:
                return new EffectQuote(0m, Math.Max(0, terms.ValueDays), 0m, commission, nominal - commission);
            default:
                var exposure = string.Equals(type, ListTypes.SubjectToCollection, StringComparison.Ordinal)
                    ? Round(nominal * terms.AdvancePercentage / 100m)
                    : nominal;
                var interest = Round(exposure * terms.DiscountRatePercentage * days / (100m * DayBasis(currency)));
                return new EffectQuote(exposure, days, interest, commission, exposure - interest - commission);
        }
    }

    /// <summary>Gets the value date of a cheque deposit.</summary>
    /// <param name="deposit">The deposit date.</param>
    /// <param name="valueDays">The value days.</param>
    /// <returns>The value date.</returns>
    public static DateOnly ValueDate(DateOnly deposit, int valueDays) => deposit.AddDays(Math.Max(0, valueDays));

    private static decimal Round(decimal value) => StampDutyCalculator.Round(value);
}
