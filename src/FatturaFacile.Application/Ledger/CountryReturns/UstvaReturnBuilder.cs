// <copyright file="UstvaReturnBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Application.Ledger.CountryReturns.CountryVatReturnFactory;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Fills the German advance VAT return (UStVA). No Laravel source was available, so the Kennzahlen are designed from the form: 81
/// and 86 (taxable supplies at 19 and 7 percent, with their tax), 35 (the other rates), 41 (tax-exempt supplies), 66 (input tax),
/// 39 (credit set against the prepayment) and 83 (the remaining prepayment, negative for a credit).
/// </summary>
public static class UstvaReturnBuilder
{
    private const decimal StandardRate = 19m;
    private const decimal ReducedRate = 7m;

    /// <summary>
    /// Builds the return.
    /// </summary>
    /// <param name="figures">The VAT of the period.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="credit">The credit that is set against the prepayment (box 39).</param>
    /// <returns>The return.</returns>
    public static CountryVatReturnDto Build(CountryVatFigures figures, string currency, decimal credit)
    {
        ArgumentNullException.ThrowIfNull(figures);
        var standard = figures.OutputAt(StandardRate);
        var reduced = figures.OutputAt(ReducedRate);
        var other = figures.OutputOther(StandardRate, ReducedRate);
        var exempt = figures.OutputExempt();
        CountryVatReturnBoxDto[] boxes =
        [
            Box("81", "Taxable supplies at 19 percent: base and tax", standard.Tax, StandardRate, standard.Base),
            Box("86", "Taxable supplies at 7 percent: base and tax", reduced.Tax, ReducedRate, reduced.Base),
            Box("35", "Taxable supplies at other rates: base and tax", other.Tax, rate: null, other.Base),
            Box("41", "Tax-exempt supplies with input tax deduction", 0m, rate: null, exempt.Base),
            Box("66", "Deductible input tax", figures.InputTax, rate: null, figures.InputBase),
            Box("39", "Credit set against the prepayment", credit),
            Box("83", "Remaining VAT prepayment (negative for a credit)", figures.OutputTax - figures.InputTax - credit),
        ];
        return Create(CountryVatForms.Ustva, figures, currency, credit, boxes, []);
    }
}
