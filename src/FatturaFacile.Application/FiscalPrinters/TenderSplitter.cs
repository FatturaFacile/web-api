// <copyright file="TenderSplitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Splits a total between cash and electronic payment.</summary>
public static class TenderSplitter
{
    /// <summary>Completes and checks the split; everything is cash when nothing is said.</summary>
    /// <param name="total">The total.</param>
    /// <param name="cash">The cash share.</param>
    /// <param name="electronic">The electronic share.</param>
    /// <returns>The two shares.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">An amount is negative or the shares do not add up.</exception>
    public static (decimal Cash, decimal Electronic) Split(decimal total, decimal? cash, decimal? electronic)
    {
        var paidCash = Cents(cash);
        var paidElectronic = Cents(electronic);
        if (paidCash < 0m || paidElectronic < 0m)
        {
            throw FiscalRule.Broken("cash_amount", "tender_negative", "Cash and card amounts cannot be negative.");
        }

        if (paidCash is null && paidElectronic is null)
        {
            return (total, 0m);
        }

        var first = paidCash ?? (total - paidElectronic!.Value);
        var second = paidElectronic ?? (total - first);
        return first >= 0m && second >= 0m && first + second == total
            ? (first, second)
            : throw FiscalRule.Broken("cash_amount", "tender_mismatch", "Cash and electronic payment must add up to the total.", ("total", total));
    }

    private static decimal? Cents(decimal? amount) => amount is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : null;
}
