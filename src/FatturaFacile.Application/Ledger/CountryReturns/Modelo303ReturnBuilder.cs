// <copyright file="Modelo303ReturnBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Application.Ledger.CountryReturns.CountryVatReturnFactory;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Fills the Spanish periodic VAT return (model 303). No Laravel source was available, so the casillas are designed from the form:
/// 01/03, 04/06 and 07/09 (base and accrued tax at 4, 10 and 21 percent), 27 (total accrued tax), 28/29 (base and deductible tax of
/// domestic purchases), 45 (total to deduct), 46 and 64 (result of the general regime), 67 (tax to offset from earlier periods) and 69
/// and 71 (result of the settlement, negative to offset or to refund).
/// </summary>
public static class Modelo303ReturnBuilder
{
    private const decimal SuperReducedRate = 4m;
    private const decimal ReducedRate = 10m;
    private const decimal GeneralRate = 21m;

    /// <summary>
    /// Builds the return.
    /// </summary>
    /// <param name="figures">The VAT of the period.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="credit">The tax to offset from earlier periods (casilla 67).</param>
    /// <returns>The return.</returns>
    public static CountryVatReturnDto Build(CountryVatFigures figures, string currency, decimal credit)
    {
        ArgumentNullException.ThrowIfNull(figures);
        return Create(CountryVatForms.Modelo303, figures, currency, credit, Boxes(figures, credit), Warnings(figures));
    }

    /// <summary>
    /// Builds the casillas of a period; the annual summary reuses them.
    /// </summary>
    /// <param name="figures">The VAT of the period.</param>
    /// <param name="credit">The tax to offset from earlier periods.</param>
    /// <returns>The casillas in the order of the form.</returns>
    public static IReadOnlyList<CountryVatReturnBoxDto> Boxes(CountryVatFigures figures, decimal credit)
    {
        ArgumentNullException.ThrowIfNull(figures);
        var low = figures.OutputAt(SuperReducedRate);
        var middle = figures.OutputAt(ReducedRate);
        var general = figures.OutputAt(GeneralRate);
        var balance = figures.OutputTax - figures.InputTax;
        return
        [
            Box("01", "Taxable base at 4 percent", low.Base, SuperReducedRate),
            Box("03", "Accrued tax at 4 percent", low.Tax, SuperReducedRate),
            Box("04", "Taxable base at 10 percent", middle.Base, ReducedRate),
            Box("06", "Accrued tax at 10 percent", middle.Tax, ReducedRate),
            Box("07", "Taxable base at 21 percent", general.Base, GeneralRate),
            Box("09", "Accrued tax at 21 percent", general.Tax, GeneralRate),
            Box("27", "Total accrued tax", figures.OutputTax),
            Box("28", "Base of the deductible domestic purchases", figures.InputBase),
            Box("29", "Deductible tax of the domestic purchases", figures.InputTax),
            Box("45", "Total tax to deduct", figures.InputTax),
            Box("46", "Result of the general regime", balance),
            Box("64", "Sum of results", balance),
            Box("67", "Tax to offset from earlier periods", credit),
            Box("69", "Result", balance - credit),
            Box("71", "Result of the settlement (negative to offset or to refund)", balance - credit),
        ];
    }

    /// <summary>
    /// Finds what the user should look at: operations at rates the form has no casilla for.
    /// </summary>
    /// <param name="figures">The VAT of the period.</param>
    /// <returns>The warnings.</returns>
    public static IReadOnlyList<string> Warnings(CountryVatFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        var other = figures.OutputOther(SuperReducedRate, ReducedRate, GeneralRate);
        return other.Base != 0m || other.Tax != 0m
            ? ["Operations at rates other than 4, 10 and 21 percent are only in the total of casilla 27."]
            : [];
    }
}
