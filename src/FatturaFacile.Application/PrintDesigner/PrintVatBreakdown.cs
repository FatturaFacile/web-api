// <copyright file="PrintVatBreakdown.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes the VAT breakdown of an invoice as the Vat.* values: one entry per rate, one per line of text, so that the blocks of the layout (rate,
/// taxable amount, VAT, nature) stay aligned side by side.
/// </summary>
public static class PrintVatBreakdown
{
    /// <summary>Writes the Vat.* values.</summary>
    /// <param name="values">The values of the preview.</param>
    /// <param name="rows">The lines of the invoice.</param>
    /// <param name="nature">The VAT nature (N1-N7) of the invoice, printed beside a zero rate.</param>
    public static void Apply(IDictionary<string, string> values, IEnumerable<InvoiceItem> rows, string? nature)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(rows);
        var groups = rows.GroupBy(item => item.TaxRate).OrderByDescending(group => group.Key).ToList();
        values["Vat.Rate"] = string.Join('\n', groups.Select(group => PrintValueFormat.Quantity(group.Key) + " %"));
        values["Vat.Taxable"] = string.Join('\n', groups.Select(group => PrintValueFormat.Money(group.Sum(item => item.LineTotal))));
        values["Vat.Tax"] = string.Join('\n', groups.Select(group => PrintValueFormat.Money(Math.Round(group.Sum(item => item.LineTotal) * group.Key / 100m, 2, MidpointRounding.AwayFromZero))));
        values["Vat.Natura"] = string.Join('\n', groups.Select(group => group.Key == 0m ? nature ?? string.Empty : string.Empty));
        values["Vat.Description"] = string.Join('\n', groups.Select(group => PrintValueFormat.Quantity(group.Key) + " %"));
    }
}
