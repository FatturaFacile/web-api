// <copyright file="SupplierConfirmationRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Records the order confirmation of the supplier (Laravel "SupplierConfirmationService::record"): the confirmed quantities,
/// prices and delivery days and their variances against the order. A confirmation within the tolerance of the supplier is
/// accepted and applied at once; one beyond it (any quantity variance, or a price variance above the tolerance) waits for a
/// buyer. A newer confirmation replaces the ones that still wait.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="confirmationLines">The lines of the confirmations.</param>
/// <param name="applier">The application of a confirmation to the order.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant, the user, the clock and the calendar.</param>
public sealed class SupplierConfirmationRecorder(
    SupplierAccess suppliers,
    IRepository<PurchaseOrderLine> lines,
    IRepository<PurchaseOrderConfirmation> confirmations,
    IRepository<PurchaseOrderConfirmationLine> confirmationLines,
    OrderConfirmationApplier applier,
    PurchaseOrderJournal journal,
    FulfilmentContext context)
{
    /// <summary>
    /// Records a confirmation of an order in a status the supplier can confirm; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="input">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new confirmation and its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line is not part of the order (422).</exception>
    public Task<(PurchaseOrderConfirmation Confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> Lines)> RecordAsync(PurchaseOrder order, OrderConfirmationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(input);
        return RecordCoreAsync(order, input, cancellationToken);
    }

    private static string Field(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".purchase_order_line_id";

    private static DateOnly? DayOf(string? text) => ProcurementInputs.LooseDay(text);

    private static Dictionary<Guid, OrderConfirmationLineInput> GivenLines(OrderConfirmationInput input, List<PurchaseOrderLine> orderLines)
    {
        var given = new Dictionary<Guid, OrderConfirmationLineInput>();
        var inputs = input.Lines ?? [];
        for (var index = 0; index < inputs.Count; index++)
        {
            var id = inputs[index].PurchaseOrderLineId;
            if (id is not { } lineId || orderLines.TrueForAll(l => l.Id != lineId))
            {
                throw ProcurementErrors.RuleViolation(Field(index), $"Line {(index + 1).ToString(CultureInfo.InvariantCulture)} does not belong to the purchase order.");
            }

            given[lineId] = inputs[index];
        }

        return given;
    }

    private async Task<(PurchaseOrderConfirmation Confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> Lines)> RecordCoreAsync(PurchaseOrder order, OrderConfirmationInput input, CancellationToken cancellationToken)
    {
        // Two confirmations recorded at the same time: the second one finds the revision moved and is refused.
        order.ReviseCollaboration();
        var from = order.Status;
        var supplier = await suppliers.RequireAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        var tolerance = supplier.PriceTolerancePercent ?? 0m;
        var orderLines = (await lines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var given = GivenLines(input, orderLines);
        var number = input.ConfirmationNumber!.Trim();
        await SupersedePendingAsync(order, number, cancellationToken).ConfigureAwait(false);

        var user = context.UserId;
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var confirmation = new PurchaseOrderConfirmation(order.Id, number, DayOf(input.ConfirmedAt) ?? today);
        confirmation.AssignTenant(context.TenantId);
        confirmation.RecordedBy(user, input.Notes);
        await confirmations.AddAsync(confirmation, cancellationToken).ConfigureAwait(false);

        var written = new List<PurchaseOrderConfirmationLine>(orderLines.Count);
        var priceTotal = 0m;
        var quantityTotal = 0m;
        var differs = false;
        var review = false;
        DateOnly? promised = null;
        var defaultDay = DayOf(input.ConfirmedDeliveryDate);
        foreach (var orderLine in orderLines)
        {
            var own = given.GetValueOrDefault(orderLine.Id);
            var requested = orderLine.ExpectedDeliveryDate ?? order.ExpectedDeliveryDate;
            var day = DayOf(own?.ConfirmedDeliveryDate) ?? defaultDay ?? requested;
            var quantity = ProcurementDecimal.Round(own?.ConfirmedQuantity ?? orderLine.QuantityOrdered, 4);
            var price = ProcurementDecimal.Round(own?.ConfirmedUnitPrice ?? orderLine.UnitPrice, 4);
            var variance = ConfirmationVarianceCalculator.Calculate(orderLine, quantity, price, requested, day, own?.VarianceReason);
            var line = new PurchaseOrderConfirmationLine(confirmation.Id, orderLine.Id, orderLine.QuantityOrdered, quantity, orderLine.UnitPrice, price);
            line.AssignTenant(context.TenantId);
            line.ApplyVariance(variance);
            await confirmationLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
            priceTotal += variance.LineTotalVariance;
            quantityTotal += variance.QuantityVariance;
            differs |= ConfirmationVarianceCalculator.Differs(variance);
            review |= ConfirmationVarianceCalculator.NeedsReview(variance, tolerance);
            promised = day is { } later && (promised is null || later > promised) ? later : promised;
        }

        confirmation.Assess(differs, review, ProcurementDecimal.Round(priceTotal), ProcurementDecimal.Round(quantityTotal, 4), promised);
        if (review)
        {
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["confirmation_number"] = number,
                ["price_variance_total"] = confirmation.PriceVarianceTotal,
                ["quantity_variance_total"] = confirmation.QuantityVarianceTotal,
            };
            await journal.RecordAsync(order.Id, "confirmation_pending_review", payload, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            confirmation.MarkApplied(context.UtcNow);
            await applier.ApplyAsync(order, confirmation, written, applyPrice: false, from, cancellationToken).ConfigureAwait(false);
        }

        return (confirmation, written);
    }

    private async Task SupersedePendingAsync(PurchaseOrder order, string newNumber, CancellationToken cancellationToken)
    {
        var pending = await confirmations.ListAsync(c => c.PurchaseOrderId == order.Id && c.ReviewStatus == ConfirmationReviewStatuses.Pending, cancellationToken).ConfigureAwait(false);
        foreach (var old in pending)
        {
            old.Reject(context.UserId, context.UtcNow, "Superseded by confirmation " + newNumber + ".");
            confirmations.Update(old);
        }
    }
}
