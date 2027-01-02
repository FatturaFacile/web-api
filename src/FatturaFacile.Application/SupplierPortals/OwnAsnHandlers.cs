// <copyright file="OwnAsnHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The shipping notices of a supplier on its portal. Only the notices of the supplier the session identifies are ever
/// reachable.
/// </summary>
/// <param name="sessions">The portal sessions.</param>
/// <param name="workshop">The notices and orders.</param>
/// <param name="announcer">Announces submissions.</param>
/// <param name="documents">Prints the documents.</param>
/// <param name="activity">The activity log.</param>
/// <param name="sequence">Numbers the notices.</param>
/// <param name="context">The clock, paging and unit of work.</param>
public sealed class OwnAsnHandlers(
    SupplierPortalSessions sessions,
    AsnWorkshop workshop,
    AsnAnnouncer announcer,
    AsnDocuments documents,
    SupplierActivityRecorder activity,
    IDocumentSequence sequence,
    SupplierPortalContext context)
    : IRequestHandler<ListOwnAsnsQuery, GridPagedResult<AsnDto>>,
      IRequestHandler<GetOwnAsnQuery, AsnDto>,
      IRequestHandler<CreateOwnAsnCommand, AsnDto>,
      IRequestHandler<UpdateOwnAsnCommand, AsnDto>,
      IRequestHandler<SubmitOwnAsnCommand, AsnDto>,
      IRequestHandler<CancelOwnAsnCommand, AsnDto>,
      IRequestHandler<DownloadOwnAsnDocumentQuery, RfqFile>
{
    private const string Subject = "supplier_asn";

    /// <inheritdoc />
    public Task<GridPagedResult<AsnDto>> Handle(ListOwnAsnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(GetOwnAsnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(CreateOwnAsnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(UpdateOwnAsnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return UpdateAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(SubmitOwnAsnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SubmitAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AsnDto> Handle(CancelOwnAsnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CancelAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<RfqFile> Handle(DownloadOwnAsnDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    private static void RequireReceivable(PurchaseOrder order)
    {
        if (!OrderCollaborationRules.CollaborationStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("order_not_receivable", "purchase_order_id", "The order cannot receive goods any more.");
        }
    }

    private async Task<(SupplierPortalIdentity Identity, SupplierAsn Asn)> OpenAsync(string? token, Guid id, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var asn = await workshop.Store.Asns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return asn is not null && asn.SupplierId == identity.Supplier.Id ? (identity, asn) : throw SupplierPortalErrors.Missing("asn");
    }

    private async Task<GridPagedResult<AsnDto>> ListAsync(ListOwnAsnsQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var query = workshop.Store.Asns.Query().Where(a => a.SupplierId == supplierId);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.PurchaseOrderId is { } orderId)
        {
            query = query.Where(a => a.PurchaseOrderId == orderId);
        }

        return await context.Paging.PageAsync<SupplierAsn, AsnDto>(
            query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
            request.Page,
            request.PerPage,
            rows => workshop.Reader.ReadHeadersAsync(rows, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> GetAsync(GetOwnAsnQuery request, CancellationToken cancellationToken)
    {
        var (_, asn) = await OpenAsync(request.Token, request.Id, cancellationToken).ConfigureAwait(false);
        return await workshop.Reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> CreateAsync(CreateOwnAsnCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var order = await workshop.Orders.RequireOwnOrderAsync(identity.Supplier.Id, request.Input.PurchaseOrderId!.Value, cancellationToken).ConfigureAwait(false);
        RequireReceivable(order);
        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var number = await sequence.NextAsync(DocumentTypes.SupplierShippingNotice, context.Now.Year, cancellationToken).ConfigureAwait(false);
            var asn = new SupplierAsn
            {
                SupplierId = identity.Supplier.Id,
                PurchaseOrderId = order.Id,
                AsnNumber = number.Number,
                ShipDate = request.Input.ShipDate!.Value,
                CreatedByUserId = identity.User?.Id,
            };
            asn.AssignTenant(identity.Supplier.TenantId);
            await workshop.Store.Asns.AddAsync(asn, cancellationToken).ConfigureAwait(false);
            await workshop.Writer.WriteAsync(asn, order, request.Input, cancellationToken).ConfigureAwait(false);
            await activity.SupplierAsync(identity, "asn_created", Subject, asn.Id, request.Client, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return await workshop.Reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<AsnDto> UpdateAsync(UpdateOwnAsnCommand request, CancellationToken cancellationToken)
    {
        var (identity, asn) = await OpenAsync(request.Token, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(asn.Status, SupplierAsnStatuses.Draft, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("asn_not_editable", "status", "Only a draft can be edited.");
        }

        var order = await workshop.Orders.RequireOrderAsync(asn.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        RequireReceivable(order);
        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await workshop.Writer.WriteAsync(asn, order, request.Input, cancellationToken).ConfigureAwait(false);
            workshop.Store.Asns.Update(asn);
            await activity.SupplierAsync(identity, "asn_updated", Subject, asn.Id, request.Client, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return await workshop.Reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> SubmitAsync(SubmitOwnAsnCommand request, CancellationToken cancellationToken)
    {
        var (identity, asn) = await OpenAsync(request.Token, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(asn.Status, SupplierAsnStatuses.Draft, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("asn_not_submittable", "status", "Only a draft can be submitted.");
        }

        var order = await workshop.Orders.RequireOrderAsync(asn.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        RequireReceivable(order);
        var lines = await workshop.Reader.LinesAsync(asn.Id, cancellationToken).ConfigureAwait(false);
        _ = await workshop.Writer.CheckAsync(
            order,
            asn.Id,
            [.. lines.Select(l => new AsnLineInput(l.PurchaseOrderLineId, l.QuantityShipped, l.SupplierLotNumber, l.ProductionDate, l.LotExpiryDate, l.Notes))],
            cancellationToken).ConfigureAwait(false);

        // Two submissions on the same order at the same time would both see the same open quantity.
        order.ReviseCollaboration();
        workshop.Orders.Orders.Update(order);
        asn.Status = SupplierAsnStatuses.Submitted;
        asn.SubmittedAt = context.Now;
        workshop.Store.Asns.Update(asn);
        await activity.SupplierAsync(identity, "asn_submitted", Subject, asn.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await announcer.SubmittedAsync(asn, order, identity.Supplier, cancellationToken).ConfigureAwait(false);
        return await workshop.Reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AsnDto> CancelAsync(CancelOwnAsnCommand request, CancellationToken cancellationToken)
    {
        var (identity, asn) = await OpenAsync(request.Token, request.Id, cancellationToken).ConfigureAwait(false);
        if (asn.Status is not (SupplierAsnStatuses.Draft or SupplierAsnStatuses.Submitted))
        {
            throw SupplierPortalErrors.Invalid("asn_not_cancellable", "status", "The notice can no longer be cancelled.");
        }

        await workshop.Writer.ReleaseUnitsAsync(asn.Id, cancellationToken).ConfigureAwait(false);
        asn.Status = SupplierAsnStatuses.Cancelled;
        asn.CancelledAt = context.Now;
        asn.CancelReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        workshop.Store.Asns.Update(asn);
        await activity.SupplierAsync(identity, "asn_cancelled", Subject, asn.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await workshop.Reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RfqFile> DownloadAsync(DownloadOwnAsnDocumentQuery request, CancellationToken cancellationToken)
    {
        var (_, asn) = await OpenAsync(request.Token, request.Id, cancellationToken).ConfigureAwait(false);
        return await documents.RenderAsync(asn, request.Labels, request.Sscc, cancellationToken).ConfigureAwait(false);
    }
}
