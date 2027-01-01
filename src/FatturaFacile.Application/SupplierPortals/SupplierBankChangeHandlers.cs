// <copyright file="SupplierBankChangeHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The staff side of the bank detail changes.</summary>
/// <param name="store">The tables.</param>
/// <param name="desk">The rules.</param>
/// <param name="gate">Who may decide.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="announcer">The notices to the supplier.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierBankChangeHandlers(
    SupplierBankChangeStore store,
    SupplierBankChangeDesk desk,
    SupplierPortalGate gate,
    SupplierActivityRecorder activity,
    SupplierBankChangeAnnouncer announcer,
    SupplierPortalContext context)
    : IRequestHandler<ListBankChangesQuery, GridPagedResult<SupplierBankChangeDto>>,
      IRequestHandler<GetBankChangeQuery, SupplierBankChangeDto>,
      IRequestHandler<CreateBankChangeCommand, SupplierBankChangeDto>,
      IRequestHandler<DecideBankChangeCommand, SupplierBankChangeDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SupplierBankChangeDto>> Handle(ListBankChangesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = store.Changes.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(c => c.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(c => c.SupplierId == supplierId);
        }

        return context.Paging.PageAsync<SupplierBankChange, SupplierBankChangeDto>(
            query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id),
            request.Page,
            request.PerPage,
            rows => desk.PresentAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierBankChangeDto> Handle(GetBankChangeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierBankChangeDto> Handle(CreateBankChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierBankChangeDto> Handle(DecideBankChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DecideAsync(request, cancellationToken);
    }

    private async Task<SupplierBankChange> ChangeAsync(Guid id, CancellationToken cancellationToken) =>
        await store.Changes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("bank_change");

    private async Task<SupplierBankChangeDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var change = await ChangeAsync(id, cancellationToken).ConfigureAwait(false);
        return (await desk.PresentAsync([change], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<SupplierBankChangeDto> CreateAsync(SupplierBankChangeInput input, CancellationToken cancellationToken)
    {
        var supplier = await store.Suppliers.GetByIdAsync(input.SupplierId ?? Guid.Empty, cancellationToken).ConfigureAwait(false)
            ?? throw SupplierPortalErrors.Missing("supplier");
        var change = await desk.OpenAsync(supplier, input, SupplierPortalVocabulary.InternalChannel, context.UserId, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "SUPPLIER_BANK_CHANGE_REQUESTED", "bank_change", change.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await announcer.AnnounceAsync(supplier, change, SupplierBankChangeNoticeKind.Requested, cancellationToken).ConfigureAwait(false);
        return await GetAsync(change.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SupplierBankChangeDto> DecideAsync(DecideBankChangeCommand request, CancellationToken cancellationToken)
    {
        var change = await ChangeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var userId = context.UserId ?? Guid.Empty;
        var cancelling = string.Equals(request.Action, "cancel", StringComparison.Ordinal);
        if (!cancelling)
        {
            await gate.RequireBankDecisionAsync(cancellationToken).ConfigureAwait(false);
            if (change.RequestedBy == userId)
            {
                throw new ForbiddenAccessException("supplier_portal.errors.bank_change_own_request", "Nobody can decide on what they asked for.");
            }
        }

        if (!string.Equals(change.Status, SupplierPortalVocabulary.Pending, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("already_decided", "status", "It has already been decided.");
        }

        var action = request.Action switch
        {
            "verify-callback" => VerifyCallback(change, request.Text, userId),
            "approve" => await ApproveAsync(change, request.Text, userId, cancellationToken).ConfigureAwait(false),
            "reject" => await RejectAsync(change, request.Text, userId, cancellationToken).ConfigureAwait(false),
            _ => Cancel(change),
        };
        change.Revision++;
        store.Changes.Update(change);
        await activity.BuyerAsync(change.SupplierId, action, "bank_change", change.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await AnnounceDecisionAsync(change, cancellationToken).ConfigureAwait(false);
        return await GetAsync(change.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task AnnounceDecisionAsync(SupplierBankChange change, CancellationToken cancellationToken)
    {
        SupplierBankChangeNoticeKind? kind = change.Status switch
        {
            "applied" => SupplierBankChangeNoticeKind.Approved,
            SupplierPortalVocabulary.Rejected => SupplierBankChangeNoticeKind.Rejected,
            _ => null,
        };
        if (kind is { } notice && await store.Suppliers.GetByIdAsync(change.SupplierId, cancellationToken).ConfigureAwait(false) is { } supplier)
        {
            await announcer.AnnounceAsync(supplier, change, notice, cancellationToken).ConfigureAwait(false);
        }
    }

    private string VerifyCallback(SupplierBankChange change, string? note, Guid userId)
    {
        change.CallbackVerifiedAt = context.Now;
        change.CallbackVerifiedBy = userId;
        change.CallbackNote = note;
        return "SUPPLIER_BANK_CHANGE_CALLBACK_VERIFIED";
    }

    private string Cancel(SupplierBankChange change)
    {
        change.Status = "cancelled";
        change.DecidedAt = context.Now;
        return "SUPPLIER_BANK_CHANGE_CANCELLED";
    }

    private Task RecordAsync(SupplierBankChange change, string decision, string? comment, Guid userId, CancellationToken cancellationToken)
    {
        var approval = new SupplierBankChangeApproval { RequestId = change.Id, UserId = userId, Decision = decision, Comment = comment, DecidedAt = context.Now };
        approval.AssignTenant(change.TenantId);
        return store.Approvals.AddAsync(approval, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierBankChangeApproval>> DecisionsAsync(SupplierBankChange change, Guid userId, CancellationToken cancellationToken)
    {
        var rows = await store.Approvals.ListAsync(a => a.RequestId == change.Id, cancellationToken).ConfigureAwait(false);
        return rows.Any(a => a.UserId == userId)
            ? throw SupplierPortalErrors.Invalid("bank_change_decided_by_you", "status", "You have already decided on this request.")
            : rows;
    }

    private async Task<string> ApproveAsync(SupplierBankChange change, string? comment, Guid userId, CancellationToken cancellationToken)
    {
        if (change.CallbackVerifiedAt is null)
        {
            throw SupplierPortalErrors.Invalid("callback_required", "status", "Call the supplier to verify the new account before approving.");
        }

        var previous = await DecisionsAsync(change, userId, cancellationToken).ConfigureAwait(false);
        await RecordAsync(change, SupplierPortalVocabulary.Approved, comment, userId, cancellationToken).ConfigureAwait(false);
        if (previous.Count(a => string.Equals(a.Decision, SupplierPortalVocabulary.Approved, StringComparison.Ordinal)) + 1 < SupplierBankChangeDesk.ApprovalsRequired)
        {
            return "SUPPLIER_BANK_CHANGE_APPROVED_STEP";
        }

        await desk.ApplyAsync(change, cancellationToken).ConfigureAwait(false);
        return "SUPPLIER_BANK_CHANGE_APPLIED";
    }

    private async Task<string> RejectAsync(SupplierBankChange change, string? reason, Guid userId, CancellationToken cancellationToken)
    {
        _ = await DecisionsAsync(change, userId, cancellationToken).ConfigureAwait(false);
        await RecordAsync(change, SupplierPortalVocabulary.Rejected, reason, userId, cancellationToken).ConfigureAwait(false);
        change.Status = SupplierPortalVocabulary.Rejected;
        change.DecidedAt = context.Now;
        change.RejectionReason = reason;
        return "SUPPLIER_BANK_CHANGE_REJECTED";
    }
}
