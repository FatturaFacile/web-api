// <copyright file="InvoiceVatAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Spreads the VAT of each rate over its lines (Laravel "VatSummaryCalculator::allocate"): the tax of a rate is computed on the
/// summed net, as the totals and the FatturaPA summary state it, and the cents that rounding each line leaves over go to the lines
/// with the largest remainders, so the lines add up to the tax of their rate.
/// </summary>
public static class InvoiceVatAllocation
{
    private const decimal Cent = 0.01m;
    private const decimal FullPercent = 100m;

    /// <summary>
    /// Computes the VAT of each line.
    /// </summary>
    /// <param name="items">The lines of the document.</param>
    /// <returns>The tax per line identifier.</returns>
    public static IReadOnlyDictionary<Guid, decimal> Of(IReadOnlyList<InvoiceItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var allocated = new Dictionary<Guid, decimal>();
        foreach (var group in items.GroupBy(i => i.TaxRate))
        {
            var exact = group.Select(i => (i.Id, Value: i.LineTotal * group.Key / FullPercent)).ToList();
            foreach (var (id, value) in exact)
            {
                allocated[id] = DocumentTotalsCalculator.Round(value);
            }

            var tax = DocumentTotalsCalculator.Round(DocumentTotalsCalculator.Round(group.Sum(i => i.LineTotal)) * group.Key / FullPercent);
            var difference = tax - exact.Sum(e => allocated[e.Id]);
            if (difference == 0m)
            {
                continue;
            }

            var step = difference > 0m ? Cent : -Cent;
            var order = exact.OrderByDescending(e => (e.Value - allocated[e.Id]) * Math.Sign(difference)).Select(e => e.Id).ToList();
            var steps = (int)(Math.Abs(difference) / Cent);
            for (var index = 0; index < steps; index++)
            {
                allocated[order[index % order.Count]] += step;
            }
        }

        return allocated;
    }
}
