// <copyright file="PurchaseReturnProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Returns received goods to the supplier (Laravel "ProcurementService::processPurchaseReturn"): the quantity must still be
/// returnable from the receipt line, a credit return counts as returned on the order line and requests a credit note, a
/// replacement return reopens the quantity on the order. Stock issues and the supplier return journal entry are not ported
/// (see the README). The return endpoints of the module (slice B2j) reuse it.
/// </summary>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The lines of the goods receipts.</param>
/// <param name="returns">The purchase returns.</param>
/// <param name="returnLines">The lines of the purchase returns.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant, the clock and the document number series.</param>
public sealed class PurchaseReturnProcessor(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<PurchaseReturn> returns,
    IRepository<PurchaseReturnLine> returnLines,
    PurchaseOrderJournal journal,
    FulfilmentContext context)
{
    /// <summary>
    /// Returns goods of an order; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="input">The validated request.</param>
    /// <param name="returnedBy">The user who returns the goods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new return and its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The supplier is not the one of the order, a line names no received goods or exceeds what can be returned (422).</exception>
    public Task<(PurchaseReturn Return, IReadOnlyList<PurchaseReturnLine> Lines)> ProcessAsync(PurchaseOrder order, ReturnInput input, Guid returnedBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(input);
        return ProcessCoreAsync(order, input, returnedBy, cancellationToken);
    }

    private static string Position(int index) => (index + 1).ToString(CultureInfo.InvariantCulture);

    private static string Field(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static PurchaseReceiptLine FindReceiptLine(IReadOnlyList<PurchaseReceiptLine> candidates, ReturnLineInput line, Guid? receiptId, int index)
    {
        var found = line.PurchaseReceiptLineId is { } named
            ? candidates.FirstOrDefault(c => c.Id == named)
            : candidates
                .Where(c => c.PurchaseOrderLineId == line.PurchaseOrderLineId && (receiptId is null || c.PurchaseReceiptId == receiptId) && c.QuantityReturned < c.QuantityAccepted)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .FirstOrDefault();
        return found ?? throw ProcurementErrors.RuleViolation(Field(index, "purchase_receipt_line_id"), $"Line {Position(index)} names no received goods of this order.");
    }

    private async Task<(PurchaseReturn Return, IReadOnlyList<PurchaseReturnLine> Lines)> ProcessCoreAsync(PurchaseOrder order, ReturnInput input, Guid returnedBy, CancellationToken cancellationToken)
    {
        if (input.SupplierId is { } supplierId && supplierId != order.SupplierId)
        {
            throw ProcurementErrors.RuleViolation("supplier_id", "Goods go back to the supplier of the order.");
        }

        var credit = !string.Equals(input.ReturnType, PurchaseReturnStatuses.ReplacementType, StringComparison.Ordinal);
        var returnDate = input.ReturnDate!.Value;
        var number = await context.NextNumberAsync(DocumentTypes.PurchaseReturn, returnDate.Year, cancellationToken).ConfigureAwait(false);
        var purchaseReturn = new PurchaseReturn(order.Id, order.SupplierId, number, returnDate, returnedBy);
        purchaseReturn.AssignTenant(context.TenantId);
        purchaseReturn.AssignCompany(order.CompanyId);
        purchaseReturn.Open(credit, input.PurchaseReceiptId, input.Reason, input.Notes, context.UtcNow);
        await returns.AddAsync(purchaseReturn, cancellationToken).ConfigureAwait(false);

        var lines = await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var receiptIds = (await receipts.ListAsync(r => r.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
        var candidates = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var written = new List<PurchaseReturnLine>();
        var total = 0m;
        var inputs = input.Lines ?? [];
        for (var index = 0; index < inputs.Count; index++)
        {
            var receiptLine = FindReceiptLine(candidates, inputs[index], input.PurchaseReceiptId, index);
            var orderLine = lines.First(l => l.Id == receiptLine.PurchaseOrderLineId);
            var quantity = ProcurementDecimal.Round(inputs[index].QuantityReturned!.Value, 4);
            if (quantity > receiptLine.Returnable)
            {
                throw ProcurementErrors.RuleViolation(
                    Field(index, "quantity_returned"),
                    $"Line {orderLine.LineNumber.ToString(CultureInfo.InvariantCulture)}: at most {ProcurementDecimal.Text(receiptLine.Returnable, 4)} can still be returned from this receipt.");
            }

            var lineTotal = ProcurementDecimal.Round(quantity * orderLine.UnitPrice);
            var returned = new PurchaseReturnLine(purchaseReturn.Id, orderLine.Id, quantity, ProcurementDecimal.Round(orderLine.UnitPrice, 4), lineTotal);
            returned.AssignTenant(context.TenantId);
            returned.Describe(receiptLine.Id, inputs[index].Reason);
            await returnLines.AddAsync(returned, cancellationToken).ConfigureAwait(false);
            written.Add(returned);
            receiptLine.RecordReturned(quantity);
            receiptLines.Update(receiptLine);
            orderLine.RecordReturned(quantity, credit);
            orderLines.Update(orderLine);
            total += lineTotal;
        }

        if (!credit)
        {
            PurchaseOrderReceivingStatus.Refresh(order, lines);
        }

        purchaseReturn.SetTotal(ProcurementDecimal.Round(total));
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["return_number"] = number, ["total"] = purchaseReturn.TotalAmount };
        await journal.RecordAsync(order.Id, "return_created", payload, cancellationToken).ConfigureAwait(false);
        return (purchaseReturn, written);
    }
}
