// <copyright file="LotRecallAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Guards the recall of lots: who may recall, and the lookup of the lot to recall.
/// </summary>
/// <param name="access">The permission checks.</param>
/// <param name="restrictions">The lot restrictions, which know how to find a lot.</param>
public sealed class LotRecallAccess(InventoryManagerAccess access, StockLotRestrictions restrictions)
{
    /// <summary>
    /// The permission that lets a user recall lots.
    /// </summary>
    public const string RecallPermission = "inventory.lots.recall";

    /// <summary>
    /// Fails with a 403 unless the current user may recall lots.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsOrDefaultMemberAsync(RecallPermission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.LotRecallNotAllowed();
        }
    }

    /// <summary>
    /// Checks the permission and loads the lot, or fails with a 403 or a 404.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot that was found.</returns>
    public async Task<StockLot> FindAllowedAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        return await restrictions.FindAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
