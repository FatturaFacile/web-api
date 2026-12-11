// <copyright file="ReceiptAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Re-evaluates a receipt line on the live order balance when the receipt is posted (Laravel "GoodsReceiptPostingService::evaluate"):
/// the delivery tolerance, the quarantine routing and the tracking. A line a buyer authorised reads "approved_override" instead of
/// blocked. The caller saves the changes.
/// </summary>
/// <param name="tolerances">The delivery tolerances.</param>
/// <param name="quality">The quality gate.</param>
/// <param name="tracking">The tracking validator.</param>
/// <param name="lines">The goods receipt lines.</param>
public sealed class ReceiptAssessor(
    ToleranceResolver tolerances,
    QualityGate quality,
    TrackingValidator tracking,
    IRepository<GoodsReceivingLine> lines)
{
    /// <summary>
    /// Re-evaluates a line.
    /// </summary>
    /// <param name="receipt">The receipt being posted.</param>
    /// <param name="order">The purchase order.</param>
    /// <param name="entry">The line with the records it refers to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tolerance warning of the line, or <see langword="null"/> when it is within tolerance.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The tracking of the line is not valid.</exception>
    public Task<ToleranceWarningDto?> AssessAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, ReceivedLine entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(entry);
        return AssessCoreAsync(receipt, order, entry, cancellationToken);
    }

    private async Task<ToleranceWarningDto?> AssessCoreAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, ReceivedLine entry, CancellationToken cancellationToken)
    {
        var row = entry.Line;
        var orderLine = entry.OrderLine;
        var quantities = new DeliveryQuantities(
            ToleranceEvaluator.Round(orderLine.QuantityOrdered - orderLine.QuantityCancelled),
            ToleranceEvaluator.Round(orderLine.QuantityReceived),
            row.ReceivedQuantity,
            row.RejectedQuantity);
        var tolerance = await tolerances.ResolveAsync(orderLine.Id, entry.Item?.Id, order.SupplierId, cancellationToken).ConfigureAwait(false);
        var authorised = string.Equals(receipt.ToleranceDecision, ToleranceDecisions.Approved, StringComparison.Ordinal);
        var evaluation = ToleranceEvaluator.Evaluate(quantities, tolerance, row.IsFinalDelivery, authorised);
        var inspect = await quality.RequiresInspectionAsync(entry.Item, order.SupplierId, cancellationToken).ConfigureAwait(false);
        row.SetQuantities(entry.Item?.Id, quantities.Ordered, quantities.PreviouslyReceived, row.ReceivedQuantity, row.RejectedQuantity, inspect, orderLine.Uom);
        row.SetTolerance(evaluation.Status, evaluation.VariancePct, tolerance.Over, tolerance.Under, tolerance.Mode, row.IsFinalDelivery);
        var checks = entry.Tracking.Select(t => new TrackingEntry(t.LotNumber, t.SerialNumber, t.ExpirationDate, t.Quantity)).ToList();
        await tracking.ValidateAsync(entry.Item, checks, row.ReceivedQuantity - row.RejectedQuantity, row.LineNumber, cancellationToken).ConfigureAwait(false);
        lines.Update(row);
        return ToleranceWarningFactory.Warns(row) ? ToleranceWarningFactory.Of(row, orderLine.Id) : null;
    }
}
