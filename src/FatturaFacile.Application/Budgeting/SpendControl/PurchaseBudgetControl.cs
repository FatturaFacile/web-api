// <copyright file="PurchaseBudgetControl.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Turns requisitions and orders into spend requests and commitments.</summary>
/// <param name="guard">The guard.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="availability">The availability.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="orderItems">The order items.</param>
/// <param name="clock">The clock.</param>
public sealed class PurchaseBudgetControl(
    BudgetSpendGuard guard,
    BudgetCommitmentLedger ledger,
    BudgetAvailabilityCalculator availability,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseOrderItem> orderItems,
    IDateTimeProvider clock) : IPurchaseBudgetControl
{
    private static readonly string[] CommittingRequisitions =
    [
        RequisitionStatuses.Approved, RequisitionStatuses.Sourcing, RequisitionStatuses.Ordered,
        RequisitionStatuses.PartiallyConverted, RequisitionStatuses.Converted,
    ];

    private static readonly string[] CommittingOrders =
    [
        PurchaseOrderStatus.Approved, PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.Received, PurchaseOrderStatus.Closed,
    ];

    /// <inheritdoc/>
    public Task CheckAsync(PurchaseRequisition requisition, string stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return guard.EnforceAsync(
            new SpendRequest
            {
                SourceType = BudgetSourceTypes.Requisition,
                SourceId = requisition.Id,
                SourceNumber = requisition.RequisitionNumber,
                Stage = stage,
                Amount = requisition.TotalEstimatedAmount,
                CostCenterId = requisition.CostCenterId,
                ProjectId = requisition.ProjectId,
                Date = DateOf(requisition),
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task CheckAsync(PurchaseOrder order, string stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return CheckOrderAsync(order, stage, cancellationToken);
    }

    /// <inheritdoc/>
    public Task SyncAsync(PurchaseRequisition requisition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return SyncRequisitionAsync(requisition, cancellationToken);
    }

    /// <inheritdoc/>
    public Task SyncAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return SyncOrderAsync(order, cancellationToken);
    }

    private DateOnly DateOf(PurchaseRequisition requisition) => requisition.RequestedDeliveryDate ?? DateOnly.FromDateTime(clock.UtcNow);

    private async Task<decimal> NetAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var net = order.TotalNet;
        if (net == 0m)
        {
            net = order.NetAmount != 0m ? order.NetAmount : order.TotalAmount - order.TaxAmount;
        }

        var version = await availability.GoverningAsync(order.Date, cancellationToken).ConfigureAwait(false);
        var currency = await availability.CurrencyAsync(version, cancellationToken).ConfigureAwait(false);
        return string.Equals(order.Currency, currency, StringComparison.Ordinal) || order.ExchangeRate <= 0m
            ? net
            : BudgetNumbers.Round(net * order.ExchangeRate, 2);
    }

    private async Task CheckOrderAsync(PurchaseOrder order, string stage, CancellationToken cancellationToken)
    {
        var request = new SpendRequest
        {
            SourceType = BudgetSourceTypes.PurchaseOrder,
            SourceId = order.Id,
            SourceNumber = order.OrderNumber,
            Stage = stage,
            Amount = await NetAsync(order, cancellationToken).ConfigureAwait(false),
            CostCenterId = order.CostCenterId,
            ProjectId = order.ProjectId,
            Date = order.Date,
            ReplacesRequisitionId = order.PurchaseRequisitionId,
        };
        _ = await guard.EnforceAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task SyncRequisitionAsync(PurchaseRequisition requisition, CancellationToken cancellationToken)
    {
        if (!CommittingRequisitions.Contains(requisition.Status, StringComparer.Ordinal))
        {
            await ledger.ReleaseAsync(BudgetSourceTypes.Requisition, requisition.Id, "not_approved", cancellationToken).ConfigureAwait(false);
            return;
        }

        var date = DateOf(requisition);
        await ledger.SyncAsync(
            new CommitmentFacts
            {
                SourceType = BudgetSourceTypes.Requisition,
                SourceId = requisition.Id,
                SourceNumber = requisition.RequisitionNumber,
                CostCenterId = requisition.CostCenterId,
                ProjectId = requisition.ProjectId,
                Date = date,
                Currency = requisition.Currency,
                Amount = requisition.TotalEstimatedAmount,
            },
            cancellationToken).ConfigureAwait(false);
        await ledger.ReconcileRequisitionAsync(requisition.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task SyncOrderAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        if (string.Equals(order.Status, PurchaseOrderStatus.Cancelled, StringComparison.Ordinal))
        {
            await ledger.ReleaseAsync(BudgetSourceTypes.PurchaseOrder, order.Id, "cancelled", cancellationToken).ConfigureAwait(false);
        }
        else if (CommittingOrders.Contains(order.Status, StringComparer.Ordinal))
        {
            var amount = await NetAsync(order, cancellationToken).ConfigureAwait(false);
            var consumed = string.Equals(order.Status, PurchaseOrderStatus.Closed, StringComparison.Ordinal)
                ? amount
                : BudgetNumbers.Round(amount * await ConsumedShareAsync(order.Id, cancellationToken).ConfigureAwait(false), 2);
            await ledger.SyncAsync(
                new CommitmentFacts
                {
                    SourceType = BudgetSourceTypes.PurchaseOrder,
                    SourceId = order.Id,
                    SourceNumber = order.PoNumber ?? order.OrderNumber,
                    ParentSourceId = order.PurchaseRequisitionId,
                    CostCenterId = order.CostCenterId,
                    ProjectId = order.ProjectId,
                    Date = order.Date,
                    Currency = order.Currency,
                    Amount = amount,
                    Consumed = consumed,
                },
                cancellationToken).ConfigureAwait(false);
        }
        else
        {
            return;
        }

        if (order.PurchaseRequisitionId is { } requisition)
        {
            await ledger.ReconcileRequisitionAsync(requisition, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<decimal> ConsumedShareAsync(Guid orderId, CancellationToken cancellationToken)
    {
        // Value of what was received, invoiced or cancelled per line, as a share of the order.
        var lines = await orderLines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var parts = lines
            .Select(l => (Net: l.LineNetAmount, l.QuantityOrdered, Done: Math.Max(l.QuantityReceived, Math.Max(l.QuantityInvoiced, l.QuantityCancelled))))
            .ToList();
        if (parts.Count == 0)
        {
            var items = await orderItems.ListAsync(i => i.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
            parts = [.. items.Select(i => (Net: i.LineTotal, QuantityOrdered: i.Quantity, Done: i.QuantityReceived))];
        }

        var total = parts.Sum(p => p.Net);
        return total <= 0m ? 0m : parts.Sum(p => p.Net * Math.Min(1m, p.Done / p.QuantityOrdered)) / total;
    }
}
