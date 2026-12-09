// <copyright file="CreditedVatGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Splits the credited total of a credit note by VAT rate (Laravel "creditedVatGroups"): from its lines, else with the rate its
/// own totals or the totals of the credited invoice express. No rate is ever assumed.
/// </summary>
public static class CreditedVatGroups
{
    private const decimal FullPercent = 100m;

    /// <summary>
    /// Splits the credited total.
    /// </summary>
    /// <param name="creditNote">The credit note.</param>
    /// <param name="items">Its lines.</param>
    /// <param name="original">The credited invoice, if any.</param>
    /// <returns>The groups; they add up to the total of the credit note.</returns>
    /// <exception cref="InvalidOperationException">No source states the VAT of the credit note.</exception>
    public static IReadOnlyList<CreditedVatGroup> Of(Invoice creditNote, IReadOnlyList<InvoiceItem> items, Invoice? original)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        ArgumentNullException.ThrowIfNull(items);
        var groups = items
            .GroupBy(i => i.TaxRate)
            .Select(g =>
            {
                var net = g.Sum(i => DocumentTotalsCalculator.Round(i.Quantity * i.UnitPrice * (FullPercent - i.DiscountPercentage) / FullPercent));
                return new CreditedVatGroup(g.Key, net, DocumentTotalsCalculator.Round(net * g.Key / FullPercent));
            })
            .ToList();
        if (groups.Sum(g => g.Net) > 0m)
        {
            return Align(groups, creditNote.TotalGross);
        }

        var stated = new[] { creditNote, original }.FirstOrDefault(d => d is { TotalNet: > 0m })
            ?? throw new InvalidOperationException($"Credit note {creditNote.InvoiceNumber} does not state its VAT rate.");

        var rate = DocumentTotalsCalculator.Round(stated.TotalTax * FullPercent / stated.TotalNet);
        var creditedNet = DocumentTotalsCalculator.Round(creditNote.TotalGross * FullPercent / (FullPercent + rate));
        return [new CreditedVatGroup(rate, creditedNet, creditNote.TotalGross - creditedNet)];
    }

    /// <summary>
    /// The rounding of the document goes to the largest VAT amount, or to the net when no group carries VAT.
    /// </summary>
    /// <param name="groups">The groups of the lines.</param>
    /// <param name="gross">The credited total.</param>
    /// <returns>The aligned groups.</returns>
    private static List<CreditedVatGroup> Align(List<CreditedVatGroup> groups, decimal gross)
    {
        var difference = gross - groups.Sum(g => g.Net + g.Tax);
        var largest = groups.IndexOf(groups.MaxBy(g => g.Tax)!);
        var group = groups[largest];
        groups[largest] = group.Tax > 0m ? group with { Tax = group.Tax + difference } : group with { Net = group.Net + difference };
        return groups;
    }
}
