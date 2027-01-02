// <copyright file="OwnChangeProposalHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier proposes changes to its orders, follows them and takes them back.</summary>
/// <param name="desk">Reads the orders of the session.</param>
/// <param name="sessions">The supplier sessions.</param>
/// <param name="store">The data.</param>
/// <param name="reader">Reads proposals.</param>
/// <param name="announcer">Tells the buyers.</param>
/// <param name="activity">The activity log.</param>
/// <param name="context">The clock, the paging and the unit of work.</param>
public sealed class OwnChangeProposalHandlers(
    OwnOrderDesk desk,
    SupplierPortalSessions sessions,
    OrderCollaborationStore store,
    ChangeProposalReader reader,
    OrderProposalAnnouncer announcer,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<SubmitChangeProposalCommand, ChangeProposalDto>,
      IRequestHandler<ListOwnChangeProposalsQuery, GridPagedResult<ChangeProposalDto>>,
      IRequestHandler<GetOwnChangeProposalQuery, ChangeProposalDto>,
      IRequestHandler<WithdrawChangeProposalCommand, ChangeProposalDto>
{
    /// <inheritdoc/>
    public Task<ChangeProposalDto> Handle(SubmitChangeProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SubmitAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<ChangeProposalDto>> Handle(ListOwnChangeProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ChangeProposalDto> Handle(GetOwnChangeProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ChangeProposalDto> Handle(WithdrawChangeProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return WithdrawAsync(request, cancellationToken);
    }

    private static decimal? Changed(decimal? proposed, decimal current) =>
        proposed is { } value && ProcurementDecimal.Round(value, 4) != current ? ProcurementDecimal.Round(value, 4) : null;

    private static List<OrderChangeProposalLine> Rows(ChangeProposalInput input, IReadOnlyList<PurchaseOrderLine> lines, DateOnly today)
    {
        var rows = new List<OrderChangeProposalLine>();
        var changed = false;
        foreach (var given in input.Lines!)
        {
            var line = lines.FirstOrDefault(l => l.Id == given.PurchaseOrderLineId)
                ?? throw SupplierPortalErrors.Invalid("proposal_line_not_in_order", nameof(lines), "A line does not belong to the order.");
            var quantity = Changed(given.Quantity, line.QuantityOrdered);
            var price = Changed(given.UnitPrice, line.UnitPrice);
            var date = given.DeliveryDate == line.ExpectedDeliveryDate ? null : given.DeliveryDate;
            var note = string.IsNullOrWhiteSpace(given.Note) ? null : given.Note.Trim();
            if (quantity < line.QuantityReceived)
            {
                throw SupplierPortalErrors.Invalid("proposal_quantity_below_received", nameof(lines), "The proposed quantity is below what was already received.");
            }

            if (date < today)
            {
                throw SupplierPortalErrors.Invalid("proposal_date_in_past", nameof(lines), "The proposed delivery date is in the past.");
            }

            if (quantity is null && price is null && date is null && note is null)
            {
                continue;
            }

            changed |= quantity is not null || price is not null || date is not null;
            rows.Add(new OrderChangeProposalLine
            {
                PurchaseOrderLineId = line.Id,
                LineNumber = line.LineNumber,
                Description = line.Description,
                Uom = line.Uom,
                OriginalQuantity = line.QuantityOrdered,
                OriginalUnitPrice = line.UnitPrice,
                OriginalDeliveryDate = line.ExpectedDeliveryDate,
                ProposedQuantity = quantity,
                ProposedUnitPrice = price,
                ProposedDeliveryDate = date,
                Note = note,
            });
        }

        return changed ? rows : throw SupplierPortalErrors.Invalid("proposal_no_changes", nameof(lines), "The proposal does not change anything.");
    }

    private async Task<ChangeProposalDto> SubmitAsync(SubmitChangeProposalCommand request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.OrderId, cancellationToken).ConfigureAwait(false);
        var order = session.Order;
        if (!OrderCollaborationRules.CollaborationStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("order_status_not_allowed", "status", "The order does not accept changes in its current status.");
        }

        if (await store.HasOpenProposalAsync(order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("proposal_already_open", "status", "A change proposal is already waiting for the buyer.");
        }

        var lines = await store.LinesOfAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var rows = Rows(request.Input, lines, DateOnly.FromDateTime(context.Now));
        var touched = rows.ToDictionary(r => r.PurchaseOrderLineId);
        var proposal = new OrderChangeProposal
        {
            SupplierId = session.Identity.Supplier.Id,
            PurchaseOrderId = order.Id,
            Status = OrderCollaborationRules.Pending,
            HeaderNote = string.IsNullOrWhiteSpace(request.Input.HeaderNote) ? null : request.Input.HeaderNote.Trim(),
            RequestedByUserId = session.Identity.User?.Id,
            SubmittedAt = context.Now,
            OriginalTotalNet = lines.Sum(l => l.LineNetAmount),
            ProposedTotalNet = lines.Sum(l => touched.TryGetValue(l.Id, out var row) && (row.ProposedQuantity is not null || row.ProposedUnitPrice is not null)
                ? ProcurementDecimal.Round((row.ProposedQuantity ?? row.OriginalQuantity) * (row.ProposedUnitPrice ?? row.OriginalUnitPrice))
                : l.LineNetAmount),
        };
        proposal.AssignTenant(order.TenantId);
        await store.Proposals.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            row.ProposalId = proposal.Id;
            row.AssignTenant(order.TenantId);
            await store.ProposalLines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        await activity.SupplierAsync(session.Identity, "order_change_proposed", "order_change_proposal", proposal.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await announcer.SubmittedAsync(order, session.Identity.Supplier, proposal.Id, cancellationToken).ConfigureAwait(false);
        return await reader.ReadOneAsync(proposal, cancellationToken).ConfigureAwait(false);
    }

    private async Task<GridPagedResult<ChangeProposalDto>> ListAsync(ListOwnChangeProposalsQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var query = store.Proposals.Query().Where(p => p.SupplierId == supplierId);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (request.PurchaseOrderId is { } orderId)
        {
            query = query.Where(p => p.PurchaseOrderId == orderId);
        }

        return await context.Paging.PageAsync<OrderChangeProposal, ChangeProposalDto>(
            query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
            request.Page,
            request.PerPage,
            rows => reader.ReadAsync(rows, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<OrderChangeProposal> RequireOwnAsync(Guid supplierId, Guid id, CancellationToken cancellationToken) =>
        await store.Proposals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } proposal && proposal.SupplierId == supplierId
            ? proposal
            : throw SupplierPortalErrors.Missing("proposal");

    private async Task<ChangeProposalDto> GetAsync(GetOwnChangeProposalQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var proposal = await RequireOwnAsync(supplierId, request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.ReadOneAsync(proposal, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ChangeProposalDto> WithdrawAsync(WithdrawChangeProposalCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var proposal = await RequireOwnAsync(identity.Supplier.Id, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(proposal.Status, OrderCollaborationRules.Pending, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("proposal_not_pending", "status", "The proposal is no longer waiting for the buyer.");
        }

        proposal.Status = OrderCollaborationRules.Withdrawn;
        proposal.WithdrawnAt = context.Now;
        store.Proposals.Update(proposal);
        await activity.SupplierAsync(identity, "order_change_withdrawn", "order_change_proposal", proposal.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadOneAsync(proposal, cancellationToken).ConfigureAwait(false);
    }
}
