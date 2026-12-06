// <copyright file="FulfilmentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Maps the dispatches, reminders, confirmations, receipts and returns of a purchase order to their resources (Laravel
/// "PurchaseOrderDispatchResource", "PurchaseOrderReminderResource", "PurchaseOrderConfirmationResource",
/// "PurchaseReceiptResource" and "PurchaseReturnResource"): quantities and prices are decimal strings.
/// </summary>
public static class FulfilmentPresenter
{
    private const int QuantityScale = 4;

    /// <summary>
    /// Maps a transmission.
    /// </summary>
    /// <param name="dispatch">The transmission.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderDispatchDto MapDispatch(PurchaseOrderDispatch dispatch)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        return new PurchaseOrderDispatchDto(
            dispatch.Id,
            dispatch.PurchaseOrderId,
            dispatch.Channel,
            dispatch.Status,
            dispatch.Recipient,
            dispatch.MessageReference,
            dispatch.DispatchedBy,
            string.IsNullOrWhiteSpace(dispatch.Metadata) ? null : JsonElement.Parse(dispatch.Metadata),
            dispatch.DispatchedAt);
    }

    /// <summary>
    /// Maps a reminder.
    /// </summary>
    /// <param name="reminder">The reminder.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderReminderDto MapReminder(PurchaseOrderReminder reminder)
    {
        ArgumentNullException.ThrowIfNull(reminder);
        return new PurchaseOrderReminderDto(
            reminder.Id,
            reminder.PurchaseOrderId,
            reminder.Level,
            reminder.Channel,
            reminder.Trigger,
            reminder.DaysOverdue,
            JsonSerializer.Deserialize<List<Guid>>(reminder.OverdueLineIds) ?? [],
            reminder.MessageReference,
            reminder.SentBy,
            reminder.SentAt);
    }

    /// <summary>
    /// Maps a confirmation with its lines.
    /// </summary>
    /// <param name="confirmation">The confirmation.</param>
    /// <param name="lines">The lines of the confirmation.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderConfirmationDto MapConfirmation(PurchaseOrderConfirmation confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> lines)
    {
        ArgumentNullException.ThrowIfNull(confirmation);
        ArgumentNullException.ThrowIfNull(lines);
        return new PurchaseOrderConfirmationDto(
            confirmation.Id,
            confirmation.PurchaseOrderId,
            confirmation.ConfirmationNumber,
            confirmation.HasVariance,
            confirmation.RequiresReview,
            confirmation.Notes,
            confirmation.ReviewStatus,
            confirmation.PromisedDeliveryDate,
            confirmation.PriceApplied,
            confirmation.AppliedAt,
            confirmation.ReviewedBy,
            confirmation.ReviewedAt,
            confirmation.ReviewNotes,
            confirmation.RejectionReason,
            confirmation.ConfirmedAt,
            ProcurementDecimal.Text(confirmation.PriceVarianceTotal),
            ProcurementDecimal.Text(confirmation.QuantityVarianceTotal, QuantityScale),
            [.. lines.Select(MapConfirmationLine)]);
    }

    /// <summary>
    /// Maps a goods receipt note.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="lines">The lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The resource.</returns>
    public static PurchaseReceiptDto MapReceipt(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return new PurchaseReceiptDto(
            receipt.Id,
            receipt.ReceiptNumber,
            receipt.PurchaseOrderId,
            receipt.SupplierDeliveryNoteRef,
            receipt.ReceivedDate,
            receipt.ReceivedByUserId,
            receipt.WarehouseId,
            receipt.InspectionRequired,
            receipt.InspectionStatus,
            receipt.InspectedAt,
            ProcurementDecimal.Text(receipt.LandedCostAmount),
            receipt.CreatedAt,
            lines is null ? null : [.. lines.Select(MapReceiptLine)]);
    }

    /// <summary>
    /// Maps a purchase return.
    /// </summary>
    /// <param name="purchaseReturn">The return.</param>
    /// <param name="lines">The lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The resource.</returns>
    public static PurchaseReturnDto MapReturn(PurchaseReturn purchaseReturn, IReadOnlyList<PurchaseReturnLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(purchaseReturn);
        return new PurchaseReturnDto(
            purchaseReturn.Id,
            purchaseReturn.ReturnNumber,
            purchaseReturn.PurchaseOrderId,
            purchaseReturn.SupplierId,
            purchaseReturn.ReturnDate,
            purchaseReturn.Status,
            purchaseReturn.TotalAmount,
            purchaseReturn.Reason,
            purchaseReturn.CreatedAt,
            lines is null ? null : [.. lines.Select(MapReturnLine)]);
    }

    private static PurchaseOrderConfirmationLineDto MapConfirmationLine(PurchaseOrderConfirmationLine line) =>
        new(
            line.PurchaseOrderLineId,
            ProcurementDecimal.Text(line.OrderedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.ConfirmedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.OrderedUnitPrice, QuantityScale),
            ProcurementDecimal.Text(line.ConfirmedUnitPrice, QuantityScale),
            line.RequestedDeliveryDate,
            line.ConfirmedDeliveryDate,
            ProcurementDecimal.Text(line.QuantityVariance, QuantityScale),
            ProcurementDecimal.Text(line.QuantityVarianceBase, QuantityScale),
            ProcurementDecimal.Text(line.PriceVariance, QuantityScale),
            ProcurementDecimal.Text(line.PriceVariancePercent, QuantityScale),
            ProcurementDecimal.Text(line.LineTotalVariance),
            line.DeliveryDelayDays,
            line.VarianceReason);

    private static PurchaseReceiptLineDto MapReceiptLine(PurchaseReceiptLine line) =>
        new(
            line.Id,
            line.PurchaseOrderLineId,
            ProcurementDecimal.Text(line.QuantityReceived, QuantityScale),
            ProcurementDecimal.Text(line.QuantityAccepted, QuantityScale),
            ProcurementDecimal.Text(line.QuantityRejected, QuantityScale),
            ProcurementDecimal.Text(line.QuantityReleased, QuantityScale),
            ProcurementDecimal.Text(line.QuantityReturned, QuantityScale),
            ProcurementDecimal.Text(line.UnitCost, QuantityScale),
            line.InspectionStatus,
            line.LotNumber,
            SerialsOf(line),
            line.WarehouseBinId,
            ProcurementDecimal.Text(line.LandedCostAmount),
            line.RejectionReason);

    private static PurchaseReturnLineDto MapReturnLine(PurchaseReturnLine line) =>
        new(
            line.Id,
            line.PurchaseReturnId,
            line.PurchaseOrderLineId,
            line.PurchaseReceiptLineId,
            ProcurementDecimal.Text(line.QuantityReturned, QuantityScale),
            ProcurementDecimal.Text(line.UnitPrice, QuantityScale),
            ProcurementDecimal.Text(line.LineTotal),
            line.Reason);

    private static IReadOnlyList<string> SerialsOf(PurchaseReceiptLine line)
    {
        var stored = line.SerialNumbers is { } json ? JsonSerializer.Deserialize<List<string>>(json) : null;
        return stored ?? (line.SerialNumber is { } single ? [single] : []);
    }
}
