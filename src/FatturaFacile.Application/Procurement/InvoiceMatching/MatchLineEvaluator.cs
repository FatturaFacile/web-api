// <copyright file="MatchLineEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Compares one invoice line with its order line: the quantity against the goods received (or the quantity ordered when no
/// receipt is needed) less what earlier invoices billed, and the price against the order price.
/// </summary>
public static class MatchLineEvaluator
{
    /// <summary>
    /// Determines whether goods have to be received on an order line before they are billed: service lines and subcontracting
    /// are matched against the order only.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="line">The order line.</param>
    /// <returns><see langword="true"/> when a receipt is needed.</returns>
    public static bool NeedsReceipt(PurchaseOrder order, PurchaseOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        return !string.Equals(order.OrderType, PurchaseOrderTypes.Subcontract, StringComparison.Ordinal) && line.ReceiptRequired;
    }

    /// <summary>
    /// Gives the quantity of an order line that is still ordered: the ordered quantity less the cancelled one.
    /// </summary>
    /// <param name="line">The order line.</param>
    /// <returns>The quantity, four decimals.</returns>
    public static decimal OrderedQuantity(PurchaseOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Math.Max(MatchAmounts.Round(line.QuantityOrdered - line.QuantityCancelled, 4), 0m);
    }

    /// <summary>
    /// Evaluates a line.
    /// </summary>
    /// <param name="context">The documents and quantities of the line.</param>
    /// <param name="tolerance">The tolerance that applies.</param>
    /// <returns>The comparison.</returns>
    public static MatchLineResult Evaluate(MatchLineContext context, MatchTolerance tolerance)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(tolerance);
        var needsReceipt = NeedsReceipt(context.Order, context.OrderLine);
        var orderedQuantity = OrderedQuantity(context.OrderLine);
        var orderedPrice = MatchAmounts.Round(context.OrderLine.UnitPrice * context.Factor, 6);
        var invoicedQuantity = MatchAmounts.QuantityOf(context.InvoiceLine);
        var invoicedPrice = MatchAmounts.UnitPriceOf(context.InvoiceLine, invoicedQuantity);

        var baseQuantity = needsReceipt ? context.Received : orderedQuantity;
        var billable = Math.Max(MatchAmounts.Round(baseQuantity - context.AlreadyInvoiced, 4), 0m);
        var quantityVariance = MatchAmounts.Round(invoicedQuantity - billable, 4);
        var allowedQuantity = tolerance.AllowedQuantity(billable);
        var priceVariance = MatchAmounts.Round(invoicedPrice - orderedPrice, 6);
        var amountVariance = MatchAmounts.Round(priceVariance * invoicedQuantity, 2);
        var allowedAmount = tolerance.AllowedAmount(MatchAmounts.Round(orderedPrice * invoicedQuantity, 2));

        var (status, reasons) = Classify(needsReceipt, context, (invoicedQuantity, baseQuantity), (quantityVariance, allowedQuantity), (amountVariance, allowedAmount));
        var clearsAccrual = needsReceipt && !InvoiceMatchLineStatuses.IsBlocking(status);
        var figures = new InvoiceMatchLineFigures(
            needsReceipt,
            orderedQuantity,
            context.Received,
            MatchAmounts.Round(context.AlreadyInvoiced, 4),
            invoicedQuantity,
            orderedPrice,
            invoicedPrice,
            quantityVariance,
            priceVariance,
            MatchAmounts.Percent(priceVariance, orderedPrice),
            amountVariance,
            allowedQuantity,
            allowedAmount,
            clearsAccrual ? MatchAmounts.Round(Math.Min(invoicedQuantity, billable) * orderedPrice, 2) : 0m);
        return new MatchLineResult(
            context.Position,
            context.InvoiceLine.Id,
            context.OrderLine.Id,
            context.InvoiceLine.Description,
            status,
            figures,
            tolerance.RuleId,
            reasons);
    }

    /// <summary>
    /// Builds the result of an invoice line that no order line fits.
    /// </summary>
    /// <param name="position">The position of the line in the run.</param>
    /// <param name="line">The invoice line.</param>
    /// <returns>The unmatched line.</returns>
    public static MatchLineResult Unmatched(int position, PassiveInvoiceLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantity = MatchAmounts.QuantityOf(line);
        var figures = new InvoiceMatchLineFigures(
            ReceiptRequired: true,
            OrderedQuantity: 0m,
            ReceivedQuantity: 0m,
            PreviouslyInvoicedQuantity: 0m,
            InvoicedQuantity: quantity,
            OrderedUnitPrice: 0m,
            InvoicedUnitPrice: MatchAmounts.UnitPriceOf(line, quantity),
            QuantityVariance: quantity,
            PriceVariance: 0m,
            PriceVariancePercent: 0m,
            AmountVariance: 0m,
            AllowedQuantityVariance: 0m,
            AllowedAmountVariance: 0m,
            GrIrAmount: 0m);
        return new MatchLineResult(
            LineNumber: position,
            PassiveInvoiceLineId: line.Id,
            PurchaseOrderLineId: null,
            Description: line.Description,
            Status: InvoiceMatchLineStatuses.Unmatched,
            Figures: figures,
            ToleranceRuleId: null,
            Reasons: [MatchDiscrepancyReasons.UnmatchedLine]);
    }

    private static (string Status, IReadOnlyList<string> Reasons) Classify(
        bool needsReceipt,
        MatchLineContext context,
        (decimal Invoiced, decimal Base) quantities,
        (decimal Variance, decimal Allowed) quantityGap,
        (decimal Variance, decimal Allowed) amountGap)
    {
        var reasons = new List<string>();
        string? status = null;
        if (needsReceipt && context.Received <= 0m && quantities.Invoiced > 0m)
        {
            reasons.Add(MatchDiscrepancyReasons.NotReceived);
            status = InvoiceMatchLineStatuses.NotReceived;
        }
        else if (MatchAmounts.Compare(quantityGap.Variance, quantityGap.Allowed, 4) > 0)
        {
            reasons.Add(QuantityReason(needsReceipt, quantities.Base, context.AlreadyInvoiced));
            status = InvoiceMatchLineStatuses.QuantityVariance;
        }

        if (MatchAmounts.Compare(amountGap.Variance, amountGap.Allowed, 2) > 0)
        {
            reasons.Add(MatchDiscrepancyReasons.PriceAboveTolerance);
            status ??= InvoiceMatchLineStatuses.PriceVariance;
        }

        var differs = MatchAmounts.Compare(amountGap.Variance, 0m, 2) != 0 || MatchAmounts.Compare(quantityGap.Variance, 0m, 4) > 0;
        return (status ?? (differs ? InvoiceMatchLineStatuses.WithinTolerance : InvoiceMatchLineStatuses.Matched), reasons);
    }

    private static string QuantityReason(bool needsReceipt, decimal baseQuantity, decimal alreadyInvoiced)
    {
        var fullyBilled = alreadyInvoiced > 0m && MatchAmounts.Compare(alreadyInvoiced, baseQuantity, 4) >= 0;
        return (fullyBilled, needsReceipt) switch
        {
            (true, _) => MatchDiscrepancyReasons.DuplicateBilling,
            (false, true) => MatchDiscrepancyReasons.QuantityAboveReceived,
            _ => MatchDiscrepancyReasons.QuantityAboveOrdered,
        };
    }
}
