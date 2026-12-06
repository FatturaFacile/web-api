// <copyright file="MatchAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The amount rules shared by the matching of invoices (Laravel "InvoiceMatchingEngine" helpers).
/// </summary>
public static class MatchAmounts
{
    /// <summary>
    /// The largest percentage a run stores.
    /// </summary>
    public const decimal MaxPercent = 999.99m;

    /// <summary>
    /// Rounds a value to a scale, half away from zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The decimal places.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int scale) => ProcurementDecimal.Round(value, scale);

    /// <summary>
    /// Compares two values at a scale: the way the Laravel code compares its decimal strings.
    /// </summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <param name="scale">The decimal places that count.</param>
    /// <returns>A negative, zero or positive number.</returns>
    public static int Compare(decimal left, decimal right, int scale) => Round(left, scale).CompareTo(Round(right, scale));

    /// <summary>
    /// Divides and rounds; a zero divisor gives zero.
    /// </summary>
    /// <param name="dividend">The dividend.</param>
    /// <param name="divisor">The divisor.</param>
    /// <param name="scale">The decimal places.</param>
    /// <returns>The rounded quotient.</returns>
    public static decimal Divide(decimal dividend, decimal divisor, int scale) => divisor == 0m ? 0m : Round(dividend / divisor, scale);

    /// <summary>
    /// Computes a percentage and clamps it to the range a run stores.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage between -999.99 and 999.99.</returns>
    public static decimal Percent(decimal part, decimal whole) => Math.Clamp(Divide(part * 100m, whole, 2), -MaxPercent, MaxPercent);

    /// <summary>
    /// Gives the net total of an invoice: the stated net, else the sum of its lines, else the total less the tax.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="lines">The invoice lines.</param>
    /// <returns>The net total.</returns>
    public static decimal InvoiceNet(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        if (invoice.TotalNet > 0m)
        {
            return Round(invoice.TotalNet, 2);
        }

        var linesTotal = Round(lines.Sum(l => l.LineTotal), 2);
        return linesTotal > 0m ? linesTotal : Math.Max(Round(invoice.TotalAmount - invoice.TotalTax, 2), 0m);
    }

    /// <summary>
    /// Gives the quantity of an invoice line; a line without a positive quantity counts as one.
    /// </summary>
    /// <param name="line">The invoice line.</param>
    /// <returns>The quantity, four decimals.</returns>
    public static decimal QuantityOf(PassiveInvoiceLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.Quantity is > 0m ? Round(line.Quantity.Value, 4) : 1m;
    }

    /// <summary>
    /// Gives the unit price actually invoiced. A line discount leaves the list price in the unit price and the discounted
    /// amount in the line total: the price is then the total over the quantity (a gap within a cent is rounding).
    /// </summary>
    /// <param name="line">The invoice line.</param>
    /// <param name="quantity">The quantity of the line.</param>
    /// <returns>The unit price, six decimals.</returns>
    public static decimal UnitPriceOf(PassiveInvoiceLine line, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.UnitPrice <= 0m)
        {
            return Divide(line.LineTotal, quantity, 6);
        }

        var gap = Math.Abs(Round(line.UnitPrice * quantity, 2) - line.LineTotal);
        return line.LineTotal > 0m && gap > 0.01m ? Divide(line.LineTotal, quantity, 6) : Round(line.UnitPrice, 6);
    }
}
