// <copyright file="SelfBillingMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Exact decimals of the self-billing: quantities and prices at four places, rates and amounts at two, half away from zero.</summary>
public static class SelfBillingMath
{
    /// <summary>A quantity or unit price.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value at four places.</returns>
    public static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>An amount or rate.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value at two places.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>An amount or rate as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value with two decimals.</returns>
    public static string Text2(decimal value) => Amount(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>A quantity or unit price as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value with four decimals.</returns>
    public static string Text4(decimal value) => Quantity(value).ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>
    /// The totals by VAT rate: the taxable amount of a rate (and nature) is the sum of the line amounts, and the VAT is
    /// computed once on that sum, as the summary block of an electronic invoice requires.
    /// </summary>
    /// <param name="lines">Rate, nature and net amount of each line.</param>
    /// <param name="legalReference">The legal reference of lines without VAT.</param>
    /// <returns>The totals.</returns>
    public static SelfBillingTotals Totals(IEnumerable<(decimal Rate, string? Nature, decimal Net)> lines, string? legalReference)
    {
        var groups = lines
            .GroupBy(l => (Rate: Amount(l.Rate), Nature: Amount(l.Rate) == 0m ? l.Nature : null))
            .OrderBy(g => g.Key.Rate)
            .ThenBy(g => g.Key.Nature, StringComparer.Ordinal)
            .Select(g => (g.Key.Rate, g.Key.Nature, Taxable: Amount(g.Sum(l => Amount(l.Net)))))
            .Select(g => (g.Rate, g.Nature, g.Taxable, Tax: Amount(g.Taxable * g.Rate / 100m)))
            .ToList();
        var net = groups.Sum(g => g.Taxable);
        var tax = groups.Sum(g => g.Tax);
        return new SelfBillingTotals(
            net,
            tax,
            net + tax,
            [.. groups.Select(g => new SelfBillingVatDto(Text2(g.Rate), g.Nature, g.Nature is null ? null : legalReference, Text2(g.Taxable), Text2(g.Tax)))]);
    }
}
