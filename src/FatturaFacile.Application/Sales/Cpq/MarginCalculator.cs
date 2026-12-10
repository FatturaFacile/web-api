// <copyright file="MarginCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Industrial cost, net selling price and gross operating margin of quote lines and of the whole quote (Laravel
/// "MarginCalculator"). Per line: list total = quantity x unit price, net = list total less the line discount, cost = quantity
/// x (unit cost + labor cost) x cost exchange rate. At quote level the global discount applies to the sum of the net lines, a
/// surcharge and a one-off setup cost are added, and the margin percentage is (net - cost) / net x 100. A net price of zero
/// has no percentage instead of a division by zero; a margin below zero is reported as it is.
/// </summary>
public static class MarginCalculator
{
    private const decimal Hundred = 100m;
    private const int Decimals = 2;

    /// <summary>
    /// Rounds an amount to two decimals, half away from zero.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal value) => Math.Round(value, Decimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets the margin as a percentage of the net price, or null when the net price is zero.
    /// </summary>
    /// <param name="margin">The margin amount.</param>
    /// <param name="net">The net price.</param>
    /// <returns>The percentage rounded to two decimals, or null.</returns>
    public static decimal? MarginPercent(decimal margin, decimal net) => net == 0m ? null : Round2(margin * Hundred / net);

    /// <summary>
    /// Calculates the figures of the lines and of the quote.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="header">The quote-level figures.</param>
    /// <returns>The result.</returns>
    public static MarginResult Calculate(IReadOnlyList<MarginLine> lines, MarginHeader? header = null)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var quote = header ?? MarginHeader.None;
        var results = new List<MarginLineResult>(lines.Count);
        var list = 0m;
        var lineNet = 0m;
        var cost = 0m;
        foreach (var line in lines)
        {
            var figures = Evaluate(line);
            results.Add(figures.Result);
            list += figures.List;
            lineNet += figures.Net;
            cost += figures.Cost;
        }

        var globalPercent = ClampPercent(quote.GlobalDiscountPercent);
        var globalDiscount = lineNet * globalPercent / Hundred;
        var surcharge = Math.Max(0m, quote.SurchargeAmount);
        var net = lineNet - globalDiscount + surcharge;
        var totalCost = cost + Math.Max(0m, quote.SetupCost);
        var margin = net - totalCost;
        return new MarginResult(
            results,
            new MarginTotals(
                Round2(list),
                Round2(list - lineNet),
                Round2(globalPercent),
                Round2(globalDiscount),
                Round2(surcharge),
                Round2(net),
                Round2(totalCost),
                Round2(margin),
                MarginPercent(margin, net)));
    }

    /// <summary>
    /// Calculates the figures of one line.
    /// </summary>
    /// <param name="margin">The line.</param>
    /// <returns>The figures.</returns>
    public static MarginLineResult ForLine(MarginLine margin)
    {
        ArgumentNullException.ThrowIfNull(margin);
        return Evaluate(margin).Result;
    }

    private static decimal ClampPercent(decimal value) => Math.Clamp(value, 0m, Hundred);

    private static LineFigures Evaluate(MarginLine line)
    {
        var rate = line.CostExchangeRate is { } given && given != 0m ? given : 1m;
        var percent = ClampPercent(line.DiscountPercentage);
        var unitCost = (line.UnitCost + line.LaborCost) * rate;
        var list = line.Quantity * line.UnitPrice;
        var net = list - (list * percent / Hundred);
        var cost = line.Quantity * unitCost;
        var margin = net - cost;
        var result = new MarginLineResult(Round2(list), Round2(percent), Round2(net), Round2(cost), Round2(margin), MarginPercent(margin, net));
        return new LineFigures(result, list, net, cost);
    }

    private sealed record LineFigures(MarginLineResult Result, decimal List, decimal Net, decimal Cost);
}
