// <copyright file="FreezeInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="FreezeInventoryCountCommand"/> (the legacy "CountWorkflowController::freeze").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="access">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class FreezeInventoryCountCommandHandler(
    InventoryCountLoader loader,
    IRepository<InventoryCountSession> sessions,
    InventoryCountGuard guard,
    InventoryCountAudit audit,
    InventoryManagerAccess access,
    IDateTimeProvider clock)
    : IRequestHandler<FreezeInventoryCountCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(FreezeInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(FreezeInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureAdministratorAsync(session, cancellationToken).ConfigureAwait(false);
        session.FreezeNow(clock.UtcNow);
        sessions.Update(session);
        await audit.RecordAsync(session.Id, InventoryCountEvent.StockFrozen, access.UserId, payload: null, lineId: null, cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false);
    }
}
