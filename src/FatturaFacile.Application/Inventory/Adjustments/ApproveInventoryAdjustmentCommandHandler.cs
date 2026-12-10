// <copyright file="ApproveInventoryAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Handles <see cref="ApproveInventoryAdjustmentCommand"/> (the legacy "PostInventoryAdjustmentAction" and its policy): the
/// adjustment must wait for approval, the user must be a manager and not the creator, and the stored lines are posted.
/// </summary>
/// <param name="adjustments">The adjustments.</param>
/// <param name="lines">The adjustment lines.</param>
/// <param name="poster">The adjustment poster.</param>
/// <param name="link">The count the adjustment may carry the differences of.</param>
/// <param name="access">The manager check.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveInventoryAdjustmentCommandHandler(
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryAdjustmentLine> lines,
    InventoryAdjustmentPoster poster,
    InventoryCountAdjustmentLink link,
    InventoryManagerAccess access,
    IDateTimeProvider clock)
    : IRequestHandler<ApproveInventoryAdjustmentCommand, InventoryAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<InventoryAdjustmentDto> Handle(ApproveInventoryAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryAdjustmentDto> HandleCoreAsync(ApproveInventoryAdjustmentCommand command, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryAdjustment), command.Id);
        var userId = access.UserId;
        var allowed = string.Equals(adjustment.Status, InventoryAdjustment.PendingApproval, StringComparison.Ordinal)
            && adjustment.CreatedByUserId != userId
            && await access.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!allowed)
        {
            throw InventoryErrors.AdjustmentDecisionNotAllowed();
        }

        await link.EnsureNotManagedByLevelsAsync(adjustment.Id, cancellationToken).ConfigureAwait(false);
        var submitted = await lines.ListAsync(l => l.InventoryAdjustmentId == adjustment.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        adjustment.Approve(userId, now);
        adjustment.RecordDecision(command.Reason.Value, command.Notes.Value, command.DelegateToUserId.Value);
        adjustments.Update(adjustment);
        await poster.PostAsync(adjustment, submitted, userId, cancellationToken).ConfigureAwait(false);
        await link.ReconcileAsync(adjustment.Id, userId, now, cancellationToken).ConfigureAwait(false);
        return InventoryAdjustmentDto.From(adjustment, warehouse: null);
    }
}
