// <copyright file="OrderAttachmentHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer shares technical files of a purchase order with its supplier.</summary>
/// <param name="store">The data.</param>
/// <param name="files">The stored files.</param>
/// <param name="activity">The activity log.</param>
/// <param name="context">The caller and the unit of work.</param>
public sealed class OrderAttachmentHandlers(
    OrderCollaborationStore store,
    RfqFileStorage files,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListOrderAttachmentsQuery, IReadOnlyList<OrderAttachmentDto>>,
      IRequestHandler<UploadOrderAttachmentCommand, OrderAttachmentDto>,
      IRequestHandler<RemoveOrderAttachmentCommand, bool>,
      IRequestHandler<ShareOrderAttachmentCommand, OrderAttachmentDto>
{
    /// <summary>The view of a shared file.</summary>
    /// <param name="share">The shared file.</param>
    /// <returns>The view.</returns>
    public static OrderAttachmentDto ToDto(OrderAttachmentShare share)
    {
        ArgumentNullException.ThrowIfNull(share);
        return new(share.Id, share.PurchaseOrderId, share.PurchaseOrderLineId, share.Kind, share.Title, share.FileName, share.MimeType, share.SizeBytes, share.CreatedAt);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<OrderAttachmentDto>> Handle(ListOrderAttachmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request.OrderId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderAttachmentDto> Handle(UploadOrderAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return UploadAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(RemoveOrderAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RemoveAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderAttachmentDto> Handle(ShareOrderAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ShareAsync(request, cancellationToken);
    }

    private async Task<OrderAttachmentDto> ShareAsync(ShareOrderAttachmentCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var lineId = input.PurchaseOrderLineId;
        if (lineId is { } line && !await store.Lines.AnyAsync(l => l.Id == line && l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("attachment_line_not_in_order", "purchase_order_line_id", "The line does not belong to the order.");
        }

        var shares = await store.Shares.ListAsync(s => s.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var source = shares.FirstOrDefault(s => s.Id == input.AttachmentId)
            ?? throw SupplierPortalErrors.Invalid("attachment_not_on_order", "attachment_id", "The file is not attached to the order.");
        var existing = shares.FirstOrDefault(s => s.PurchaseOrderLineId == lineId && string.Equals(s.StoragePath, source.StoragePath, StringComparison.Ordinal));
        var share = existing is null
            ? new OrderAttachmentShare
            {
                PurchaseOrderId = order.Id,
                PurchaseOrderLineId = lineId,
                FileName = source.FileName,
                MimeType = source.MimeType,
                SizeBytes = source.SizeBytes,
                StoragePath = source.StoragePath,
                SharedBy = context.UserId,
            }
            : await store.Shares.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
        share.Kind = input.Kind!;
        share.Title = string.IsNullOrWhiteSpace(input.Title) ? null : input.Title.Trim();
        if (existing is null)
        {
            share.AssignTenant(order.TenantId);
            await store.Shares.AddAsync(share, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            store.Shares.Update(share);
        }

        await activity.BuyerAsync(order.SupplierId, "order_attachment_shared", "order_attachment", share.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(share);
    }

    private async Task<IReadOnlyList<OrderAttachmentDto>> ListAsync(Guid orderId, CancellationToken cancellationToken)
    {
        _ = await store.RequireOrderAsync(orderId, cancellationToken).ConfigureAwait(false);
        var shares = await store.Shares.ListAsync(s => s.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. shares.OrderBy(s => s.CreatedAt).Select(ToDto)];
    }

    private async Task<OrderAttachmentDto> UploadAsync(UploadOrderAttachmentCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        if (request.PurchaseOrderLineId is { } lineId
            && !await store.Lines.AnyAsync(l => l.Id == lineId && l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("attachment_line_not_in_order", "purchase_order_line_id", "The line does not belong to the order.");
        }

        var name = RfqFileStorage.Sanitize(request.FileName);
        var directory = "order-attachments/" + order.TenantId?.ToString("D") + "/" + order.Id.ToString("D");
        var stored = await files.SaveAsync(directory, new RfqFile(name, OrderCollaborationRules.MimeType(name), request.Content), cancellationToken).ConfigureAwait(false);
        var share = new OrderAttachmentShare
        {
            PurchaseOrderId = order.Id,
            PurchaseOrderLineId = request.PurchaseOrderLineId,
            Kind = request.Kind!,
            Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
            FileName = stored.FileName,
            MimeType = stored.MimeType,
            SizeBytes = stored.SizeBytes,
            StoragePath = stored.Path,
            SharedBy = context.UserId,
        };
        share.AssignTenant(order.TenantId);
        await store.Shares.AddAsync(share, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(order.SupplierId, "order_attachment_shared", "order_attachment", share.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(share);
    }

    private async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        var share = await store.Shares.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("document");
        var order = await store.RequireOrderAsync(share.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        store.Shares.Remove(share);
        await activity.BuyerAsync(order.SupplierId, "order_attachment_unshared", "order_attachment", share.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
