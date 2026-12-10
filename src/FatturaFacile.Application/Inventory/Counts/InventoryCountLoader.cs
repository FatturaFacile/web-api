// <copyright file="InventoryCountLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Loads a count session with its warehouse and lines. A session of another tenant is not found.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="lines">The count lines.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class InventoryCountLoader(IRepository<InventoryCountSession> sessions, IRepository<InventoryCountLine> lines, IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// Finds a session.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session found.</returns>
    /// <exception cref="EntityNotFoundException">The session does not exist.</exception>
    public async Task<InventoryCountSession> SessionAsync(Guid id, CancellationToken cancellationToken) =>
        await sessions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryCountSession), id);

    /// <summary>
    /// Finds the warehouse of a session.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse, or <see langword="null"/> when it is gone.</returns>
    public Task<Warehouse?> WarehouseAsync(InventoryCountSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return warehouses.GetByIdAsync(session.WarehouseId, cancellationToken);
    }

    /// <summary>
    /// Lists the lines of a session, by id.
    /// </summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<InventoryCountLine>> LinesAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var found = await lines.ListAsync(l => l.InventoryCountSessionId == sessionId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(l => l.Id)];
    }
}
