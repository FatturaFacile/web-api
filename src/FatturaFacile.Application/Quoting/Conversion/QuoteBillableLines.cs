// <copyright file="QuoteBillableLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// The lines to bill of an accepted quote (Laravel "QuoteBillableLines"): the products and services of the frozen snapshot
/// that the customer kept, priced for their selections.
/// </summary>
public static class QuoteBillableLines
{
    private const int PercentScale = 6;

    private const decimal Hundred = 100m;

    private const decimal HalfCent = 0.005m;

    /// <summary>
    /// Gets the lines of the accepted selection.
    /// </summary>
    /// <param name="quote">The quote revision.</param>
    /// <returns>The billable lines; empty without a frozen snapshot.</returns>
    public static IReadOnlyList<CpqBillableLine> Of(CpqQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (quote.FrozenSnapshot is not { } frozen)
        {
            return [];
        }

        var snapshot = QuoteJson.ReadSnapshot(frozen);
        var pricing = QuotePricingCalculator.Calculate(snapshot.Sections, snapshot.Lines, QuoteJson.ReadSelections(quote.CustomerSelections), snapshot.Header.HeaderDiscountPercent, QuoteSnapshotBuilder.RoundingStep(quote));
        var items = new List<CpqBillableLine>();
        foreach (var line in snapshot.Lines)
        {
            if (!CpqLineTypes.IsBillable(line.LineType) || !pricing.Lines.TryGetValue(line.Id, out var price) || !price.Included)
            {
                continue;
            }

            var unit = line.Quantity == 0m ? 0m : PricingMath.Truncate(price.Net / line.Quantity, 4);
            items.Add(new CpqBillableLine(line.ProductId, line.Description, line.Quantity, unit, line.TaxRate, line.Uom, price.Net));
        }

        return items;
    }

    /// <summary>
    /// Gets the lines of a down payment: the percentage of the net of each VAT rate.
    /// </summary>
    /// <param name="quote">The quote revision.</param>
    /// <param name="percent">The percentage of the net total, above 0 and up to 100.</param>
    /// <returns>One line for each VAT rate of the accepted selection.</returns>
    public static IReadOnlyList<CpqDownPaymentLine> DownPayment(CpqQuote quote, decimal percent)
    {
        ArgumentNullException.ThrowIfNull(quote);
        var byRate = new SortedDictionary<decimal, decimal>();
        foreach (var item in Of(quote))
        {
            byRate[item.TaxRate] = byRate.GetValueOrDefault(item.TaxRate) + item.Net;
        }

        var label = percent.ToString("0.####", CultureInfo.InvariantCulture);
        var lines = new List<CpqDownPaymentLine>();
        foreach (var (rate, net) in byRate)
        {
            var amount = PricingMath.Truncate(PricingMath.Truncate(PricingMath.Truncate(net * percent, PercentScale) / Hundred, PercentScale) + HalfCent, 2);
            lines.Add(new CpqDownPaymentLine("Down payment " + label + "% - quote " + quote.QuoteNumber, amount, rate));
        }

        return lines;
    }
}
