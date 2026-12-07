// <copyright file="Ca3ReturnBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Application.Ledger.CountryReturns.CountryVatReturnFactory;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Fills the French monthly VAT return (CA3). No Laravel source was available, so the lines are designed from the form: 01 (sales
/// and services), 08, 09, 9B and 11 (base and tax at 20, 5.5, 10 and 2.1 percent), 16 (total gross VAT), 19 (deductible VAT on goods
/// and services), 22 (credit carried over), 23 (total deductible VAT), 25 (VAT credit), 28 (net VAT due) and 32 (total to pay).
/// </summary>
public static class Ca3ReturnBuilder
{
    private const decimal NormalRate = 20m;
    private const decimal ReducedRate = 5.5m;
    private const decimal IntermediateRate = 10m;
    private const decimal SpecialRate = 2.1m;

    /// <summary>
    /// Builds the return.
    /// </summary>
    /// <param name="figures">The VAT of the period.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="credit">The VAT credit carried over from the previous return (line 22).</param>
    /// <returns>The return.</returns>
    public static CountryVatReturnDto Build(CountryVatFigures figures, string currency, decimal credit)
    {
        ArgumentNullException.ThrowIfNull(figures);
        var normal = figures.OutputAt(NormalRate);
        var reduced = figures.OutputAt(ReducedRate);
        var intermediate = figures.OutputAt(IntermediateRate);
        var special = figures.OutputAt(SpecialRate);
        var deductible = figures.InputTax + credit;
        var balance = figures.OutputTax - deductible;
        CountryVatReturnBoxDto[] boxes =
        [
            Box("01", "Sales, services and other taxable operations", figures.OutputBase),
            Box("08", "VAT at the normal rate of 20 percent: base and tax", normal.Tax, NormalRate, normal.Base),
            Box("09", "VAT at the reduced rate of 5.5 percent: base and tax", reduced.Tax, ReducedRate, reduced.Base),
            Box("9B", "VAT at the intermediate rate of 10 percent: base and tax", intermediate.Tax, IntermediateRate, intermediate.Base),
            Box("11", "VAT at the special rate of 2.1 percent: base and tax", special.Tax, SpecialRate, special.Base),
            Box("16", "Total gross VAT due", figures.OutputTax),
            Box("19", "Deductible VAT on goods and services", figures.InputTax),
            Box("22", "Credit of VAT carried over", credit),
            Box("23", "Total deductible VAT", deductible),
            Box("25", "VAT credit", balance < 0m ? -balance : 0m),
            Box("28", "Net VAT due", balance > 0m ? balance : 0m),
            Box("32", "Total to pay", balance > 0m ? balance : 0m),
        ];
        var other = figures.OutputOther(NormalRate, ReducedRate, IntermediateRate, SpecialRate);
        IReadOnlyList<string> warnings = other.Base != 0m || other.Tax != 0m
            ? ["Operations at rates other than 20, 5.5, 10 and 2.1 percent are only in the total of line 16."]
            : [];
        return Create(CountryVatForms.Ca3, figures, currency, credit, boxes, warnings);
    }
}
