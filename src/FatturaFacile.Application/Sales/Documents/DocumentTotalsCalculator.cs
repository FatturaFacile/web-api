// <copyright file="DocumentTotalsCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// Line and document totals of the sales documents (Laravel "DocumentTotalsCalculator"), in decimal arithmetic: the net
/// of a line is quantity x unit price less its discount percentage, rounded to the cent half away from zero; the tax is
/// computed per VAT rate on the summed net of its lines, like the summary of the electronic invoice.
/// </summary>
public static class DocumentTotalsCalculator
{
    private const int Cents = 2;

    /// <summary>
    /// Rounds an amount to the cent, half away from zero.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount, Cents, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Computes the net of a line: quantity x unit price less the discount percentage, rounded to the cent.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The taxable amount of the line.</returns>
    public static decimal LineNet(PricedLine line) =>
        Round(line.Quantity * line.UnitPrice * (1m - (line.DiscountPercentage / 100m)));

    /// <summary>
    /// Computes the net of every line, keeping their order.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The taxable amount of each line.</returns>
    public static IReadOnlyList<decimal> LineNets(IReadOnlyList<PricedLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return [.. lines.Select(LineNet)];
    }

    /// <summary>
    /// Computes the totals of a document. The tax of each VAT rate is the summed net of its lines times the rate,
    /// rounded to the cent; the total tax is the sum of those group taxes.
    /// </summary>
    /// <param name="lines">The billable lines.</param>
    /// <returns>The totals.</returns>
    public static DocumentTotals Calculate(IReadOnlyList<PricedLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var subtotal = Round(lines.Sum(line => Round(line.Quantity * line.UnitPrice)));
        var net = Round(lines.Sum(LineNet));
        var tax = Round(lines
            .GroupBy(line => line.TaxRate)
            .Sum(group => Round(Round(group.Sum(LineNet)) * group.Key / 100m)));
        return new DocumentTotals(subtotal, Round(subtotal - net), net, tax, Round(net + tax));
    }
}
