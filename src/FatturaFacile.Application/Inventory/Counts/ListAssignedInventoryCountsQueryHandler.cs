// <copyright file="ListAssignedInventoryCountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="ListAssignedInventoryCountsQuery"/>.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="access">The current user.</param>
public sealed class ListAssignedInventoryCountsQueryHandler(IRepository<InventoryCountSession> sessions, IRepository<Warehouse> warehouses, InventoryManagerAccess access)
    : IRequestHandler<ListAssignedInventoryCountsQuery, IReadOnlyList<InventoryCountSessionDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<InventoryCountSessionDto>> Handle(ListAssignedInventoryCountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InventoryCountSessionDto>> HandleCoreAsync(ListAssignedInventoryCountsQuery request, CancellationToken cancellationToken)
    {
        var userId = access.UserId;
        var rows = request.OnlyMine
            ? await sessions.ListAsync(s => s.Status == InventoryCountSession.InProgress && s.AssignedTo == userId, cancellationToken).ConfigureAwait(false)
            : await sessions.ListAsync(s => s.Status == InventoryCountSession.InProgress, cancellationToken).ConfigureAwait(false);
        var page = rows.OrderBy(s => s.ScheduledDate).ThenBy(s => s.Id).Take(Limit).ToList();
        var ids = page.Select(s => s.WarehouseId).Distinct().ToArray();
        var byId = (await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        return [.. page.Select(s => InventoryCountSessionDto.From(s, byId.GetValueOrDefault(s.WarehouseId), lines: null, revealFirstCount: false))];
    }
}
