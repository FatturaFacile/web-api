// <copyright file="OrderVatSplit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Splits an amount billed on an order (a down payment or a billing plan item) over the VAT rates of the order in proportion to
/// their net (Laravel "OrderBillingService::netByRate" and "split").
/// </summary>
public static class OrderVatSplit
{
    /// <summary>
    /// Sums the net of the order lines per VAT rate, leaving out the rates with no net.
    /// </summary>
    /// <param name="lines">The lines of the order.</param>
    /// <returns>The net of each rate, in the order the rates first appear.</returns>
    public static IReadOnlyList<(decimal Rate, decimal Net)> NetByRate(IReadOnlyList<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var bases = new List<(decimal Rate, decimal Net)>();
        foreach (var line in lines)
        {
            var rate = DocumentTotalsCalculator.Round(line.TaxRate);
            var index = bases.FindIndex(b => b.Rate == rate);
            if (index < 0)
            {
                bases.Add((rate, line.LineTotal));
            }
            else
            {
                bases[index] = (rate, bases[index].Net + line.LineTotal);
            }
        }

        return [.. bases.Where(b => b.Net != 0m)];
    }

    /// <summary>
    /// Splits an amount over the VAT rates in proportion to their net; the last rate takes the rounding remainder.
    /// </summary>
    /// <param name="amount">The amount to split.</param>
    /// <param name="bases">The net of each rate.</param>
    /// <param name="total">The sum of the nets.</param>
    /// <returns>The share of each rate that is not zero.</returns>
    public static IReadOnlyList<(decimal Rate, decimal Amount)> Split(decimal amount, IReadOnlyList<(decimal Rate, decimal Net)> bases, decimal total)
    {
        ArgumentNullException.ThrowIfNull(bases);
        var shares = new List<(decimal Rate, decimal Amount)>();
        var allocated = 0m;
        for (var index = 0; index < bases.Count; index++)
        {
            var (rate, net) = bases[index];
            var share = index == bases.Count - 1
                ? DocumentTotalsCalculator.Round(amount - allocated)
                : DocumentTotalsCalculator.Round(amount * net / total);
            allocated += share;
            if (share != 0m)
            {
                shares.Add((rate, share));
            }
        }

        return shares;
    }
}
