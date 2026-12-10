// <copyright file="QuoteMarginSimulator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Discount and margin what-if on the lines of a quote, never saved (Laravel "QuoteMarginSimulator"): the global discount that
/// reaches a target margin percentage or a target total price, or the effect of a given discount percentage.
/// </summary>
public static class QuoteMarginSimulator
{
    private const decimal Hundred = 100m;
    private const decimal Cent = 0.01m;

    /// <summary>
    /// Simulates a mode on the lines of a quote.
    /// </summary>
    /// <param name="lines">The lines the customer pays for.</param>
    /// <param name="mode">The mode, one of <see cref="QuoteSimulationModes"/>.</param>
    /// <param name="value">The percentage or the price asked.</param>
    /// <param name="surchargeAmount">The surcharge on the quote.</param>
    /// <param name="setupCost">The setup cost of the quote.</param>
    /// <returns>The current and the simulated figures.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The mode is not supported.</exception>
    public static QuoteSimulationDto Simulate(IReadOnlyList<MarginLine> lines, string mode, decimal value, decimal surchargeAmount, decimal setupCost)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var header = new MarginHeader(0m, surchargeAmount, setupCost);
        var current = MarginCalculator.Calculate(lines, header).Totals;
        var discount = DiscountFor(mode, value, current);
        var simulated = MarginCalculator.Calculate(lines, header with { GlobalDiscountPercent = discount }).Totals;
        return new QuoteSimulationDto(mode, current, simulated, discount, Achievable(mode, value, simulated, discount));
    }

    private static decimal DiscountFor(string mode, decimal value, MarginTotals current)
    {
        var surcharge = current.SurchargeAmount;
        var lineNet = current.NetTotal - surcharge;
        return mode switch
        {
            QuoteSimulationModes.DiscountPercent => Clamp(value),
            QuoteSimulationModes.TargetMarginPercent => DiscountForNet(lineNet, MinZero(NetForMargin(current.CostTotal, value) - surcharge)),
            QuoteSimulationModes.TargetTotalPrice => DiscountForNet(lineNet, MinZero(value - surcharge)),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "The simulation mode is not supported."),
        };
    }

    private static decimal MinZero(decimal value) => value < 0m ? 0m : value;

    private static decimal NetForMargin(decimal cost, decimal marginPercent)
    {
        var divisor = 1m - (marginPercent / Hundred);
        return divisor <= 0m ? 0m : cost / divisor;
    }

    private static decimal DiscountForNet(decimal currentNet, decimal wantedNet) =>
        currentNet <= 0m || wantedNet >= currentNet ? 0m : Clamp((1m - (wantedNet / currentNet)) * Hundred);

    private static decimal Clamp(decimal percent) => MarginCalculator.Round2(Math.Clamp(percent, 0m, Hundred));

    private static bool Achievable(string mode, decimal value, MarginTotals simulated, decimal discount) =>
        mode switch
        {
            QuoteSimulationModes.TargetMarginPercent => simulated.MarginPercent is { } margin && margin >= MarginCalculator.Round2(value - Cent),
            QuoteSimulationModes.TargetTotalPrice => simulated.NetTotal <= MarginCalculator.Round2(value + Cent),
            _ => discount < Hundred,
        };
}
