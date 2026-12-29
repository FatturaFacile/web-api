// <copyright file="BillingCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// The sums of an invoice or quote: each line is rounded to cents, and VAT is computed on the sum of each rate, not line
/// by line.
/// </summary>
public static class BillingCalculation
{
    /// <summary>Calculates the amounts.</summary>
    /// <param name="input">What was entered.</param>
    /// <returns>The amounts.</returns>
    public static BillingTotals Calculate(BillingInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var lines = input.Lines ?? [];
        List<decimal?> amounts = [.. lines.Select(Amount)];
        var rows = lines
            .Select((line, index) => (Rate: input.VatEnabled ? line.VatRate ?? 0m : 0m, Amount: amounts[index]))
            .Where(line => line.Amount is not null)
            .GroupBy(line => line.Rate)
            .OrderByDescending(group => group.Key)
            .Select(group =>
            {
                var taxable = group.Sum(line => line.Amount!.Value);
                return new BillingVatDto(group.Key, taxable, ToolAmounts.Round(taxable * group.Key / 100m));
            })
            .ToList();
        var net = rows.Sum(row => row.Taxable);
        var tax = rows.Sum(row => row.Tax);
        return new BillingTotals(amounts, input.VatEnabled ? rows : [], net, tax, net + tax);
    }

    private static decimal? Amount(BillingLineInput line) =>
        line is { Quantity: { } quantity, UnitPrice: { } price } ? ToolAmounts.Round(quantity * price) : null;
}
