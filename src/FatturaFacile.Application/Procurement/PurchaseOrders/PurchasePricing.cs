// <copyright file="PurchasePricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The deterministic arithmetic of a purchase order line (Laravel "PurchasePricingService"): cascading commercial
/// discounts, dual unit of measure and foreign currency. The intermediate factor keeps ten decimals (truncated as bcmath
/// does) and only the stored amounts are rounded, so a price per carton and a price per base unit never drift apart.
/// </summary>
public static class PurchasePricing
{
    /// <summary>
    /// The decimal places of the intermediate factors.
    /// </summary>
    public const int FactorScale = 10;

    /// <summary>
    /// The most discount steps a line accepts.
    /// </summary>
    public const int MaxCascadeSteps = 6;

    /// <summary>
    /// Validates a cascade such as 20 + 10 + 5: every step is a percentage from 0 to 100; zero steps are dropped.
    /// </summary>
    /// <param name="steps">The discount steps, or <see langword="null"/> for none.</param>
    /// <returns>The steps with a discount, rounded to four decimals.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A step is not a percentage.</exception>
    public static IReadOnlyList<decimal> NormalizeCascade(IReadOnlyList<decimal>? steps)
    {
        if (steps is null)
        {
            return [];
        }

        var normalized = new List<decimal>(steps.Count);
        for (var index = 0; index < steps.Count; index++)
        {
            var step = steps[index];
            if (step is < 0m or > ProcurementLimits.MaxPercent)
            {
                throw ProcurementErrors.RuleViolation(
                    "discount_cascade." + index.ToString(CultureInfo.InvariantCulture),
                    "Discount step " + (index + 1).ToString(CultureInfo.InvariantCulture) + " must be a percentage between 0 and 100.");
            }

            if (step > 0m)
            {
                normalized.Add(ProcurementDecimal.Round(step, 4));
            }
        }

        return normalized;
    }

    /// <summary>
    /// Computes the multiplier left by a cascade: 20 + 10 + 5 leaves 0.8 x 0.9 x 0.95 = 0.684.
    /// </summary>
    /// <param name="steps">The normalized steps.</param>
    /// <returns>The factor.</returns>
    public static decimal CascadeFactor(IReadOnlyList<decimal> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        var factor = 1m;
        foreach (var step in steps)
        {
            factor = Truncate(factor * (1m - Truncate(step / 100m)));
        }

        return factor;
    }

    /// <summary>
    /// Computes the single percentage equal to a cascade (20 + 10 + 5 is 31.6 percent).
    /// </summary>
    /// <param name="steps">The normalized steps.</param>
    /// <returns>The percentage, rounded to four decimals.</returns>
    public static decimal EffectivePercent(IReadOnlyList<decimal> steps) =>
        ProcurementDecimal.Round(Truncate((1m - CascadeFactor(steps)) * 100m), 4);

    /// <summary>
    /// Computes the net amount of a line: quantity x gross unit price x cascade, rounded once.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="grossUnitPrice">The unit price before the discounts.</param>
    /// <param name="steps">The normalized steps.</param>
    /// <returns>The net amount, rounded to two decimals.</returns>
    public static decimal LineNet(decimal quantity, decimal grossUnitPrice, IReadOnlyList<decimal> steps) =>
        ProcurementDecimal.Round(Truncate(Truncate(quantity * grossUnitPrice) * CascadeFactor(steps)));

    /// <summary>
    /// Computes the unit price after a cascade.
    /// </summary>
    /// <param name="grossUnitPrice">The unit price before the discounts.</param>
    /// <param name="steps">The normalized steps.</param>
    /// <returns>The unit price, rounded to four decimals.</returns>
    public static decimal NetUnitPrice(decimal grossUnitPrice, IReadOnlyList<decimal> steps) =>
        ProcurementDecimal.Round(Truncate(grossUnitPrice * CascadeFactor(steps)), 4);

    /// <summary>
    /// Computes the tax of a net amount.
    /// </summary>
    /// <param name="net">The net amount.</param>
    /// <param name="taxRate">The tax rate in percent.</param>
    /// <returns>The tax, rounded to two decimals.</returns>
    public static decimal Tax(decimal net, decimal taxRate) => ProcurementDecimal.Round(net * taxRate / 100m);

    /// <summary>
    /// Reads the factor that turns one order unit (carton, roll) into base stock units (kg, metres).
    /// </summary>
    /// <param name="factor">The factor, or <see langword="null"/> for one.</param>
    /// <returns>The factor, rounded to six decimals.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The factor is not greater than zero.</exception>
    public static decimal ConversionFactor(decimal? factor)
    {
        var value = ProcurementDecimal.Round(factor ?? 1m, 6);
        return value > 0m
            ? value
            : throw ProcurementErrors.RuleViolation("uom_conversion_factor", "The unit of measure conversion factor must be greater than zero.");
    }

    /// <summary>
    /// Converts an order quantity to base units.
    /// </summary>
    /// <param name="orderQuantity">The quantity in order units.</param>
    /// <param name="factor">The conversion factor.</param>
    /// <returns>The quantity in base units, rounded to four decimals.</returns>
    public static decimal ToBase(decimal orderQuantity, decimal factor) => ProcurementDecimal.Round(Truncate(orderQuantity * factor), 4);

    /// <summary>
    /// Computes the price of one base unit given the price of one order unit.
    /// </summary>
    /// <param name="unitPrice">The price of one order unit.</param>
    /// <param name="factor">The conversion factor.</param>
    /// <returns>The price of one base unit, rounded to six decimals.</returns>
    public static decimal PricePerBaseUnit(decimal unitPrice, decimal factor) => ProcurementDecimal.Round(Truncate(unitPrice / factor), 6);

    /// <summary>
    /// Converts a document-currency amount to the company currency.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="rate">The company-currency units per one unit of the document currency.</param>
    /// <returns>The amount in the company currency, rounded to two decimals.</returns>
    public static decimal ToCompanyCurrency(decimal amount, decimal rate) => ProcurementDecimal.Round(Truncate(amount * rate));

    private static decimal Truncate(decimal value) => decimal.Round(value, FactorScale, MidpointRounding.ToZero);
}
