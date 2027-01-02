// <copyright file="PurchaseReceiptProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Receives goods against a purchase order (Laravel "ProcurementService::processGoodsReceipt"): over-receipt beyond the
/// tolerance is refused and a line closes once the received quantity reaches the order less the under-receipt tolerance.
/// It writes the receipt, its lines and the received quantities of the order lines, and sets the order received or
/// partially received. The GR/IR accrual and the stock bookings belong to the callers (<see cref="ProcurementStockBooker"/> on
/// the procurement routes, the goods receiving module for its receipts); the event bus is not ported (see the README). The
/// goods receipt endpoints of the module (slice B2j) reuse it.
/// </summary>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The lines of the goods receipts.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="settings">The procurement settings of the tenant.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant, the clock and the document number series.</param>
/// <param name="notices">Moves the shipping notices the receipt quotes.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one goods receipt.")]
public sealed class PurchaseReceiptProcessor(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<Supplier> suppliers,
    ProcurementSettingsService settings,
    PurchaseOrderJournal journal,
    FulfilmentContext context,
    AsnReceiptFollower notices)
{
    /// <summary>
    /// Receives goods against an order in a receivable status; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="input">The validated request.</param>
    /// <param name="receivedBy">The user who receives the goods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new receipt and its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line is not part of the order, its quantities do not add up or it exceeds the tolerance (422).</exception>
    public Task<(PurchaseReceipt Receipt, IReadOnlyList<PurchaseReceiptLine> Lines)> ProcessAsync(PurchaseOrder order, ReceiptInput input, Guid receivedBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(input);
        return ProcessCoreAsync(order, input, receivedBy, cancellationToken);
    }

    private static string Position(int index) => (index + 1).ToString(CultureInfo.InvariantCulture);

    private static string Field(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static List<string> SerialsOf(ReceiptLineInput line)
    {
        var raw = line.SerialNumbers ?? (line.SerialNumber is { } single ? [single] : []);
        return [.. raw.Where(serial => !string.IsNullOrEmpty(serial))];
    }

    private async Task<(PurchaseReceipt Receipt, IReadOnlyList<PurchaseReceiptLine> Lines)> ProcessCoreAsync(PurchaseOrder order, ReceiptInput input, Guid receivedBy, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        var overTolerance = await settings.OverReceiptToleranceAsync(supplier, cancellationToken).ConfigureAwait(false);
        var underTolerance = (await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false)).UnderReceiptTolerancePercent;
        var receivedDate = input.ReceivedDate!.Value;
        var number = await context.NextNumberAsync(DocumentTypes.GoodsReceipt, receivedDate.Year, cancellationToken).ConfigureAwait(false);

        var receipt = new PurchaseReceipt(order.Id, number, receivedDate, receivedBy);
        receipt.AssignTenant(context.TenantId);
        receipt.AssignCompany(order.CompanyId);
        receipt.Describe(input.SupplierDeliveryNoteRef, input.WarehouseId, input.InspectionRequired, input.InspectionStatus, input.Notes);
        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);

        var lines = await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var written = new List<PurchaseReceiptLine>();
        var inputs = input.Lines ?? [];
        for (var index = 0; index < inputs.Count; index++)
        {
            var line = inputs[index];
            var orderLine = lines.FirstOrDefault(l => l.Id == line.PurchaseOrderLineId)
                ?? throw ProcurementErrors.RuleViolation(Field(index, "purchase_order_line_id"), $"Line {Position(index)} does not belong to the purchase order.");
            written.Add(await ReceiveLineAsync(order, receipt, orderLine, line, index, (input.OverToleranceApproved, overTolerance, underTolerance), cancellationToken).ConfigureAwait(false));
        }

        PurchaseOrderReceivingStatus.Refresh(order, lines);
        await notices.FollowAsync(receipt, written, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["receipt_number"] = number, ["lines_count"] = written.Count };
        await journal.RecordAsync(order.Id, "goods_received", payload, cancellationToken).ConfigureAwait(false);
        return (receipt, written);
    }

    private async Task<PurchaseReceiptLine> ReceiveLineAsync(
        PurchaseOrder order,
        PurchaseReceipt receipt,
        PurchaseOrderLine orderLine,
        ReceiptLineInput line,
        int index,
        (bool Approved, decimal Over, decimal Under) limits,
        CancellationToken cancellationToken)
    {
        var received = ProcurementDecimal.Round(line.QuantityReceived!.Value, 4);
        var rejected = ProcurementDecimal.Round(line.QuantityRejected ?? 0m, 4);
        var accepted = line.QuantityAccepted is { } given ? ProcurementDecimal.Round(given, 4) : received - rejected;
        if (accepted + rejected != received)
        {
            throw ProcurementErrors.RuleViolation(Field(index, "quantity_accepted"), $"Line {Position(index)}: accepted and rejected quantities must add up to the received quantity.");
        }

        var ordered = orderLine.QuantityOrdered - orderLine.QuantityCancelled;
        var newReceived = orderLine.QuantityReceived + accepted;
        if (!limits.Approved && newReceived > ProcurementDecimal.Round(ordered * (1m + (limits.Over / 100m)), 4))
        {
            throw ProcurementErrors.RuleViolation(
                Field(index, "quantity_accepted"),
                $"Line {orderLine.LineNumber.ToString(CultureInfo.InvariantCulture)}: the received quantity exceeds the ordered quantity beyond the {ProcurementDecimal.Text(limits.Over, 2)}% tolerance.");
        }

        var serials = SerialsOf(line);
        var receiptLine = new PurchaseReceiptLine(receipt.Id, orderLine.Id, received, accepted, rejected);
        receiptLine.AssignTenant(context.TenantId);
        receiptLine.Trace(line.LotNumber, serials.Count > 0 ? serials[0] : null, serials.Count > 0 ? JsonSerializer.Serialize(serials) : null, line.WarehouseLocationId, line.RejectionReason);
        receiptLine.Value(ProcurementDecimal.Round(orderLine.UnitPrice * order.ExchangeRate, 4), receipt.InspectionRequired);
        await receiptLines.AddAsync(receiptLine, cancellationToken).ConfigureAwait(false);

        var closeAt = ProcurementDecimal.Round(ordered - ProcurementDecimal.Round(ordered * (limits.Under / 100m), 4), 4);
        orderLine.RecordReceived(newReceived, PurchasePricing.ToBase(newReceived, orderLine.UomConversionFactor), newReceived >= closeAt);
        orderLines.Update(orderLine);
        return receiptLine;
    }
}
