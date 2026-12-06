// <copyright file="InvoiceMatchingEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The pure evaluation of a supplier invoice against a purchase order and its goods receipts (Laravel "InvoiceMatchingEngine";
/// nothing is stored here). 3-way: every invoice line is aligned to an order line and compared with the order price, the quantity
/// physically received (accepted less returned) and what earlier invoices already billed, so duplicate billing, billing beyond the
/// goods received and unauthorised price drift are caught. 2-way (service lines, subcontracting): the same without the receipt,
/// against the quantity still open on the order. An invoice without lines is compared as a whole.
/// </summary>
public static class InvoiceMatchingEngine
{
    /// <summary>
    /// Evaluates an invoice that has no resolvable purchase order: it is always a discrepancy, there is nothing to match it with.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="lines">The invoice lines.</param>
    /// <returns>The blocked result.</returns>
    public static MatchResult EvaluateWithoutOrder(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return Blocked(invoice, lines);
    }

    /// <summary>
    /// Evaluates an invoice against an order.
    /// </summary>
    /// <param name="evidence">The documents, the goods received and the tolerances.</param>
    /// <returns>The result.</returns>
    public static MatchResult Evaluate(MatchEvidence evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        var type = TypeOf(evidence);
        return evidence.PriceFactor switch
        {
            null => CurrencyMismatch(evidence, type),
            { } factor when evidence.InvoiceLines.Count == 0 => EvaluateHeader(evidence, type, factor),
            { } factor => EvaluateLines(evidence, type, factor),
        };
    }

    private static MatchResult Blocked(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        var results = lines.Select((line, index) => MatchLineEvaluator.Unmatched(index + 1, line)).ToList();
        var net = MatchAmounts.InvoiceNet(invoice, lines);
        var figures = new InvoiceMatchFigures(
            OrderedTotal: 0m,
            ReceivedTotal: 0m,
            InvoicedTotal: net,
            VarianceAmount: net,
            VariancePercent: net > 0m ? 100m : 0m,
            GrIrAmount: 0m,
            PriceVarianceAmount: net,
            LineCount: results.Count,
            DiscrepancyCount: Math.Max(1, results.Count),
            Currency: invoice.Currency);
        return new MatchResult(InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.BlockedDiscrepancy, results, [MatchDiscrepancyReasons.NoPurchaseOrder], figures, []);
    }

    private static string TypeOf(MatchEvidence evidence)
    {
        var needsReceipt = evidence.OrderLines.Any(o => MatchLineEvaluator.NeedsReceipt(evidence.Order, o.Line));
        return needsReceipt || evidence.OrderLines.Count == 0 ? InvoiceMatchTypes.ThreeWay : InvoiceMatchTypes.TwoWay;
    }

    private static MatchResult CurrencyMismatch(MatchEvidence evidence, string type)
    {
        var result = Blocked(evidence.Invoice, evidence.InvoiceLines);
        return result with { Type = type, Reasons = [MatchDiscrepancyReasons.CurrencyMismatch] };
    }

    private static MatchResult EvaluateLines(MatchEvidence evidence, string type, decimal factor)
    {
        var currency = evidence.Invoice.Currency;
        var assignments = OrderLineAligner.Align(evidence.InvoiceLines, evidence.OrderLines);
        var running = new Dictionary<Guid, decimal>();
        var results = new List<MatchLineResult>();
        var used = new Dictionary<Guid, MatchOrderLine>();
        var snapshot = new Dictionary<string, MatchTolerance>(StringComparer.Ordinal);
        var position = 1;
        foreach (var line in evidence.InvoiceLines)
        {
            if (!assignments.TryGetValue(line.Id, out var orderLine))
            {
                results.Add(MatchLineEvaluator.Unmatched(position++, line));
                continue;
            }

            var key = orderLine.Line.Id;
            used[key] = orderLine;
            var tolerance = evidence.Tolerances.Resolve(orderLine.ItemCategory, type, currency);
            snapshot[tolerance.Key] = tolerance;
            var already = evidence.PreviouslyInvoiced.GetValueOrDefault(key) + running.GetValueOrDefault(key);
            var context = new MatchLineContext(position++, line, orderLine.Line, evidence.Order, evidence.Received.GetValueOrDefault(key), already, factor);
            results.Add(MatchLineEvaluator.Evaluate(context, tolerance));
            running[key] = running.GetValueOrDefault(key) + MatchAmounts.QuantityOf(line);
        }

        var ordered = 0m;
        var receivedValue = 0m;
        foreach (var (key, orderLine) in used)
        {
            var price = MatchAmounts.Round(orderLine.Line.UnitPrice * factor, 6);
            ordered += MatchAmounts.Round(MatchLineEvaluator.OrderedQuantity(orderLine.Line) * price, 2);
            receivedValue += MatchAmounts.Round(evidence.Received.GetValueOrDefault(key) * price, 2);
        }

        var values = (MatchAmounts.Round(ordered, 2), MatchAmounts.Round(receivedValue, 2), MatchAmounts.InvoiceNet(evidence.Invoice, evidence.InvoiceLines));
        return MatchSummarizer.Summarize(type, results, values, currency, [.. snapshot.Values]);
    }

    private static MatchResult EvaluateHeader(MatchEvidence evidence, string type, decimal factor)
    {
        var currency = evidence.Invoice.Currency;
        var tolerance = evidence.Tolerances.Resolve(itemCategory: null, type, currency);
        var billable = 0m;
        var ordered = 0m;
        var receivedValue = 0m;
        var receiptRequired = false;
        foreach (var orderLine in evidence.OrderLines)
        {
            var key = orderLine.Line.Id;
            var price = MatchAmounts.Round(orderLine.Line.UnitPrice * factor, 6);
            var needsReceipt = MatchLineEvaluator.NeedsReceipt(evidence.Order, orderLine.Line);
            receiptRequired |= needsReceipt;
            var received = evidence.Received.GetValueOrDefault(key);
            var open = Math.Max(MatchAmounts.Round((needsReceipt ? received : MatchLineEvaluator.OrderedQuantity(orderLine.Line)) - evidence.PreviouslyInvoiced.GetValueOrDefault(key), 4), 0m);
            billable += MatchAmounts.Round(open * price, 2);
            ordered += MatchAmounts.Round(MatchLineEvaluator.OrderedQuantity(orderLine.Line) * price, 2);
            receivedValue += MatchAmounts.Round(received * price, 2);
        }

        var alreadyBilled = evidence.HeaderInvoiced;
        billable = Math.Max(MatchAmounts.Round(billable - alreadyBilled, 2), 0m);
        var net = MatchAmounts.InvoiceNet(evidence.Invoice, evidence.InvoiceLines);
        var variance = MatchAmounts.Round(net - billable, 2);
        var allowed = tolerance.AllowedAmount(billable);
        var blocked = MatchAmounts.Compare(variance, allowed, 2) > 0;
        var duplicate = alreadyBilled > 0m && billable <= 0m;
        var notReceived = receiptRequired && billable <= 0m;
        var reason = blocked ? HeaderReason(duplicate, notReceived) : null;
        var status = HeaderStatus(blocked, duplicate, reason, variance);
        var figures = new InvoiceMatchLineFigures(
            ReceiptRequired: receiptRequired,
            OrderedQuantity: 1m,
            ReceivedQuantity: 0m,
            PreviouslyInvoicedQuantity: 0m,
            InvoicedQuantity: 1m,
            OrderedUnitPrice: MatchAmounts.Round(billable, 6),
            InvoicedUnitPrice: MatchAmounts.Round(net, 6),
            QuantityVariance: 0m,
            PriceVariance: MatchAmounts.Round(variance, 6),
            PriceVariancePercent: MatchAmounts.Percent(variance, billable),
            AmountVariance: variance,
            AllowedQuantityVariance: 0m,
            AllowedAmountVariance: allowed,
            GrIrAmount: blocked || !receiptRequired ? 0m : Math.Min(net, billable));
        var line = new MatchLineResult(
            LineNumber: 1,
            PassiveInvoiceLineId: null,
            PurchaseOrderLineId: null,
            Description: null,
            Status: status,
            Figures: figures,
            ToleranceRuleId: tolerance.RuleId,
            Reasons: reason is null ? [] : [reason]);
        return MatchSummarizer.Summarize(type, [line], (ordered, receivedValue, net), currency, [tolerance]);
    }

    private static string HeaderReason(bool duplicate, bool notReceived) => (duplicate, notReceived) switch
    {
        (true, _) => MatchDiscrepancyReasons.DuplicateBilling,
        (false, true) => MatchDiscrepancyReasons.NotReceived,
        _ => MatchDiscrepancyReasons.HeaderAboveTolerance,
    };

    private static string HeaderStatus(bool blocked, bool duplicate, string? reason, decimal variance) => (blocked, duplicate) switch
    {
        (true, true) => InvoiceMatchLineStatuses.QuantityVariance,
        (true, false) when string.Equals(reason, MatchDiscrepancyReasons.NotReceived, StringComparison.Ordinal) => InvoiceMatchLineStatuses.NotReceived,
        (true, false) => InvoiceMatchLineStatuses.PriceVariance,
        _ => MatchAmounts.Compare(variance, 0m, 2) <= 0 ? InvoiceMatchLineStatuses.Matched : InvoiceMatchLineStatuses.WithinTolerance,
    };
}
