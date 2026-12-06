// <copyright file="DropshipDeliveryRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Records the delivery notice of the supplier of a dropshipment (Laravel "DropshipmentService::recordDelivery"): the goods
/// go through the virtual warehouse (in from the supplier, out to the customer, valued at the order cost), the received
/// quantities and the status of the order follow, and the invoicing of the customer is authorized for what was delivered. The
/// changes are saved by the caller; the event bus is not ported.
/// </summary>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="dropships">The dropshipments.</param>
/// <param name="movements">The virtual stock movements.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant and the clock.</param>
public sealed class DropshipDeliveryRecorder(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderDropship> dropships,
    IRepository<PurchaseOrderVirtualStockMovement> movements,
    IRepository<SalesOrder> salesOrders,
    PurchaseOrderJournal journal,
    FulfilmentContext context)
{
    private const string LinesField = "lines";

    /// <summary>
    /// Books the delivery.
    /// </summary>
    /// <param name="dropship">The tracked dropshipment.</param>
    /// <param name="order">The tracked supplier order, in a receivable status.</param>
    /// <param name="delivery">The validated delivery notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the delivery is booked (not saved).</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line is not on the order, a quantity exceeds the open quantity or nothing is open (422).</exception>
    public Task RecordAsync(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipDeliveryInput delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(delivery);
        return RecordCoreAsync(dropship, order, delivery, cancellationToken);
    }

    private static Dictionary<Guid, decimal?> Given(DropshipDeliveryInput delivery)
    {
        var given = new Dictionary<Guid, decimal?>();
        foreach (var line in delivery.Lines ?? [])
        {
            given[line.PurchaseOrderLineId!.Value] = line.QuantityDelivered;
        }

        return given;
    }

    private async Task RecordCoreAsync(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipDeliveryInput delivery, CancellationToken cancellationToken)
    {
        var lines = (await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var given = Given(delivery);
        if (given.Keys.Any(id => lines.TrueForAll(l => l.Id != id)))
        {
            throw ProcurementErrors.RuleViolation(LinesField, "A delivered line does not belong to the purchase order.");
        }

        var movedAt = delivery.DeliveredAt ?? context.UtcNow;
        var rate = ProcurementDecimal.Round(order.ExchangeRate, 6);
        var delivered = 0;
        foreach (var line in lines)
        {
            var open = ProcurementDecimal.Round(line.QuantityOrdered - line.QuantityCancelled - line.QuantityReceived, 4);
            var quantity = given.Count == 0 ? open : ProcurementDecimal.Round(given.GetValueOrDefault(line.Id) ?? 0m, 4);
            if (quantity <= 0m)
            {
                continue;
            }

            if (quantity > open)
            {
                throw ProcurementErrors.RuleViolation(LinesField, $"Line {line.LineNumber.ToString(CultureInfo.InvariantCulture)}: the delivered quantity exceeds the open quantity.");
            }

            await BookAsync(dropship, line, quantity, rate, movedAt, cancellationToken).ConfigureAwait(false);
            delivered++;
        }

        if (delivered == 0)
        {
            throw ProcurementErrors.RuleViolation(LinesField, "There is nothing open to deliver on this order.");
        }

        PurchaseOrderReceivingStatus.Refresh(order, lines);
        orders.Update(order);
        await AuthorizeBillingAsync(dropship, order, delivery, movedAt, (delivered, lines.TrueForAll(l => l.IsClosed)), cancellationToken).ConfigureAwait(false);
    }

    private async Task BookAsync(PurchaseOrderDropship dropship, PurchaseOrderLine line, decimal quantity, decimal rate, DateTime movedAt, CancellationToken cancellationToken)
    {
        var factor = line.UomConversionFactor;
        var quantityBase = PurchasePricing.ToBase(quantity, factor);
        var unitCostBase = ProcurementDecimal.Round(PurchasePricing.PricePerBaseUnit(line.UnitPrice, factor) * rate, 6);
        var valued = ProcurementDecimal.Round(quantityBase * unitCostBase);
        foreach (var direction in new[] { PurchaseOrderVirtualStockMovement.In, PurchaseOrderVirtualStockMovement.Out })
        {
            var movement = new PurchaseOrderVirtualStockMovement(dropship.Id, line.Id, direction, movedAt);
            movement.Value(quantityBase, line.BaseUom, unitCostBase, valued);
            movement.AssignTenant(context.TenantId);
            await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        }

        var received = ProcurementDecimal.Round(line.QuantityReceived + quantity, 4);
        var closeAt = ProcurementDecimal.Round(line.QuantityOrdered - line.QuantityCancelled, 4);
        line.RecordReceived(received, PurchasePricing.ToBase(received, factor), received >= closeAt);
        orderLines.Update(line);
    }

    private async Task AuthorizeBillingAsync(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipDeliveryInput delivery, DateTime movedAt, (int Count, bool Complete) outcome, CancellationToken cancellationToken)
    {
        var now = context.UtcNow;
        var reference = dropship.BillingAuthorizationReference ?? ("DSB-" + (order.PoNumber ?? order.OrderNumber));
        dropship.RecordDelivery(outcome.Complete, movedAt, delivery.DeliveryProofReference, delivery.SupplierShipmentReference, now, reference);
        dropships.Update(dropship);
        if (dropship.SalesOrderId is { } salesOrderId && await salesOrders.GetByIdAsync(salesOrderId, cancellationToken).ConfigureAwait(false) is { } salesOrder)
        {
            salesOrder.AuthorizeBilling(now, reference);
            salesOrders.Update(salesOrder);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["complete"] = outcome.Complete, ["reference"] = reference, ["lines"] = outcome.Count };
        await journal.RecordAsync(order.Id, "dropship_delivered", payload, cancellationToken).ConfigureAwait(false);
    }
}
