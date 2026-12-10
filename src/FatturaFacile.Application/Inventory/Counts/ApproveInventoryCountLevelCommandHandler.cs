// <copyright file="ApproveInventoryCountLevelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="ApproveInventoryCountLevelCommand"/> (the legacy "CountWorkflowController::approve").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="flow">The approval levels.</param>
/// <param name="policies">The counting policy.</param>
/// <param name="access">The current user.</param>
public sealed class ApproveInventoryCountLevelCommandHandler(InventoryCountLoader loader, InventoryCountGuard guard, InventoryCountApprovalFlow flow, CountPolicyReader policies, InventoryManagerAccess access)
    : IRequestHandler<ApproveInventoryCountLevelCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(ApproveInventoryCountLevelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(ApproveInventoryCountLevelCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureApproverAsync(session, command.Level, cancellationToken).ConfigureAwait(false);
        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        await flow.ApproveAsync(session, command.Level, policy, new CountDecision(access.UserId, command.Notes.Value), cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false);
    }
}
