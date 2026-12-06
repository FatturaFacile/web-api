// <copyright file="OrderConfirmationApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Moves a confirmation of the supplier to the order (Laravel "SupplierConfirmationService::apply"): the confirmed quantities
/// and dates reach the lines, the confirmed prices replace the line prices when asked, and the promised delivery day becomes
/// the delivery date of the order. The linked sales order of a dropshipment is not updated (see the README).
/// </summary>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
public sealed class OrderConfirmationApplier(IRepository<PurchaseOrderLine> lines, IDateTimeProvider clock, PurchaseOrderJournal journal)
{
    /// <summary>
    /// Applies a confirmation; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="confirmation">The confirmation.</param>
    /// <param name="confirmationLines">The lines of the confirmation.</param>
    /// <param name="applyPrice">Whether the confirmed prices replace the prices of the order lines.</param>
    /// <param name="statusBefore">The status of the order before the confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order and its lines are changed.</returns>
    public Task ApplyAsync(PurchaseOrder order, PurchaseOrderConfirmation confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> confirmationLines, bool applyPrice, string statusBefore, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(confirmation);
        ArgumentNullException.ThrowIfNull(confirmationLines);
        ArgumentNullException.ThrowIfNull(statusBefore);
        return ApplyCoreAsync(order, confirmation, confirmationLines, applyPrice, statusBefore, cancellationToken);
    }

    private async Task ApplyCoreAsync(PurchaseOrder order, PurchaseOrderConfirmation confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> confirmationLines, bool applyPrice, string statusBefore, CancellationToken cancellationToken)
    {
        var orderLines = await lines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        DateOnly? promised = null;
        var repriced = false;
        foreach (var confirmed in confirmationLines)
        {
            if (orderLines.FirstOrDefault(l => l.Id == confirmed.PurchaseOrderLineId) is not { } line)
            {
                continue;
            }

            line.ApplyConfirmation(confirmed.ConfirmedQuantity, confirmed.ConfirmedDeliveryDate);
            if (applyPrice && confirmed.ConfirmedUnitPrice != line.UnitPrice)
            {
                var net = ProcurementDecimal.Round(line.QuantityOrdered * confirmed.ConfirmedUnitPrice);
                line.Reprice(confirmed.ConfirmedUnitPrice, net, PurchasePricing.Tax(net, line.TaxRate));
                repriced = true;
            }

            lines.Update(line);
            promised = confirmed.ConfirmedDeliveryDate is { } day && (promised is null || day > promised) ? day : promised;
        }

        if (repriced)
        {
            var net = orderLines.Sum(l => l.LineNetAmount);
            var tax = orderLines.Sum(l => l.LineTaxAmount);
            order.SetTotals(net, tax, net + tax);
        }

        order.ApplyConfirmation(confirmation.ConfirmationNumber, clock.UtcNow, promised, PurchaseOrderFulfilmentGuard.ConfirmableStatuses.Contains(statusBefore, StringComparer.Ordinal));
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["confirmation_number"] = confirmation.ConfirmationNumber,
            ["promised_delivery_date"] = promised?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["has_variance"] = confirmation.HasVariance,
            ["price_applied"] = applyPrice && repriced,
        };
        await journal.RecordAsync(order.Id, "confirmed", payload, cancellationToken).ConfigureAwait(false);
    }
}
