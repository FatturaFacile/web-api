// <copyright file="OwnOrderDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Reads the purchase orders of the supplier of a session.</summary>
/// <param name="sessions">The supplier sessions.</param>
/// <param name="store">The data.</param>
/// <param name="catalogs">The catalogue of the suppliers.</param>
/// <param name="itemIndex">The stock item each order line delivers, as the goods receipt resolves it.</param>
/// <param name="quantities">The quantities still to announce.</param>
public sealed class OwnOrderDesk(SupplierPortalSessions sessions, OrderCollaborationStore store, IRepository<SupplierCatalog> catalogs, OrderLineItemIndex itemIndex, AsnQuantityCalculator quantities)
{
    private const int MaxOrders = 200;

    /// <summary>Opens the session on an order of its supplier.</summary>
    /// <param name="token">The session token.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session and the order.</returns>
    public async Task<OwnOrderSession> OpenAsync(string? token, Guid orderId, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var order = await store.RequireOwnOrderAsync(identity.Supplier.Id, orderId, cancellationToken).ConfigureAwait(false);
        return new OwnOrderSession(identity, order);
    }

    /// <summary>The orders of the supplier, newest first.</summary>
    /// <param name="token">The session token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    public async Task<IReadOnlyList<OwnOrderDto>> ListAsync(string? token, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var statuses = OrderCollaborationRules.VisibleOrderStatuses.ToList();
        var orders = await store.Orders.ListAsync(o => o.SupplierId == supplierId && statuses.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        return
        [
            .. orders.OrderByDescending(o => o.Date).ThenByDescending(o => o.CreatedAt).Take(MaxOrders).Select(o => new OwnOrderDto(
                o.Id,
                o.OrderNumber,
                o.Status,
                o.Date,
                o.ExpectedDeliveryDate,
                o.Currency,
                ProcurementDecimal.Text(o.TotalNet, 2),
                ProcurementDecimal.Text(o.TotalGross, 2))),
        ];
    }

    /// <summary>An order with its lines.</summary>
    /// <param name="session">The session on the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    public Task<OwnOrderDetailDto> DetailAsync(OwnOrderSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return ReadDetailAsync(session, cancellationToken);
    }

    /// <summary>The order as the supplier works on it.</summary>
    /// <param name="session">The session on the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workspace.</returns>
    public Task<OrderWorkspaceDto> WorkspaceAsync(OwnOrderSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return ReadWorkspaceAsync(session, cancellationToken);
    }

    /// <summary>
    /// Whether a shipping notice must state an expiry date: the item is tracked by lot or serial and has a shelf life. A
    /// line without a stock item (a service, a purchase not kept in stock) requires none.
    /// </summary>
    /// <param name="item">The stock item the line delivers.</param>
    /// <returns>Whether the expiry date is required.</returns>
    private static bool ExpiryRequired(StockItem? item)
    {
        var requirements = TrackingRequirements.Of(item);
        var tracked = requirements.LotRequired || requirements.SerialRequired;
        var rotated = !string.Equals(item?.ShelfLifeTrackingMode ?? StockItem.TrackingNone, StockItem.TrackingNone, StringComparison.Ordinal);
        return tracked && (requirements.ExpiryRequired || rotated);
    }

    private static OrderWorkspaceLineDto Line(PurchaseOrderLine l, string? partNumber, StockItem? item, AsnCapacity capacity) => new(
        l.Id,
        l.LineNumber,
        l.Description,
        partNumber,
        l.Uom,
        ProcurementDecimal.Text(l.QuantityOrdered, 4),
        ProcurementDecimal.Text(l.QuantityCancelled, 4),
        ProcurementDecimal.Text(l.QuantityReceived, 4),
        ProcurementDecimal.Text(l.IsClosed ? 0m : Math.Max(0m, l.QuantityOrdered - l.QuantityCancelled - l.QuantityReceived), 4),
        ProcurementDecimal.Text(l.UnitPrice, 4),
        ProcurementDecimal.Text(l.TaxRate, 2),
        ProcurementDecimal.Text(l.LineNetAmount, 2),
        l.ExpectedDeliveryDate,
        ProcurementDecimal.Text(l.QuantityConfirmed, 4),
        l.ConfirmedDeliveryDate,
        l.PromisedDeliveryDate,
        l.IsClosed,
        TrackingRequirements.Of(item).LotRequired,
        ExpiryRequired(item),
        ProcurementDecimal.Text(capacity.Reserved, 4),
        ProcurementDecimal.Text(capacity.Shippable, 4),
        ProcurementDecimal.Text(capacity.MaxShippable, 4));

    private async Task<OwnOrderDetailDto> ReadDetailAsync(OwnOrderSession session, CancellationToken cancellationToken)
    {
        var order = session.Order;
        var lines = await store.LinesOfAsync(order.Id, cancellationToken).ConfigureAwait(false);
        return new OwnOrderDetailDto(
            order.Id,
            order.OrderNumber,
            order.Status,
            order.Date,
            order.ExpectedDeliveryDate,
            order.Currency,
            ProcurementDecimal.Text(order.TotalNet, 2),
            ProcurementDecimal.Text(order.TotalTax, 2),
            ProcurementDecimal.Text(order.TotalGross, 2),
            order.PaymentTermsCode,
            order.SupplierConfirmationNumber,
            [
                .. lines.Select(l => new OwnOrderLineDto(
                    l.Id,
                    l.LineNumber,
                    l.Description,
                    l.Uom,
                    ProcurementDecimal.Text(l.QuantityOrdered, 4),
                    ProcurementDecimal.Text(l.QuantityReceived, 4),
                    ProcurementDecimal.Text(l.UnitPrice, 4),
                    ProcurementDecimal.Text(l.TaxRate, 2),
                    ProcurementDecimal.Text(l.LineNetAmount, 2),
                    l.ExpectedDeliveryDate)),
            ]);
    }

    private async Task<OrderWorkspaceDto> ReadWorkspaceAsync(OwnOrderSession session, CancellationToken cancellationToken)
    {
        var order = session.Order;
        var orderId = order.Id;
        var lines = await store.LinesOfAsync(orderId, cancellationToken).ConfigureAwait(false);
        var catalogIds = lines.Where(l => l.SupplierCatalogId is not null).Select(l => l.SupplierCatalogId!.Value).Distinct().ToList();
        var partNumbers = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.SupplierPartNumber);
        var items = await itemIndex.ForLinesAsync([.. lines], cancellationToken).ConfigureAwait(false);
        var proposals = await store.Proposals.ListAsync(p => p.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var open = proposals.FirstOrDefault(p => string.Equals(p.Status, OrderCollaborationRules.Pending, StringComparison.Ordinal));
        var latest = proposals.OrderByDescending(p => p.SubmittedAt).FirstOrDefault();
        var confirmation = (await store.Confirmations.ListAsync(c => c.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefault();
        var shared = await store.Shares.ListAsync(s => s.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var collaborative = OrderCollaborationRules.CollaborationStatuses.Contains(order.Status, StringComparer.Ordinal);
        var confirmed = order.ConfirmedAt is not null || string.Equals(order.Status, PurchaseOrderStatus.Confirmed, StringComparison.Ordinal);
        var state = confirmed ? "confirmed" : "not_confirmed";
        if (open is not null)
        {
            state = "change_pending";
        }

        var capacity = await quantities.ForLinesAsync(order.SupplierId, lines, excludeAsnId: null, cancellationToken).ConfigureAwait(false);
        var collaboration = new OrderCollaborationDto(
            state,
            open?.Id,
            latest is null ? null : new LatestProposalDto(latest.Id, latest.Status, latest.DecisionReason, latest.DecidedAt),
            open is null && string.Equals(order.Status, PurchaseOrderStatus.Sent, StringComparison.Ordinal),
            open is null && collaborative,
            CanCreateAsn: collaborative,
            shared.Count);
        return new OrderWorkspaceDto(
            order.Id,
            order.OrderNumber,
            order.Status,
            order.Date,
            order.ExpectedDeliveryDate,
            order.PromisedDeliveryDate,
            order.Currency,
            ProcurementDecimal.Text(order.TotalNet, 2),
            ProcurementDecimal.Text(order.TotalTax, 2),
            ProcurementDecimal.Text(order.TotalGross, 2),
            order.PaymentTermsCode,
            order.Incoterms,
            [.. lines.Select(l => Line(l, l.SupplierCatalogId is { } catalogId ? partNumbers.GetValueOrDefault(catalogId) : null, items.GetValueOrDefault(l.Id), capacity[l.Id]))],
            confirmation is null ? null : new WorkspaceConfirmationDto(confirmation.ConfirmationNumber, confirmation.ConfirmedAt, confirmation.HasVariance),
            collaboration);
    }
}
