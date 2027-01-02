// <copyright file="ChangeProposalHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyers read and decide the change proposals of the suppliers.</summary>
/// <param name="store">The data.</param>
/// <param name="reader">Reads proposals.</param>
/// <param name="amendment">Applies an approved proposal.</param>
/// <param name="budget">The spend control of purchasing.</param>
/// <param name="announcer">Tells the supplier.</param>
/// <param name="activity">The activity log.</param>
/// <param name="gate">Who may decide.</param>
/// <param name="context">The caller, the paging and the unit of work.</param>
public sealed class ChangeProposalHandlers(
    OrderCollaborationStore store,
    ChangeProposalReader reader,
    PurchaseOrderAmendment amendment,
    IPurchaseBudgetControl budget,
    OrderProposalAnnouncer announcer,
    SupplierActivityRecorder activity,
    SupplierPortalGate gate,
    SupplierPortalContext context)
    : IRequestHandler<ListChangeProposalsQuery, GridPagedResult<ChangeProposalDto>>,
      IRequestHandler<GetChangeProposalQuery, ChangeProposalDto>,
      IRequestHandler<DecideChangeProposalCommand, ChangeProposalDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ChangeProposalDto>> Handle(ListChangeProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var visibleOrders = store.Orders.Query();
        var query = store.Proposals.Query().Where(p => visibleOrders.Any(o => o.Id == p.PurchaseOrderId));
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(p => p.SupplierId == supplierId);
        }

        if (request.PurchaseOrderId is { } orderId)
        {
            query = query.Where(p => p.PurchaseOrderId == orderId);
        }

        return context.Paging.PageAsync<OrderChangeProposal, ChangeProposalDto>(
            query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
            request.Page,
            request.PerPage,
            rows => reader.ReadAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ChangeProposalDto> Handle(GetChangeProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ChangeProposalDto> Handle(DecideChangeProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DecideAsync(request, cancellationToken);
    }

    private async Task<OrderChangeProposal> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await store.Proposals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("proposal");

    private async Task<ChangeProposalDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var proposal = await RequireAsync(id, cancellationToken).ConfigureAwait(false);

        // A caller restricted to some companies only sees the proposals on their orders.
        return await store.Orders.AnyAsync(o => o.Id == proposal.PurchaseOrderId, cancellationToken).ConfigureAwait(false)
            ? await reader.ReadOneAsync(proposal, cancellationToken).ConfigureAwait(false)
            : throw SupplierPortalErrors.Missing("proposal");
    }

    private async Task<ChangeProposalDto> DecideAsync(DecideChangeProposalCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireOrderDecisionAsync(cancellationToken).ConfigureAwait(false);
        var proposal = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(proposal.Status, OrderCollaborationRules.Pending, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("proposal_not_pending", "status", "The proposal is no longer waiting for the buyer.");
        }

        var order = await store.RequireOrderAsync(proposal.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        var supplier = await store.Suppliers.GetByIdAsync(proposal.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");

        // The proposal, the amended order and its budget commitment are written together or not at all. The status of the
        // proposal is a concurrency token, so of two decisions taken at the same time only the first one is saved.
        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await ApplyDecisionAsync(request, proposal, order, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        await announcer.DecidedAsync(order, supplier, proposal, cancellationToken).ConfigureAwait(false);
        return await reader.ReadOneAsync(proposal, cancellationToken).ConfigureAwait(false);
    }

    private async Task ApplyDecisionAsync(DecideChangeProposalCommand request, OrderChangeProposal proposal, PurchaseOrder order, CancellationToken cancellationToken)
    {
        proposal.Status = request.Approve ? OrderCollaborationRules.Approved : OrderCollaborationRules.Rejected;
        proposal.DecidedBy = context.UserId;
        proposal.DecidedAt = context.Now;
        proposal.DecisionReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        var grossBefore = order.TotalGross;
        if (request.Approve)
        {
            proposal.ConfirmationId = await amendment.ApplyAsync(order, proposal, cancellationToken).ConfigureAwait(false);
            if (order.TotalGross > grossBefore)
            {
                await budget.CheckAsync(order, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            }
        }

        store.Proposals.Update(proposal);
        await activity.BuyerAsync(proposal.SupplierId, request.Approve ? "order_change_approved" : "order_change_rejected", "order_change_proposal", proposal.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (request.Approve && order.TotalGross != grossBefore)
        {
            await budget.SyncAsync(order, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
