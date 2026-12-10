// <copyright file="RejectInventoryAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Handles <see cref="RejectInventoryAdjustmentCommand"/> (the legacy "RejectInventoryAdjustmentAction" and its policy): the
/// adjustment must wait for approval and the user must be a manager.
/// </summary>
/// <param name="adjustments">The adjustments.</param>
/// <param name="access">The manager check.</param>
public sealed class RejectInventoryAdjustmentCommandHandler(IRepository<InventoryAdjustment> adjustments, InventoryManagerAccess access)
    : IRequestHandler<RejectInventoryAdjustmentCommand, InventoryAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<InventoryAdjustmentDto> Handle(RejectInventoryAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryAdjustmentDto> HandleCoreAsync(RejectInventoryAdjustmentCommand command, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryAdjustment), command.Id);
        var allowed = string.Equals(adjustment.Status, InventoryAdjustment.PendingApproval, StringComparison.Ordinal)
            && await access.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!allowed)
        {
            throw InventoryErrors.AdjustmentDecisionNotAllowed();
        }

        adjustment.Reject();
        adjustments.Update(adjustment);
        return InventoryAdjustmentDto.From(adjustment, warehouse: null);
    }
}
