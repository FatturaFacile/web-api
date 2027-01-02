// <copyright file="PurchaseOrderAmendment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Applies an approved change proposal to its purchase order: the supplier confirmation with its variances, the line
/// quantities, prices and dates, the order totals, the framework agreement and the budget commitment. Nothing is saved here.
/// </summary>
/// <param name="store">The data.</param>
/// <param name="recorder">Writes the supplier confirmation, as Purchases does.</param>
/// <param name="applier">Applies a confirmation to its order.</param>
/// <param name="contracts">The framework agreements.</param>
/// <param name="contractLines">The agreement lines.</param>
/// <param name="journal">The history of the order.</param>
/// <param name="context">The caller.</param>
public sealed class PurchaseOrderAmendment(
    OrderCollaborationStore store,
    SupplierConfirmationRecorder recorder,
    OrderConfirmationApplier applier,
    IRepository<SupplierContract> contracts,
    IRepository<SupplierContractLine> contractLines,
    PurchaseOrderJournal journal,
    SupplierPortalContext context)
{
    /// <summary>Applies the proposal.</summary>
    /// <param name="order">The order.</param>
    /// <param name="proposal">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation written; nothing for a partially received order.</returns>
    public Task<Guid?> ApplyAsync(PurchaseOrder order, OrderChangeProposal proposal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(proposal);
        return AmendAsync(order, proposal, cancellationToken);
    }

    private static void RequireCollaborative(PurchaseOrder order)
    {
        if (!OrderCollaborationRules.CollaborationStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("order_status_not_allowed", "status", "The order does not accept changes in its current status.");
        }
    }

    private static void RequireStillApplicable(IReadOnlyList<PurchaseOrderLine> lines, Dictionary<Guid, OrderChangeProposalLine> changes)
    {
        foreach (var (lineId, change) in changes)
        {
            var line = lines.FirstOrDefault(l => l.Id == lineId);
            if (line is null || line.QuantityOrdered != change.OriginalQuantity || line.UnitPrice != change.OriginalUnitPrice)
            {
                throw SupplierPortalErrors.Invalid("proposal_stale", "proposal", "The order changed after the proposal was sent.");
            }

            if ((change.ProposedQuantity ?? line.QuantityOrdered) < line.QuantityReceived)
            {
                throw SupplierPortalErrors.Invalid("proposal_quantity_below_received", "proposal", "The proposed quantity is below what was already received.");
            }
        }
    }

    private static IReadOnlyList<decimal> Cascade(string stored) =>
        PurchasePricing.NormalizeCascade(
            [.. (JsonSerializer.Deserialize<List<string>>(stored) ?? []).Select(step => decimal.Parse(step, NumberStyles.Number, CultureInfo.InvariantCulture))]);

    /// <summary>The supplier proposes the net price; the list price it derives from follows the discount cascade.</summary>
    /// <param name="line">The order line.</param>
    /// <param name="price">The proposed net price.</param>
    /// <returns>The list price.</returns>
    private static decimal ListPriceOf(PurchaseOrderLine line, decimal price)
    {
        if (line.DiscountCascade is not { Length: > 0 } stored)
        {
            return price;
        }

        var factor = PurchasePricing.CascadeFactor(Cascade(stored));
        return factor > 0m ? ProcurementDecimal.Round(price / factor, 4) : price;
    }

    private async Task<Guid?> AmendAsync(PurchaseOrder order, OrderChangeProposal proposal, CancellationToken cancellationToken)
    {
        RequireCollaborative(order);
        var proposalId = proposal.Id;
        var lines = await store.LinesOfAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var changes = (await store.ProposalLines.ListAsync(l => l.ProposalId == proposalId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(l => l.PurchaseOrderLineId);
        RequireStillApplicable(lines, changes);
        var grossBefore = order.TotalGross;
        var statusBefore = order.Status;
        var confirmationId = string.Equals(statusBefore, PurchaseOrderStatus.PartiallyReceived, StringComparison.Ordinal)
            ? (Guid?)null
            : await ConfirmAsync(order, proposal, [.. changes.Values], statusBefore, cancellationToken).ConfigureAwait(false);

        // The confirmation wrote the confirmed quantities and dates on the lines: the amendment goes on from those
        // instances, or saving an earlier copy of a line would put the old values back.
        lines = await store.TrackedAsync(lines, cancellationToken).ConfigureAwait(false);
        var netDelta = 0m;
        var closedChanged = false;
        foreach (var line in lines)
        {
            if (!changes.TryGetValue(line.Id, out var change))
            {
                continue;
            }

            var (delta, closed) = await ApplyLineAsync(line, change, cancellationToken).ConfigureAwait(false);
            netDelta += delta;
            closedChanged |= closed;
        }

        await AdjustContractAsync(order, netDelta, cancellationToken).ConfigureAwait(false);
        var net = lines.Sum(l => l.LineNetAmount);
        var tax = lines.Sum(l => l.LineTaxAmount);
        order.SetTotals(net, tax, net + tax);
        if (lines.Max(l => l.ExpectedDeliveryDate) is { } latest)
        {
            order.Reschedule(latest);
        }

        if (string.Equals(statusBefore, PurchaseOrderStatus.PartiallyReceived, StringComparison.Ordinal) && closedChanged && lines.All(l => l.IsClosed))
        {
            PurchaseOrderReceivingStatus.Refresh(order, [.. lines]);
        }

        store.Orders.Update(order);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["proposal_id"] = proposal.Id,
            ["previous_total_gross"] = grossBefore,
            ["total_gross"] = order.TotalGross,
        };
        await journal.RecordAsync(order.Id, "amended_from_supplier_proposal", payload, cancellationToken).ConfigureAwait(false);
        return confirmationId;
    }

    private async Task<Guid> ConfirmAsync(PurchaseOrder order, OrderChangeProposal proposal, IReadOnlyList<OrderChangeProposalLine> changes, string statusBefore, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var earlier = await store.Confirmations.ListAsync(c => c.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var number = order.OrderNumber + "/R" + (earlier.Count + 1).ToString(CultureInfo.InvariantCulture);
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = number.Length > PurchaseOrderConfirmation.NumberMaxLength ? number[^PurchaseOrderConfirmation.NumberMaxLength..] : number,
            Notes = proposal.HeaderNote,
            Lines =
            [
                .. changes.Select(c => new OrderConfirmationLineInput
                {
                    PurchaseOrderLineId = c.PurchaseOrderLineId,
                    ConfirmedQuantity = c.ProposedQuantity ?? c.OriginalQuantity,
                    ConfirmedUnitPrice = c.ProposedUnitPrice ?? c.OriginalUnitPrice,
                    ConfirmedDeliveryDate = (c.ProposedDeliveryDate ?? c.OriginalDeliveryDate)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    VarianceReason = c.Note,
                }),
            ],
        };
        var (confirmation, confirmationLines) = await recorder.RecordAsync(order, input, cancellationToken).ConfigureAwait(false);
        if (confirmation.IsPending)
        {
            // The buyer is approving the change now, so the confirmation does not wait for a second review.
            confirmation.Approve(context.UserId, context.Now, proposal.DecisionReason, priceApplied: true);
            confirmation.MarkApplied(context.Now);
            await applier.ApplyAsync(order, confirmation, confirmationLines, applyPrice: false, statusBefore, cancellationToken).ConfigureAwait(false);
        }

        return confirmation.Id;
    }

    private async Task<(decimal NetDelta, bool ClosedChanged)> ApplyLineAsync(PurchaseOrderLine line, OrderChangeProposalLine change, CancellationToken cancellationToken)
    {
        var oldQuantity = line.QuantityOrdered;
        var quantity = change.ProposedQuantity ?? oldQuantity;
        var price = change.ProposedUnitPrice ?? line.UnitPrice;
        var quantityChanged = quantity != oldQuantity;
        var priceChanged = price != line.UnitPrice;
        var netDelta = 0m;
        var closedChanged = false;
        if (quantityChanged || priceChanged)
        {
            var net = ProcurementDecimal.Round(quantity * price);
            netDelta = net - line.LineNetAmount;

            var listPrice = priceChanged ? ListPriceOf(line, price) : line.ListUnitPrice;
            line.Revalue(price, listPrice, net, PurchasePricing.Tax(net, line.TaxRate));
        }

        if (quantityChanged)
        {
            var closed = line.QuantityReceived > 0m && line.QuantityReceived >= quantity - line.QuantityCancelled;
            closedChanged = closed != line.IsClosed;
            line.Amend(quantity, PurchasePricing.ToBase(quantity, line.UomConversionFactor), closed);
        }

        if (change.ProposedDeliveryDate is { } day)
        {
            line.SetExpectedDelivery(day);
        }

        store.Lines.Update(line);
        if (quantityChanged && line.SupplierContractLineId is { } contractLineId
            && await contractLines.GetByIdAsync(contractLineId, cancellationToken).ConfigureAwait(false) is { } contractLine)
        {
            contractLine.AdjustRelease(quantity - oldQuantity);
            contractLines.Update(contractLine);
        }

        return (netDelta, closedChanged);
    }

    private async Task AdjustContractAsync(PurchaseOrder order, decimal delta, CancellationToken cancellationToken)
    {
        if (order.SupplierContractId is not { } contractId || delta == 0m
            || await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false) is not { } contract)
        {
            return;
        }

        if (delta > 0m && contract.TotalCommittedAmount > 0m && contract.ConsumedAmount + delta > contract.TotalCommittedAmount)
        {
            throw SupplierPortalErrors.Invalid("contract_exceeded", "proposal", "The change exceeds the remaining amount of the framework agreement.");
        }

        contract.AdjustConsumption(delta);
        contracts.Update(contract);
    }
}
