// <copyright file="InventoryLandedCostAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The gate of the landed cost writes: the permission "inventory.valuation.manage" (the legacy policy).
/// </summary>
/// <param name="access">The permission check.</param>
public sealed class InventoryLandedCostAccess(InventoryManagerAccess access)
{
    /// <summary>
    /// The permission that creates, applies and reverses the landed costs.
    /// </summary>
    public const string Permission = "inventory.valuation.manage";

    /// <summary>
    /// Fails unless the current user may manage the valuation.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsAsync(Permission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryLandedCostErrors.ValuationDenied();
        }
    }
}
