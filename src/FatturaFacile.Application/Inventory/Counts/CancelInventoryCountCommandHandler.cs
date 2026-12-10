// <copyright file="CancelInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="CancelInventoryCountCommand"/> (the legacy "InventoryCountController::cancel").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="access">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelInventoryCountCommandHandler(
    InventoryCountLoader loader,
    IRepository<InventoryCountSession> sessions,
    InventoryCountGuard guard,
    InventoryCountAudit audit,
    InventoryManagerAccess access,
    IDateTimeProvider clock)
    : IRequestHandler<CancelInventoryCountCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(CancelInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(CancelInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureCancellerAsync(session, cancellationToken).ConfigureAwait(false);
        session.Cancel(clock.UtcNow);
        sessions.Update(session);
        await audit.RecordAsync(session.Id, InventoryCountEvent.SessionCancelled, access.UserId, payload: null, lineId: null, cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false);
    }
}
