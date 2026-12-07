// <copyright file="Modelo390ReturnBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using static FatturaFacile.Application.Ledger.CountryReturns.CountryVatReturnFactory;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Fills the Spanish annual VAT summary (model 390). No Laravel source was available, so the summary is the casillas of model 303
/// over the whole year plus the result of each quarter ("T1" to "T4").
/// </summary>
public static class Modelo390ReturnBuilder
{
    /// <summary>
    /// The number of quarters of the year.
    /// </summary>
    public const int Quarters = 4;

    /// <summary>
    /// Builds the summary.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="quarters">The figures of the four quarters, in order.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <returns>The summary.</returns>
    /// <exception cref="ArgumentException">There are not four quarters.</exception>
    public static CountryVatReturnDto Build(int year, IReadOnlyList<CountryVatFigures> quarters, string currency)
    {
        ArgumentNullException.ThrowIfNull(quarters);
        if (quarters.Count != Quarters)
        {
            throw new ArgumentException("The annual summary needs the four quarters of the year.", nameof(quarters));
        }

        var annual = CountryVatFigures.Merge(new DateOnly(year, 1, 1), new DateOnly(year, 12, 31), [.. quarters]);
        List<CountryVatReturnBoxDto> boxes = [.. Modelo303ReturnBuilder.Boxes(annual, 0m)];
        for (var index = 0; index < quarters.Count; index++)
        {
            var number = (index + 1).ToString(CultureInfo.InvariantCulture);
            boxes.Add(Box("T" + number, "Result of quarter " + number, quarters[index].OutputTax - quarters[index].InputTax));
        }

        return Create(CountryVatForms.Modelo390, annual, currency, 0m, boxes, Modelo303ReturnBuilder.Warnings(annual));
    }
}
