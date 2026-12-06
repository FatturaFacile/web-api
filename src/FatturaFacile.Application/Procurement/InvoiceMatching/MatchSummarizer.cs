// <copyright file="MatchSummarizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Summarizes the lines of a run into its status and totals.
/// </summary>
public static class MatchSummarizer
{
    /// <summary>
    /// Summarizes the lines.
    /// </summary>
    /// <param name="type">The kind of matching.</param>
    /// <param name="lines">The lines compared.</param>
    /// <param name="values">The ordered value, the received value and the net of the invoice.</param>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="tolerances">The tolerances applied.</param>
    /// <returns>The result.</returns>
    public static MatchResult Summarize(string type, IReadOnlyList<MatchLineResult> lines, (decimal Ordered, decimal Received, decimal InvoiceNet) values, string currency, IReadOnlyList<MatchTolerance> tolerances)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(tolerances);
        var blocking = lines.Count(l => l.IsBlocking);
        var withinTolerance = lines.Any(l => string.Equals(l.Status, InvoiceMatchLineStatuses.WithinTolerance, StringComparison.Ordinal));
        var status = (blocking > 0, withinTolerance) switch
        {
            (true, _) => InvoiceMatchStatuses.BlockedDiscrepancy,
            (false, true) => InvoiceMatchStatuses.WithinTolerance,
            _ => InvoiceMatchStatuses.Matched,
        };
        var variance = 0m;
        var grIr = 0m;
        foreach (var line in lines)
        {
            var figures = line.Figures;
            var overBilled = figures.QuantityVariance > 0m ? MatchAmounts.Round(figures.QuantityVariance * figures.OrderedUnitPrice, 2) : 0m;
            var unmatchedValue = line.PurchaseOrderLineId is null && line.PassiveInvoiceLineId is not null
                ? MatchAmounts.Round(figures.InvoicedQuantity * figures.InvoicedUnitPrice, 2)
                : 0m;
            variance += figures.AmountVariance + overBilled + unmatchedValue;
            grIr += figures.GrIrAmount;
        }

        variance = MatchAmounts.Round(variance, 2);
        grIr = MatchAmounts.Round(grIr, 2);
        var figuresOfRun = new InvoiceMatchFigures(
            values.Ordered,
            values.Received,
            values.InvoiceNet,
            variance,
            MatchAmounts.Percent(variance, values.InvoiceNet),
            grIr,
            Math.Max(MatchAmounts.Round(values.InvoiceNet - grIr, 2), 0m),
            lines.Count,
            blocking,
            currency);
        return new MatchResult(type, status, lines, [.. lines.SelectMany(l => l.Reasons).Distinct(StringComparer.Ordinal)], figuresOfRun, tolerances);
    }
}
