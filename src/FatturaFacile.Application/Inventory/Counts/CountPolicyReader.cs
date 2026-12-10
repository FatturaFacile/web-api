// <copyright file="CountPolicyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Reads the counting policy of the active tenant: the stored one, or the defaults when none was saved.
/// </summary>
/// <param name="policies">The counting policies.</param>
public sealed class CountPolicyReader(IRepository<InventoryCountPolicy> policies)
{
    /// <summary>
    /// Gets the policy of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<InventoryCountPolicy> CurrentAsync(CancellationToken cancellationToken)
    {
        var stored = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return stored.FirstOrDefault() ?? new InventoryCountPolicy();
    }
}
