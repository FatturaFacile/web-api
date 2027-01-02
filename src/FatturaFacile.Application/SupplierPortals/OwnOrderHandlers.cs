// <copyright file="OwnOrderHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The purchase orders of the supplier: list, detail, workspace, confirmation and shared files.</summary>
/// <param name="desk">Reads the orders of the session.</param>
/// <param name="store">The data.</param>
/// <param name="recorder">Writes the supplier confirmation, as Purchases does.</param>
/// <param name="files">The stored files.</param>
/// <param name="activity">The activity log.</param>
/// <param name="context">The clock and the unit of work.</param>
public sealed class OwnOrderHandlers(
    OwnOrderDesk desk,
    OrderCollaborationStore store,
    SupplierConfirmationRecorder recorder,
    RfqFileStorage files,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListOwnOrdersQuery, IReadOnlyList<OwnOrderDto>>,
      IRequestHandler<GetOwnOrderQuery, OwnOrderDetailDto>,
      IRequestHandler<GetOwnOrderWorkspaceQuery, OrderWorkspaceDto>,
      IRequestHandler<ConfirmOwnOrderCommand, OrderWorkspaceDto>,
      IRequestHandler<ListOwnOrderAttachmentsQuery, IReadOnlyList<OrderAttachmentDto>>,
      IRequestHandler<DownloadOwnOrderAttachmentQuery, RfqFile>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OwnOrderDto>> Handle(ListOwnOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return desk.ListAsync(request.Token, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OwnOrderDetailDto> Handle(GetOwnOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DetailAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderWorkspaceDto> Handle(GetOwnOrderWorkspaceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return WorkspaceAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderWorkspaceDto> Handle(ConfirmOwnOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ConfirmAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<OrderAttachmentDto>> Handle(ListOwnOrderAttachmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AttachmentsAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RfqFile> Handle(DownloadOwnOrderAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    private async Task<OwnOrderDetailDto> DetailAsync(GetOwnOrderQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        return await desk.DetailAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OrderWorkspaceDto> WorkspaceAsync(GetOwnOrderWorkspaceQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        return await desk.WorkspaceAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OrderWorkspaceDto> ConfirmAsync(ConfirmOwnOrderCommand request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        var order = session.Order;
        if (string.Equals(order.Status, PurchaseOrderStatus.Confirmed, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("order_already_confirmed", "status", "The order is already confirmed.");
        }

        if (!string.Equals(order.Status, PurchaseOrderStatus.Sent, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("order_not_confirmable", "status", "The order cannot be confirmed in its current status.");
        }

        if (await store.HasOpenProposalAsync(order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("confirm_blocked_by_proposal", "status", "A change proposal is waiting for the buyer.");
        }

        var number = string.IsNullOrWhiteSpace(request.Input.ConfirmationNumber) ? "CONF-" + order.OrderNumber : request.Input.ConfirmationNumber.Trim();
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = number.Length > PurchaseOrderConfirmation.NumberMaxLength ? number[..PurchaseOrderConfirmation.NumberMaxLength] : number,
            Notes = request.Input.Notes,
        };
        var (confirmation, _) = await recorder.RecordAsync(order, input, cancellationToken).ConfigureAwait(false);
        store.Orders.Update(order);
        await activity.SupplierAsync(session.Identity, "order_confirmed", "purchase_order_confirmation", confirmation.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.WorkspaceAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<OrderAttachmentDto>> AttachmentsAsync(ListOwnOrderAttachmentsQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        var orderId = session.Order.Id;
        var shares = await store.Shares.ListAsync(s => s.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. shares.OrderBy(s => s.CreatedAt).Select(OrderAttachmentHandlers.ToDto)];
    }

    private async Task<RfqFile> DownloadAsync(DownloadOwnOrderAttachmentQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        var share = await store.Shares.GetByIdAsync(request.ShareId, cancellationToken).ConfigureAwait(false);
        if (share is null || share.PurchaseOrderId != session.Order.Id)
        {
            throw SupplierPortalErrors.Missing("document");
        }

        var file = await files.LoadAsync(share.StoragePath, share.FileName, share.MimeType, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(session.Identity, "order_attachment_downloaded", "order_attachment", share.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }
}
