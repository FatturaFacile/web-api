// <copyright file="ListInventoryCountEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="ListInventoryCountEventsQuery"/> (the legacy "CountWorkflowController::events").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="events">The audit trail.</param>
/// <param name="guard">The authorization of the count workflow.</param>
public sealed class ListInventoryCountEventsQueryHandler(InventoryCountLoader loader, IRepository<InventoryCountEvent> events, InventoryCountGuard guard)
    : IRequestHandler<ListInventoryCountEventsQuery, IReadOnlyList<InventoryCountEventDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InventoryCountEventDto>> Handle(ListInventoryCountEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InventoryCountEventDto>> HandleCoreAsync(ListInventoryCountEventsQuery request, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureVarianceViewerAsync(cancellationToken).ConfigureAwait(false);
        var found = await events.ListAsync(e => e.InventoryCountSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(InventoryCountEventDto.From)];
    }
}
