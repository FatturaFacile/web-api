// <copyright file="AwardRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Purchases;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="AwardRfqCommand"/> (Laravel "AwardRfqHandler").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="snapshots">The award snapshot loader.</param>
/// <param name="orderCreator">The purchase order creator.</param>
/// <param name="outcome">The invitation settlement.</param>
/// <param name="sourcing">The requisition sourcing.</param>
/// <param name="noticeSender">The notice sender.</param>
/// <param name="orderLoader">The purchase order loader.</param>
public sealed class AwardRfqCommandHandler(
    RfqWorkspace workspace,
    RfqAwardSnapshotLoader snapshots,
    RfqPurchaseOrderCreator orderCreator,
    RfqAwardOutcome outcome,
    RfqRequisitionSourcing sourcing,
    RfqNoticeSender noticeSender,
    PurchaseOrderLoader orderLoader)
    : IRequestHandler<AwardRfqCommand, AwardRfqResult>
{
    /// <inheritdoc/>
    public Task<AwardRfqResult> Handle(AwardRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NumberOf(PurchaseOrder order) => order.PoNumber ?? order.OrderNumber;

    private static void MarkAwardedLines(RfqAwardSnapshot snapshot, IReadOnlyList<AwardedItem> items)
    {
        var winners = items.Select(i => i.BidLine.Id).ToHashSet();
        foreach (var line in snapshot.BidLines.Values.SelectMany(l => l))
        {
            line.SetAwarded(winners.Contains(line.Id));
        }
    }

    private static void SettleBids(RfqAwardSnapshot snapshot, IReadOnlyList<Guid> winningBidIds)
    {
        foreach (var bid in snapshot.Bids)
        {
            if (winningBidIds.Contains(bid.Id))
            {
                bid.SetStatus(InvitationStatuses.BidAwarded);
            }
            else if (Domain.Buying.StatusMatch.In(bid.Status, InvitationStatuses.BidSubmittedStatus, InvitationStatuses.BidRevised, InvitationStatuses.BidReceived))
            {
                bid.SetStatus(InvitationStatuses.BidRejected);
            }
        }
    }

    private async Task<AwardRfqResult> HandleCoreAsync(AwardRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.CanBeAwarded(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} cannot be awarded.");
        }

        if (rfq.IsSealedAt(workspace.UtcNow))
        {
            throw ProcurementErrors.RuleViolation("sealed_bidding", "Bids are sealed until the submission deadline has passed.");
        }

        var snapshot = await snapshots.LoadAsync(rfq.Id, cancellationToken).ConfigureAwait(false);
        var items = RfqAwardPlanner.Plan(request, snapshot, workspace.Today);
        MarkAwardedLines(snapshot, items);
        var bySupplier = items
            .GroupBy(i => i.Bid.SupplierId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<AwardedItem>)[.. g]);
        var orders = new List<PurchaseOrder>();
        var numbers = new Dictionary<Guid, IReadOnlyList<string>>();
        foreach (var (supplierId, supplierItems) in bySupplier)
        {
            var order = await orderCreator.CreateAsync(rfq, supplierId, supplierItems, request.ExpectedDeliveryDate, ProcurementInputs.Text(request.Notes), cancellationToken).ConfigureAwait(false);
            orders.Add(order);
            numbers[supplierId] = [NumberOf(order)];
            foreach (var item in supplierItems)
            {
                item.RfqLine.Award(supplierId, item.BidLine.Id, order.Id);
            }
        }

        var winningBidIds = items.Select(i => i.Bid.Id).Distinct().ToList();
        SettleBids(snapshot, winningBidIds);
        snapshots.Persist(snapshot);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        await sourcing.MarkOrderedAsync(rfq, cancellationToken).ConfigureAwait(false);
        rfq.Award(
            request.IsSplit ? AwardRfqCommand.SplitMode : AwardRfqCommand.FullMode,
            workspace.UtcNow,
            workspace.UserId,
            bySupplier.Count == 1 ? bySupplier.Keys.First() : null,
            winningBidIds.Count == 1 ? winningBidIds[0] : null,
            orders.Count == 1 ? orders[0].Id : null);
        workspace.Update(rfq);
        var notices = await outcome.SettleAsync(rfq, bySupplier, numbers, request.IsSplit, snapshot.Lines.Count, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["award_mode"] = rfq.AwardMode,
            ["winning_suppliers"] = bySupplier.Keys,
            ["purchase_order_ids"] = orders.ConvertAll(o => o.Id),
        };
        await workspace.RecordAsync(rfq, "awarded", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        await noticeSender.SendAsync(notices, cancellationToken).ConfigureAwait(false);
        return new AwardRfqResult(
            await workspace.PresentAsync(rfq, RfqInclude.Detail, cancellationToken).ConfigureAwait(false),
            await orderLoader.PresentManyAsync(orders, cancellationToken).ConfigureAwait(false));
    }
}
