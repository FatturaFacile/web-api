// <copyright file="GrIrAccrualCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Goods received not invoiced (GR/IR) of a period end (Laravel "GrIrAccrualCalculator"). For every order line the open
/// quantity is what was received (net of what went back to the supplier) minus what was invoiced; it is valued at the price
/// of the order and converted to the accounting currency. An invoice beyond the goods received accrues nothing: the excess is
/// reported, never netted against another line. Pure arithmetic.
/// </summary>
public static class GrIrAccrualCalculator
{
    /// <summary>
    /// Calculates the accrual of the items.
    /// </summary>
    /// <param name="items">The items read up to the period end.</param>
    /// <returns>Only the lines with goods received not invoiced.</returns>
    public static IReadOnlyList<GrIrAccrualLine> Calculate(IEnumerable<GrIrOpenItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return [.. items.Select(Line).Where(line => line.OpenQuantity > 0m)];
    }

    /// <summary>
    /// Sums the accounting-currency amounts of the lines.
    /// </summary>
    /// <param name="lines">The accrual lines.</param>
    /// <returns>The total, rounded to two decimals.</returns>
    public static decimal Total(IEnumerable<GrIrAccrualLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ProcurementDecimal.Round(lines.Sum(line => line.AmountBase));
    }

    private static GrIrAccrualLine Line(GrIrOpenItem item)
    {
        var received = Math.Max(ProcurementDecimal.Round(item.ReceivedQuantity - item.ReturnedQuantity, 4), 0m);
        var invoiced = ProcurementDecimal.Round(item.InvoicedQuantity, 4);
        var open = Math.Max(ProcurementDecimal.Round(received - invoiced, 4), 0m);
        var over = Math.Max(ProcurementDecimal.Round(invoiced - received, 4), 0m);
        var price = ProcurementDecimal.Round(item.UnitPrice, 6);
        var rate = item.ExchangeRate > 0m ? ProcurementDecimal.Round(item.ExchangeRate, 6) : 1m;
        var value = open * price;
        return new GrIrAccrualLine(item, rate, open, over, ProcurementDecimal.Round(value), ProcurementDecimal.Round(value * rate));
    }
}
