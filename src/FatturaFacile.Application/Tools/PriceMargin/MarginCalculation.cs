// <copyright file="MarginCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>
/// The margin and markup arithmetic. The discounted price and the largest discount are derived from the unrounded price, and
/// the largest discount is rounded down, so applying it never sells below cost.
/// </summary>
public static class MarginCalculation
{
    private const decimal Hundred = 100m;

    /// <summary>Calculates the figures of a validated input.</summary>
    /// <param name="input">The input.</param>
    /// <returns>The result.</returns>
    public static MarginResultDto Calculate(MarginInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var cost = input.Cost.GetValueOrDefault();
        var value = input.Value.GetValueOrDefault();
        var rate = input.VatRate.GetValueOrDefault();
        var price = input.Mode switch
        {
            MarginModes.Markup => cost * (1m + (value / Hundred)),
            MarginModes.Margin => cost / (1m - (value / Hundred)),
            _ => value,
        };
        var discount = input.DiscountPercent.GetValueOrDefault();

        return new MarginResultDto(
            ToolCountries.CurrencyOf(input.Country),
            Block(cost, price, rate),
            discount > 0m ? Block(cost, price * (1m - (discount / Hundred)), rate) : null,
            price > cost ? Math.Floor((price - cost) / price * Hundred * Hundred) / Hundred : null);
    }

    private static MarginBlockDto Block(decimal cost, decimal exactPrice, decimal rate)
    {
        var price = ToolAmounts.Round(exactPrice);
        var profit = ToolAmounts.Round(price - cost);
        var vat = ToolAmounts.Round(price * rate / Hundred);
        return new MarginBlockDto(
            price,
            profit,
            cost > 0m ? ToolAmounts.Round(profit / cost * Hundred) : null,
            price > 0m ? ToolAmounts.Round(profit / price * Hundred) : null,
            vat,
            price + vat);
    }
}
