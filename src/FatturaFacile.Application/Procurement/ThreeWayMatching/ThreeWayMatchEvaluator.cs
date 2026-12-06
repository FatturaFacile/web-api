// <copyright file="ThreeWayMatchEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// The arithmetic of the three-way match of an invoice (Laravel "ThreeWayMatchingService"): the net amount of the invoice is
/// compared with the value still to be invoiced of the goods received (accepted less returned, at the order price) and with the
/// ordered value. Within the tolerance (percentage of the received value or absolute amount, whichever is larger) the invoice
/// matches; above it the invoice is blocked for payment until the variance is approved. An invoice below the received value
/// (partial invoice) matches.
/// </summary>
public static class ThreeWayMatchEvaluator
{
    /// <summary>
    /// Evaluates the amounts of a match.
    /// </summary>
    /// <param name="amounts">The ordered value, the value received, the value already invoiced and the net of the invoice.</param>
    /// <param name="tolerance">The percent and the amount of the price tolerance.</param>
    /// <returns>The outcome.</returns>
    public static ThreeWayMatchOutcome Evaluate((decimal Ordered, decimal Received, decimal AlreadyInvoiced, decimal InvoiceNet) amounts, (decimal Percent, decimal Amount) tolerance)
    {
        var toInvoice = MatchAmounts.Round(amounts.Received - amounts.AlreadyInvoiced, 2);
        var variance = MatchAmounts.Round(amounts.InvoiceNet - toInvoice, 2);
        var rate = Math.Round(tolerance.Percent / 100m, 8, MidpointRounding.AwayFromZero);
        var allowed = Math.Max(MatchAmounts.Round(toInvoice * rate, 2), MatchAmounts.Round(tolerance.Amount, 2));
        var ceiling = MatchAmounts.Round(amounts.Ordered * (1m + rate), 2) + MatchAmounts.Round(tolerance.Amount, 2);
        var overOrdered = MatchAmounts.Compare(amounts.AlreadyInvoiced + amounts.InvoiceNet, ceiling, 2) > 0;
        var status = (overOrdered, MatchAmounts.Compare(variance, allowed, 2) > 0) switch
        {
            (true, _) => ThreeWayMatchStatuses.QuantityVariance,
            (false, true) => ThreeWayMatchStatuses.PriceVariance,
            _ => ThreeWayMatchStatuses.Matched,
        };
        return new ThreeWayMatchOutcome(status, toInvoice, variance, allowed, MatchAmounts.Percent(variance, toInvoice));
    }

    /// <summary>
    /// Describes the discrepancy of a match that did not pass, as the JSON array the log stores.
    /// </summary>
    /// <param name="outcome">The outcome.</param>
    /// <param name="amounts">The ordered value and the net of the invoice.</param>
    /// <returns>The JSON array; empty when the match passed.</returns>
    public static string Discrepancies(ThreeWayMatchOutcome outcome, (decimal Ordered, decimal InvoiceNet) amounts)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        if (string.Equals(outcome.Status, ThreeWayMatchStatuses.Matched, StringComparison.Ordinal))
        {
            return "[]";
        }

        var issue = string.Equals(outcome.Status, ThreeWayMatchStatuses.QuantityVariance, StringComparison.Ordinal)
            ? "Invoiced beyond the ordered value"
            : "Invoiced beyond the value of the goods received";
        return System.Text.Json.JsonSerializer.Serialize(new[]
        {
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["issue"] = issue,
                ["invoice_net_amount"] = ProcurementDecimal.Text(amounts.InvoiceNet),
                ["value_to_invoice"] = ProcurementDecimal.Text(outcome.ValueToInvoice),
                ["ordered_value"] = ProcurementDecimal.Text(amounts.Ordered),
                ["variance_amount"] = ProcurementDecimal.Text(outcome.Variance),
                ["allowed_variance"] = ProcurementDecimal.Text(outcome.Allowed),
            },
        });
    }
}
