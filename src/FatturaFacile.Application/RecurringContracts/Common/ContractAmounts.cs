// <copyright file="ContractAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The amounts of a recurring contract. Like the PHP "bcmath" functions of the legacy API, every product and quotient is
/// truncated (not rounded) to four decimals, so the totals match the old application to the last digit.
/// </summary>
public static class ContractAmounts
{
    private const int Scale = 4;
    private const decimal Hundred = 100m;

    /// <summary>Truncates a value to a number of decimals.</summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The decimals kept.</param>
    /// <returns>The truncated value.</returns>
    public static decimal Truncate(decimal value, int scale)
    {
        var factor = (decimal)Math.Pow(10, scale);
        return Math.Truncate(value * factor) / factor;
    }

    /// <summary>Gets the net amount of a line: quantity times price, less the discount.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The net amount.</returns>
    public static decimal LineSubtotal(RecurringContractLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var basis = Truncate(line.Quantity * line.UnitPrice, Scale);
        if (line.DiscountPercent <= 0m)
        {
            return basis;
        }

        var factor = 1m - Truncate(line.DiscountPercent / Hundred, Scale);
        return Truncate(basis * factor, Scale);
    }

    /// <summary>Gets the VAT of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The VAT amount.</returns>
    public static decimal LineTax(RecurringContractLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Truncate(LineSubtotal(line) * Truncate(line.TaxRate / Hundred, Scale), Scale);
    }

    /// <summary>Gets the gross amount of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The net amount plus the VAT.</returns>
    public static decimal LineTotal(RecurringContractLine line) => LineSubtotal(line) + LineTax(line);

    /// <summary>Gets the net amount of a billing cycle.</summary>
    /// <param name="lines">The lines of the contract.</param>
    /// <returns>The sum of the net amounts.</returns>
    public static decimal Subtotal(IEnumerable<RecurringContractLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines.Sum(LineSubtotal);
    }

    /// <summary>Gets the gross amount of a billing cycle.</summary>
    /// <param name="lines">The lines of the contract.</param>
    /// <returns>The sum of the gross amounts.</returns>
    public static decimal Total(IEnumerable<RecurringContractLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines.Sum(LineTotal);
    }

    /// <summary>Gets the share of a month a billing cycle represents.</summary>
    /// <param name="frequency">The billing cycle.</param>
    /// <param name="customIntervalDays">The length of a custom cycle in days.</param>
    /// <returns>The monthly factor, truncated to six decimals.</returns>
    public static decimal MonthlyFactor(string frequency, int? customIntervalDays) => frequency switch
    {
        BillingFrequencies.Quarterly => Truncate(1m / 3m, 6),
        BillingFrequencies.SemiAnnual => Truncate(1m / 6m, 6),
        BillingFrequencies.Annual => Truncate(1m / 12m, 6),
        BillingFrequencies.CustomDays => Truncate(30m / Math.Max(1, customIntervalDays ?? 30), 6),
        _ => 1m,
    };

    /// <summary>Writes an amount with four decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, for example "12.5000".</returns>
    public static string Format4(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>Writes a percentage with two decimals.</summary>
    /// <param name="value">The percentage.</param>
    /// <returns>The text, for example "7.70".</returns>
    public static string Format2(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
