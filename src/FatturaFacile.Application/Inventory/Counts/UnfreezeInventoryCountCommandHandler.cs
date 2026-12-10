// <copyright file="UnfreezeInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="UnfreezeInventoryCountCommand"/> (the legacy "CountWorkflowController::unfreeze").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="access">The current user.</param>
public sealed class UnfreezeInventoryCountCommandHandler(
    InventoryCountLoader loader,
    IRepository<InventoryCountSession> sessions,
    InventoryCountGuard guard,
    InventoryCountAudit audit,
    InventoryManagerAccess access)
    : IRequestHandler<UnfreezeInventoryCountCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(UnfreezeInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(UnfreezeInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureAdministratorAsync(session, cancellationToken).ConfigureAwait(false);
        session.Unfreeze();
        sessions.Update(session);
        await audit.RecordAsync(
            session.Id,
            InventoryCountEvent.StockUnfrozen,
            access.UserId,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = command.Reason.Value },
            lineId: null,
            cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false);
    }
}
